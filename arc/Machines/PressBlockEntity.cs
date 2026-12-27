using System;
using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Processing;
using ArcCreate.Settings.Server;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Machines;

public sealed class PressBlockEntity : BasinMachineBlockEntity, IBeltProcessor
{
    private const string RunningTag = "Running";
    private const string TicksTag = "Ticks";
    private const string PressedTag = "Pressed";
    private const string ModeTag = "Mode";
    private const string TracksTag = "TracksCreated";
    private const int ManyTracks = 1000;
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
    private const float ResultReach = 0.05f;
    private const float ClangVolume = 0.0625f;
    private const float RattleVolume = 0.25f;
    private const float LowPitch = 0.75f;
    private const float PitchRange = 1024.0f;
    private const float SoundRange = 16.0f;

    private bool _running;
    private PressMode _mode = PressMode.Ground;
    private int _ticks;
    private int _lastTicks;
    private int _untilScan = ScanInterval;
    private int _tracks;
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
        float reach = _mode.Reach;
        float ticks = _lastTicks + (Math.Abs(_ticks) - _lastTicks) * partialTicks;
        if (Math.Abs(_ticks) < RiseStart)
            return Math.Clamp(MathF.Pow(ticks / Bottom, 3.0f), 0.0f, 1.0f) * reach;
        return Math.Clamp((Cycle - ticks) / Cycle * 3.0f, 0.0f, 1.0f) * reach;
    }

    public bool Catch(ItemInstance stack)
    {
        if (Speed == 0.0f)
            return false;
        if (_running)
            return true;
        if (ProcessingRecipes.Pressing.Find(stack) == null)
            return false;
        Start(PressMode.Belt);
        return true;
    }

    public bool Hold(ItemInstance stack, List<ItemInstance> results)
    {
        if (Speed == 0.0f || !_running)
            return false;
        if (_ticks != Bottom)
            return true;
        ProcessingRecipe recipe = ProcessingRecipes.Pressing.Find(stack);
        if (recipe == null)
            return false;
        _pressed.Add(stack.Copy());
        int count = GetPressedCount(stack);
        recipe.Apply(count, Level.Random, results);
        stack.Shrink(count);
        Award(results);
        RequestSync();
        return true;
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

    protected override void StartBasin() => Start(PressMode.Basin);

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

    internal void Start(PressMode mode)
    {
        _running = true;
        _mode = mode;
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
        if (_mode == PressMode.Basin && CanWork && CanRepeat())
        {
            Start(PressMode.Basin);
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
        if (Basin == null && Level.GetBlockEntity(Pos.Below(2)) is not IBeltTarget && FindItem(ScanInset) != null)
            Start(PressMode.Ground);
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
        if (_mode == PressMode.Basin)
            PressBasin();
        else if (_mode == PressMode.Ground)
            PressItem();
    }

    private void PressBasin()
    {
        if (Basin is not { } basin)
            return;
        for (uint slot = 0; slot < basin.Inventory.InputCount; slot++)
            if (!basin.Inventory.GetItem(slot).IsEmpty())
                _pressed.Add(basin.Inventory.GetItem(slot).Copy());
        if (MakeRecipe())
            AndesiteAdvancements.Compacting.AwardTo(this);
        else
            _pressed.Clear();
    }

    private int GetPressedCount(ItemInstance stack)
    {
        return WorldRules.IsOn(Level, WorldRules.PressesStacks) ? stack.GetCount() : 1;
    }

    private void Award(List<ItemInstance> results)
    {
        AndesiteAdvancements.Press.AwardTo(this);
        foreach (ItemInstance result in results)
            if (result.GetItem() is BlockItem { Block: TrackBlock })
                _tracks += result.GetCount();
        if (_tracks < ManyTracks)
            return;
        TrainAdvancements.TrackFactory.AwardTo(this);
        _tracks = 0;
    }

    private void PressItem()
    {
        ItemEntity target = FindItem(0.0);
        if (target == null)
            return;
        _untilScan = 0;
        ItemInstance stack = target.GetItem().Copy();
        _pressed.Add(stack.Copy());
        int count = GetPressedCount(stack);
        var results = new List<ItemInstance>();
        ProcessingRecipes.Pressing.Find(stack).Apply(count, Level.Random, results);
        foreach (ItemInstance result in results)
            Drop(target, result);
        Award(results);
        stack.Shrink(count);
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

    internal void ThrowCrumbs(ItemInstance stack)
    {
        bool compacting = _mode == PressMode.Basin;
        float reach = compacting ? BasinCrumbReach : CrumbReach;
        float lift = compacting ? BasinCrumbLift : CrumbReach;
        var from = new Vec3(Pos.X + 0.5, Pos.Y - _mode.CrumbDepth, Pos.Z + 0.5);
        for (int i = 0; i < (compacting ? BasinCrumbs : Crumbs); i++)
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
        _tracks = tag.GetInt(TracksTag);
        ReadProgress(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(TracksTag, _tracks);
        WriteProgress(tag);
        return tag;
    }

    private void ReadProgress(CompoundTag tag)
    {
        _running = tag.GetBoolean(RunningTag);
        _mode = PressMode.ById(tag.GetInt(ModeTag));
        _ticks = tag.GetInt(TicksTag);
        _lastTicks = _ticks;
    }

    private void WriteProgress(CompoundTag tag)
    {
        tag.PutBoolean(RunningTag, _running);
        tag.PutInt(ModeTag, _mode.Id);
        tag.PutInt(TicksTag, _ticks);
    }
}
