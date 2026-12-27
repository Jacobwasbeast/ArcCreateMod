using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Belts;
using ArcCreate.Breaking;
using ArcCreate.Machines;
using ArcCreate.Processing;
using ArcCreate.Settings.Server;
using ArcCreate.Soundscapes;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Crushing;

public sealed class CrusherBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable, IBeltTarget
{
    private const string SpeedTag = "Speed";
    private const string InventoryTag = "Inventory";
    private const string TimeTag = "ProcessingTime";
    private const string AppliedTag = "AppliedRecipe";
    private const string InputTag = "Input";
    private const float SpeedDivisor = 50.0f / 4.0f;
    private const float SlowestStep = 0.25f;
    private const float FastestStep = 20.0f;
    private const float FinishedAt = 20.0f;
    private const int UnknownDuration = 100;
    private const int PickupDelay = 20;
    private const int CrumbsPerTick = 4;
    private const double Reach = 0.5;
    private const double IntakeDepth = 0.25;
    private const double ExitDistance = 0.55;
    private const double SidewaysExit = 0.25;
    private const double UpwardsExit = 0.5;
    private const double FastestPull = 0.5;

    private Entity _entity;
    private ItemInstance _shown = ItemInstance.Empty;
    private float _speed;
    private float _remaining;
    private bool _isApplied;
    private bool _changed;

    public CrusherBlockEntity()
    {
        Inventory = new ProcessingInventory("block.create.crushing_wheel_controller", _ => !IsOccupied,
            () => _changed = true);
    }

    public ProcessingInventory Inventory { get; }
    public bool CarriesFunnels => false;
    private bool IsOccupied => _entity != null || !_shown.IsEmpty() || !Inventory.IsEmpty();
    private Direction Output => CrusherBlock.OutputOf(Level.GetBlockState(Pos));

    public override ulong GetType() => CreateMod.CrusherType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CrusherBlockEntity();
        Clone(copy);
        return copy;
    }

    internal bool IsCrushing(Entity entity) => _entity == entity;

    internal void SetWheelSpeed(float speed)
    {
        float step = Math.Abs(speed) / SpeedDivisor;
        if (step == _speed)
            return;
        _speed = step;
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    internal void TryCatch(Entity entity)
    {
        if (_speed == 0.0f || IsOccupied || !entity.IsAlive() || CrushedEntities.HasJustLeft(entity, Pos))
            return;
        if (entity is Player player &&
            (player.Abilities.Instabuild || Level.GetDifficulty().Id == Difficulty.Peaceful.Id))
            return;
        _entity = entity;
    }

    public bool AcceptsFrom(Direction movement)
    {
        Direction output = Output;
        return output == Direction.Down || output == movement;
    }

    public bool CanReceive(Direction movement) => AcceptsFrom(movement) && !IsOccupied;

    public int CountRoom(ItemInstance stack, Direction movement) => Inventory.CountRoom(stack);

    public void Receive(BeltItem item, Direction movement) => Inventory.Insert(item.Stack);

    public override void Tick()
    {
        if (_changed)
            StartInput();
        if (_speed == 0.0f || !IsOccupied)
            return;
        if (Level.IsClientSide)
            MachineNoise.Crushing.Make(this, _speed);
        if (_entity != null)
            Pull();
        else if (Level.IsClientSide)
            SpawnCrumbs();
        else
            Process();
    }

    private void StartInput()
    {
        _changed = false;
        ItemInstance input = Inventory.GetItem(0);
        if (!input.IsEmpty() && _shown.IsEmpty())
        {
            _remaining = FindRecipe(input)?.Duration ?? UnknownDuration;
            _isApplied = false;
        }

        if (_shown.IsEmpty() != input.IsEmpty())
        {
            _shown = input.Copy();
            this.Sync();
        }

        Level.BlockEntityChanged(Pos, this);
    }

    private static ProcessingRecipe FindRecipe(ItemInstance input)
    {
        return ProcessingRecipes.Crushing.Find(input) ?? ProcessingRecipes.Milling.Find(input);
    }

    private void Process()
    {
        int count = Inventory.GetItem(0).GetCount();
        float slowdown = _isApplied ? 1.0f : MathF.Log2(count);
        _remaining -= Math.Clamp(_speed / slowdown, SlowestStep, FastestStep);
        Level.BlockEntityChanged(Pos, this);
        if (!_isApplied)
        {
            if (_remaining < FinishedAt)
                Crush();
            return;
        }

        if (_remaining > 0.0f)
            return;
        _remaining = 0.0f;
        Direction output = Output;
        BlockPos next = output.Axis == DirectionAxis.Y ? Pos.Below() : Pos.Below().Relative(output);
        if (output != Direction.UP && Level.GetBlockEntity(next) is IBeltTarget target)
        {
            if (target.AcceptsFrom(output))
                Inventory.TakeResults(stack => Deliver(target, stack, output));
            return;
        }

        Inventory.TakeResults(stack => Eject(stack, output));
    }

    private void Deliver(IBeltTarget target, ItemInstance stack, Direction output)
    {
        var item = new BeltItem(stack, Level.Random);
        if (target.CanReceive(output))
            target.Receive(item, output);
        if (!item.Stack.IsEmpty())
            Inventory.Return(item.Stack);
    }

    private void Crush()
    {
        _isApplied = true;
        ItemInstance input = Inventory.GetItem(0);
        ProcessingRecipe recipe = FindRecipe(input);
        Item remainder = input.GetItem().CraftingRemainingItem;
        Inventory.ClearContent();
        _changed = true;
        if (recipe == null)
            return;
        var results = new List<ItemInstance>();
        recipe.Apply(input.GetCount(), Level.Random, results);
        if (remainder != null)
            results.Add(new ItemInstance(remainder));
        foreach (ItemInstance result in results)
            Inventory.Return(result);
    }

    private void Eject(ItemInstance stack, Direction output)
    {
        Vec3 exit = GetExit(output, ExitDistance);
        var dropped = new ItemEntity(Level, exit.X, exit.Y, exit.Z, stack)
        {
            Xd = output.StepX * SidewaysExit,
            Yd = output == Direction.UP ? UpwardsExit : 0.0,
            Zd = output.StepZ * SidewaysExit
        };
        CrushedEntities.MarkLeaving(dropped, Pos);
        Level.AddEntity(dropped);
    }

    private Vec3 GetExit(Direction output, double distance)
    {
        return new Vec3(Pos.X + 0.5 + output.StepX * distance, Pos.Y + 0.5 + output.StepY * distance,
            Pos.Z + 0.5 + output.StepZ * distance);
    }

    private void Pull()
    {
        if (!_entity.IsAlive() || !_entity.BoundingBox.Intersects(new AABB(Pos.X - Reach, Pos.Y - Reach,
                Pos.Z - Reach, Pos.X + 1.0 + Reach, Pos.Y + 1.0 + Reach, Pos.Z + 1.0 + Reach)))
        {
            _entity = null;
            return;
        }

        Direction output = Output;
        double pull = Math.Min(_speed / 4.0, FastestPull);
        bool isSneaking = _entity.IsSneaking();
        _entity.Xd = output.Axis == DirectionAxis.X ? output.StepX * pull : Centre(Pos.X, _entity.X, isSneaking);
        _entity.Yd = output.StepY * pull;
        _entity.Zd = output.Axis == DirectionAxis.Z ? output.StepZ * pull : Centre(Pos.Z, _entity.Z, isSneaking);
        if (Level.IsClientSide)
            return;
        if (_entity is ItemEntity dropped)
            TakeIn(dropped, output);
        else
            Hurt(output);
    }

    private static double Centre(int block, double position, bool isSneaking)
    {
        return isSneaking ? 0.0 : (block + 0.5 - position) / 2.0;
    }

    private void TakeIn(ItemEntity dropped, Direction output)
    {
        dropped.SetPickUpDelay(PickupDelay);
        double depth = (dropped.X - Pos.X - 0.5) * output.StepX + (dropped.Y - Pos.Y - 0.5) * output.StepY +
                       (dropped.Z - Pos.Z - 0.5) * output.StepZ;
        if (depth <= (output.Axis == DirectionAxis.Y && output.StepY < 0 ? IntakeDepth : -IntakeDepth))
            return;
        _entity = null;
        Inventory.SetInput(dropped.GetItem().Copy());
        dropped.Remove();
    }

    private void Hurt(Direction output)
    {
        Vec3 exit = GetExit(output, ExitDistance + Reach);
        int damage = KineticSettings.CrushingDamage.Value;
        if (_entity is LivingEntity living && living.GetHealth() <= damage && living.HurtTime <= 0)
            living.SetPos(exit.X, exit.Y, exit.Z);
        _entity.Hurt(MachineDamage.CrushingWheels, damage);
    }

    private void SpawnCrumbs()
    {
        for (int i = 0; i < CrumbsPerTick; i++)
            ItemCrumbs.Throw(Level, _shown, new Vec3(Pos.X + Level.Random.NextFloat(),
                Pos.Y + Level.Random.NextFloat(), Pos.Z + Level.Random.NextFloat()), new Vec3(0.0, 0.0, 0.0));
    }

    public void FromClientTag(CompoundTag tag)
    {
        _speed = tag.GetFloat(SpeedTag);
        _shown = tag.Contains(InputTag) ? new ItemInstance(tag.GetCompound(InputTag)) : ItemInstance.Empty;
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutFloat(SpeedTag, _speed);
        if (!_shown.IsEmpty())
            tag.Put(InputTag, _shown.Save(new CompoundTag()));
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _speed = tag.GetFloat(SpeedTag);
        _remaining = tag.GetFloat(TimeTag);
        _isApplied = tag.GetBoolean(AppliedTag);
        Inventory.Load(tag.GetCompound(InventoryTag));
        _shown = Inventory.GetItem(0).Copy();
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutFloat(SpeedTag, _speed);
        tag.PutFloat(TimeTag, _remaining);
        tag.PutBoolean(AppliedTag, _isApplied);
        tag.Put(InventoryTag, Inventory.Save());
        return tag;
    }
}
