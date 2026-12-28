using System;
using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Breaking;
using ArcCreate.Machines;
using ArcCreate.Packages;
using ArcCreate.Processing;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Saws;

internal sealed class SawTable
{
    private const string InventoryTag = "Inventory";
    private const string RecipeTag = "RecipeIndex";
    private const string TimeTag = "ProcessingTime";
    private const string DurationTag = "RecipeTime";
    private const string AppliedTag = "AppliedRecipe";
    private const string CutTag = "PlayEvent";
    private const float Idle = -1.0f;
    private const float ApplyBefore = 5.0f;
    private const float PassDuration = 10.0f;
    private const float ExitDuration = 20.0f;
    private const int UsualDuration = 50;
    private const int StackPerDuration = 5;
    private const int LargestStack = 64;
    private const float SpeedDivisor = 24.0f;
    private const float FastestStep = 128.0f;
    private const double Reach = 0.5;
    private const double ExitSpeed = 0.0625;
    private const double ExitLift = 0.125;
    private const int CutCrumbs = 10;
    private const double CutHeight = 13.0 / 16.0;
    private const float CrumbReach = 0.125f;
    private const float CrumbLift = 0.25f;
    private const double CrumbHeight = 0.95;
    private const float ItemCrumbSpeed = 0.125f;
    private const float WoodVolume = 2.25f;
    private const float WoodPitch = 1.5f;
    private const float StoneVolume = 0.375f;
    private const float StonePitch = 1.25f;
    private const float SoundRange = 16.0f;

    private readonly SawBlockEntity _saw;
    private ItemInstance _cut = ItemInstance.Empty;
    private int _recipe;
    private float _remaining = Idle;

    internal SawTable(SawBlockEntity saw)
    {
        _saw = saw;
        Inventory = new ProcessingInventory("block.create.mechanical_saw", _ => saw.CanProcess && Inventory.IsEmpty(),
            saw.MarkChanged, () => WorldRules.IsOn(saw.Level, WorldRules.CutsStacks) ? LargestStack : 1);
    }

    internal ProcessingInventory Inventory { get; }
    internal float Duration { get; private set; }
    internal bool IsApplied { get; private set; }
    internal float Remaining => _remaining;
    internal float Step => Math.Clamp(Math.Abs(_saw.Speed) / SpeedDivisor, 1.0f, FastestStep);
    private Level Level => _saw.Level;

    internal void GiveItems(Player player)
    {
        Inventory.TakeInputs(stack => MachineItems.Give(player, Level, stack));
        Inventory.TakeResults(stack => MachineItems.Give(player, Level, stack));
        Reset();
    }

    internal void Tick()
    {
        if (!_saw.CanProcess || _saw.Speed == 0.0f)
            return;
        if (_remaining == Idle)
        {
            if (!Level.IsClientSide && !Inventory.IsEmpty())
                Start();
            return;
        }

        _remaining -= Step;
        if (_remaining > 0.0f && Level.IsClientSide)
            ShowSawdust();
        if (_remaining < ApplyBefore && !IsApplied)
        {
            if (!Level.IsClientSide)
                Apply();
            return;
        }

        if (_remaining > 0.0f)
            return;
        _remaining = 0.0f;
        if (!Level.IsClientSide)
            PassOn();
    }

    private void Start()
    {
        ItemInstance input = Inventory.GetItem(0);
        List<ProcessingRecipe> recipes = SawRecipes.Find(input, _saw.Filter);
        IsApplied = false;
        if (recipes.Count == 0)
        {
            Duration = PassDuration;
        }
        else
        {
            _recipe = (_recipe + 1) % recipes.Count;
            int time = recipes[_recipe].Duration;
            Duration = (time == 0 ? UsualDuration : time) * Math.Max(1, input.GetCount() / StackPerDuration);
        }

        _remaining = Duration;
        _saw.MarkChanged();
    }

    private void Apply()
    {
        ItemInstance input = Inventory.GetItem(0);
        List<ProcessingRecipe> recipes = SawRecipes.Find(input, _saw.Filter);
        _cut = input.Copy();
        IsApplied = true;
        Duration = ExitDuration;
        _remaining = ExitDuration;
        if (PackageItem.IsPackage(input))
        {
            Inventory.ClearContent();
            foreach (ItemInstance stack in PackageContents.Read(input))
                Inventory.Return(stack);
        }
        else if (recipes.Count != 0)
        {
            var results = new List<ItemInstance>();
            recipes[_recipe % recipes.Count].Apply(input.GetCount(), Level.Random, results);
            if (input.GetItem().CraftingRemainingItem is { } remainder)
                results.Add(new ItemInstance(remainder, input.GetCount()));
            Inventory.ClearContent();
            foreach (ItemInstance result in results)
                Inventory.Return(result);
            AndesiteAdvancements.SawProcessing.AwardTo(_saw);
        }

        _saw.MarkChanged();
    }

    private void PassOn()
    {
        Direction movement = _saw.Movement;
        if (BeltFunnels.FindTaker(Level, _saw.Pos.Above(), movement.GetOpposite()) is { } funnel)
        {
            if (MoveFirst(funnel.Insert))
                Finish();
            return;
        }

        if (Level.GetBlockEntity(_saw.Pos.Relative(movement)) is IBeltTarget target)
        {
            if (target.AcceptsFrom(movement) && MoveFirst(stack => Deliver(target, stack, movement)))
                Finish();
            return;
        }

        Vec3 from = GetPoint(movement, Reach, 1.0);
        var motion = new Vec3(movement.StepX * ExitSpeed, ExitLift, movement.StepZ * ExitSpeed);
        Inventory.TakeInputs(stack => DroppedItems.Drop(Level, from, stack, motion));
        Inventory.TakeResults(stack => DroppedItems.Drop(Level, from, stack, motion));
        Reset();
    }

    private bool MoveFirst(Func<ItemInstance, bool> move)
    {
        for (uint slot = 0; slot < Inventory.GetContainerSize(); slot++)
        {
            ItemInstance stack = Inventory.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            if (!move(stack))
                return false;
            if (stack.IsEmpty())
                Inventory.SetItem(slot, ItemInstance.Empty);
            return true;
        }

        return false;
    }

    private bool Deliver(IBeltTarget target, ItemInstance stack, Direction movement)
    {
        if (!target.CanReceive(movement))
            return false;
        int before = stack.GetCount();
        var item = new BeltItem(stack.Copy(), Level.Random);
        target.Receive(item, movement);
        stack.SetCount(item.Stack.GetCount());
        return stack.GetCount() != before;
    }

    private void Finish()
    {
        if (Inventory.IsEmpty())
            Reset();
        else
            _saw.MarkChanged();
    }

    private void Reset()
    {
        _remaining = Idle;
        IsApplied = false;
        _saw.MarkChanged();
    }

    private void ShowSawdust()
    {
        ItemInstance stack = Inventory.GetItem(0);
        if (stack.IsEmpty())
            return;
        Direction movement = _saw.Movement;
        float speed = Block.ByItem(stack.GetItem()) == Blocks.Air ? ItemCrumbSpeed : 1.0f;
        double offset = Duration == 0.0f ? 0.0 : _remaining / Duration / 2.0;
        if (IsApplied)
            offset -= Reach;
        ItemCrumbs.ThrowBlockOrItem(Level, stack, GetPoint(movement, -offset, CrumbHeight),
            new Vec3(-movement.StepX * speed, Level.Random.NextFloat() * speed, -movement.StepZ * speed));
    }

    private Vec3 GetPoint(Direction movement, double along, double height)
    {
        return new Vec3(_saw.Pos.X + Reach + movement.StepX * along, _saw.Pos.Y + height,
            _saw.Pos.Z + Reach + movement.StepZ * along);
    }

    internal void ShowCut(CompoundTag tag)
    {
        if (!tag.Contains(CutTag) || Level == null)
            return;
        var cut = new ItemInstance(tag.GetCompound(CutTag));
        bool isWood = Block.ByItem(cut.GetItem()).GetSoundType() == SoundType.Wood;
        Level.PlayLocalSound(_saw.Pos.X + Reach, _saw.Pos.Y + Reach, _saw.Pos.Z + Reach,
            isWood ? SoundEvents.BoatPaddleLand : SoundEvents.UIStonecutterTakeResult, SoundSource.Blocks,
            isWood ? WoodVolume : StoneVolume, isWood ? WoodPitch : StonePitch, false, SoundRange);
        for (int i = 0; i < CutCrumbs; i++)
            ItemCrumbs.ThrowBlockOrItem(Level, cut, GetPoint(Direction.UP, 0.0, CutHeight), new Vec3(
                ItemCrumbs.Scatter(Level, CrumbReach), CrumbLift + ItemCrumbs.Scatter(Level, CrumbReach),
                ItemCrumbs.Scatter(Level, CrumbReach)));
    }

    internal void SaveCut(CompoundTag tag)
    {
        if (_cut.IsEmpty())
            return;
        tag.Put(CutTag, _cut.Save(new CompoundTag()));
        _cut = ItemInstance.Empty;
    }

    internal void Load(CompoundTag tag)
    {
        Inventory.Load(tag.GetCompound(InventoryTag));
        _recipe = tag.GetInt(RecipeTag);
        _remaining = tag.GetFloat(TimeTag);
        Duration = tag.GetFloat(DurationTag);
        IsApplied = tag.GetBoolean(AppliedTag);
    }

    internal void Save(CompoundTag tag)
    {
        tag.Put(InventoryTag, Inventory.Save());
        tag.PutInt(RecipeTag, _recipe);
        tag.PutFloat(TimeTag, _remaining);
        tag.PutFloat(DurationTag, Duration);
        tag.PutBoolean(AppliedTag, IsApplied);
    }
}
