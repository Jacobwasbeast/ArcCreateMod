using System;
using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Processing;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Machines;

public sealed class PressBlockEntity : BasinMachineBlockEntity
{
    private const string RunningTag = "Running";
    private const string TicksTag = "Ticks";
    private const string PressedTag = "Pressed";
    private const string OnBasinTag = "OnBasin";
    private const int Cycle = 240;
    private const int Bottom = Cycle / 2;
    private const int RiseStart = Cycle * 2 / 3;
    private const int ScanInterval = 10;
    private const float FullSpeed = 512.0f;
    private const int FastestStep = 60;
    private const double ScanInset = 0.125;
    private const int Crumbs = 15;
    private const float CrumbReach = 0.125f;
    private const int BasinCrumbs = 20;
    private const float BasinCrumbReach = 0.175f;
    private const float BasinCrumbLift = 0.25f;
    private const double BasinDepth = 1.5;
    private const float BasinReach = 22.0f / 16.0f;
    private const float ResultReach = 0.05f;
    private const float ClangVolume = 0.0625f;
    private const float RattleVolume = 0.25f;
    private const float LowPitch = 0.75f;
    private const float PitchRange = 1024.0f;
    private const float SoundRange = 16.0f;

    private bool _running;
    private bool _onBasin;
    private int _ticks;
    private int _lastTicks;
    private int _untilScan = ScanInterval;
    private readonly List<ItemInstance> _pressed = new();

    private int Step => Speed == 0.0f
        ? 0
        : (int)(1.0f + Math.Min(Math.Abs(Speed) / FullSpeed, 1.0f) * (FastestStep - 1));

    protected override RecipeBook Recipes => ProcessingRecipes.Compacting;
    protected override bool IsRunning => _running;

    public override ulong GetType() => CreateMod.PressType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new PressBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetHeadOffset(float partialTicks)
    {
        if (!_running)
            return 0.0f;
        float reach = _onBasin ? BasinReach : 1.0f;
        float ticks = _lastTicks + (Math.Abs(_ticks) - _lastTicks) * partialTicks;
        if (Math.Abs(_ticks) < RiseStart)
            return Math.Clamp(MathF.Pow(ticks / Bottom, 3.0f), 0.0f, 1.0f) * reach;
        return Math.Clamp((Cycle - ticks) / Cycle * 3.0f, 0.0f, 1.0f) * reach;
    }

    protected override void TickClient()
    {
        if (!_running)
            return;
        if (_ticks == -Bottom)
        {
            _lastTicks = Bottom;
            return;
        }

        if (Advance())
            _ticks = -Bottom;
    }

    protected override void StartBasin() => Start(true);

    protected override void StopBasin() => Stop();

    protected override void Work()
    {
        if (!_running)
        {
            if (Speed != 0.0f && _untilScan-- <= 0)
                Scan();
            return;
        }

        if (_ticks == Bottom && Speed != 0.0f)
            Press();
        if (_ticks > Cycle)
            Finish();
        else
            Advance();
    }

    private void Start(bool onBasin)
    {
        _running = true;
        _onBasin = onBasin;
        _ticks = 0;
        _lastTicks = 0;
        _pressed.Clear();
        RequestSync();
        MarkUnsaved();
    }

    private void Stop()
    {
        _running = false;
        _ticks = 0;
        _lastTicks = 0;
        _pressed.Clear();
        RequestSync();
        MarkUnsaved();
    }

    private void Finish()
    {
        if (_onBasin && CanWork && CanRepeat())
        {
            Start(true);
            return;
        }

        Stop();
        ScheduleCheck();
    }

    private bool Advance()
    {
        _lastTicks = _ticks;
        _ticks += Step;
        if (_lastTicks >= Bottom || _ticks < Bottom)
            return false;
        _ticks = Bottom;
        return true;
    }

    private void Scan()
    {
        _untilScan = ScanInterval;
        if (Basin == null && FindItem(ScanInset) != null)
            Start(false);
    }

    private ItemEntity FindItem(double inset)
    {
        BlockPos below = Pos.Below();
        AABB box = AABB.NewTemp(below.X + inset, below.Y + inset, below.Z + inset, below.X + 1.0 - inset,
            below.Y + 1.0 - inset, below.Z + 1.0 - inset);
        List<Entity> found = Level.GetEntitiesOfClass(typeof(ItemEntity), box);
        foreach (Entity entity in found)
            if (entity.OnGround && !entity.Removed &&
                ProcessingRecipes.Pressing.Find(((ItemEntity)entity).GetItem()) != null)
                return (ItemEntity)entity;
        return null;
    }

    private void Press()
    {
        PlaySounds();
        RequestSync();
        if (_onBasin)
            PressBasin();
        else
            PressItem();
    }

    private void PressBasin()
    {
        if (Basin is not { } basin)
            return;
        for (uint slot = 0; slot < basin.Inventory.InputCount; slot++)
            if (!basin.Inventory.GetItem(slot).IsEmpty())
                _pressed.Add(basin.Inventory.GetItem(slot).Copy());
        if (!MakeRecipe())
            _pressed.Clear();
    }

    private void PressItem()
    {
        ItemEntity target = FindItem(0.0);
        if (target == null)
            return;
        _untilScan = 0;
        ItemInstance stack = target.GetItem().Copy();
        _pressed.Add(stack.Copy());
        foreach (ProcessingResult result in ProcessingRecipes.Pressing.Find(stack).Results)
            Drop(target, result.Roll(Level.Random));
        stack.Shrink(1);
        if (stack.IsEmpty())
            target.Remove();
        else
            target.SetItem(stack);
    }

    private void Drop(ItemEntity from, ItemInstance stack)
    {
        if (stack.IsEmpty())
            return;
        var made = new ItemEntity(Level, from.X, from.Y, from.Z, stack)
        {
            Xd = ItemCrumbs.Scatter(Level, ResultReach),
            Yd = ItemCrumbs.Scatter(Level, ResultReach),
            Zd = ItemCrumbs.Scatter(Level, ResultReach)
        };
        made.SetDefaultPickUpDelay();
        Level.AddEntity(made);
    }

    private void PlaySounds()
    {
        float pitch = LowPitch + Math.Abs(Speed) / PitchRange;
        Level.PlaySound(null, Pos, SoundEvents.AnvilLand, SoundSource.Blocks, ClangVolume, pitch, SoundRange);
        Level.PlaySound(null, Pos, SoundEvents.ItemBreak, SoundSource.Blocks, RattleVolume, pitch, SoundRange);
    }

    private void ThrowCrumbs(ItemInstance stack)
    {
        float reach = _onBasin ? BasinCrumbReach : CrumbReach;
        float lift = _onBasin ? BasinCrumbLift : CrumbReach;
        var from = new Vec3(Pos.X + 0.5, Pos.Y - (_onBasin ? BasinDepth : 1.0), Pos.Z + 0.5);
        for (int i = 0; i < (_onBasin ? BasinCrumbs : Crumbs); i++)
            ItemCrumbs.Throw(Level, stack, from, new Vec3(ItemCrumbs.Scatter(Level, reach), lift,
                ItemCrumbs.Scatter(Level, reach)));
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        bool waiting = _running && _ticks == -Bottom;
        ReadProgress(tag);
        if (!waiting)
            return;
        ListTag pressed = tag.GetList(PressedTag, Tag.TagCompound);
        for (int i = 0; i < pressed.Size(); i++)
            ThrowCrumbs(new ItemInstance(pressed.GetCompound(i)));
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        WriteProgress(tag);
        if (_pressed.Count == 0)
            return tag;
        var pressed = new ListTag();
        foreach (ItemInstance stack in _pressed)
            pressed.Add(stack.Save(new CompoundTag()));
        tag.Put(PressedTag, pressed);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ReadProgress(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        WriteProgress(tag);
        return tag;
    }

    private void ReadProgress(CompoundTag tag)
    {
        _running = tag.GetBoolean(RunningTag);
        _onBasin = tag.GetBoolean(OnBasinTag);
        _ticks = tag.GetInt(TicksTag);
        _lastTicks = _ticks;
    }

    private void WriteProgress(CompoundTag tag)
    {
        tag.PutBoolean(RunningTag, _running);
        tag.PutBoolean(OnBasinTag, _onBasin);
        tag.PutInt(TicksTag, _ticks);
    }
}
