using System;
using System.Collections.Generic;
using System.Globalization;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Machines;
using ArcCreate.Processing;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Deployers;

public sealed class DeployerBlockEntity : KineticBlockEntity, IBeltProcessor, IFiltered, IPosed
{
    private const string PhaseTag = "State";
    internal const string ModeTag = "Mode";
    private const string TimerTag = "Timer";
    private const string PoweredTag = "Powered";
    internal const string OwnerTag = "Owner";
    internal const string InventoryTag = "Inventory";
    private const string HeldTag = "HeldItem";
    private const string FullTag = "Overflow";
    private const string InfoPrefix = "create.tooltip.deployer.";
    internal const string FilterTag = "Filter";
    private const string FistBumpTag = "Fistbump";
    private const string ReachTag = "Reach";
    private const string UsedTag = "Particle";
    private const int FullStroke = 1000;
    private const int Pause = 500;
    private const int IdleTicks = 10;
    private const int SlowestStep = 8;
    private const int FastestStep = 512;
    private const int WorkDistance = 2;
    private const int FurthestPartner = 4;
    private const float ShortestReach = 0.5f;
    private const float LongestTouch = 0.75f;
    private const float FurthestHand = 21.0f / 16.0f;
    private const float PunchingLength = 3.0f / 16.0f;
    private const float HoldingLength = 4.0f / 16.0f;
    private const int Crumbs = 20;
    private const float CrumbReach = 0.125f;
    private const float BumpVolume = 0.75f;
    private const float QuietVolume = 0.25f;
    private const float PickupPitch = 0.75f;
    private const float SandingVolume = 0.35f;
    private const float SoundRange = 16.0f;

    private readonly DeployerHand _hand = new();
    private DeployerPhase _phase;
    private DeployerMode _mode = DeployerMode.Use;
    private bool _isFull;
    private bool _bumpsFist;
    private bool _isPowered;
    private bool _checkPower = true;
    private float _reach;
    private int _timer;
    private float? _pose;

    public DeployerBlockEntity()
    {
        Inventory = new DeployerInventory(stack => Filter.Accepts(stack),
            stack => !Filter.Item.IsEmpty() && Filter.Accepts(stack), MarkChanged);
    }

    float IPosed.Pose
    {
        get => GetHandOffset(1.0f);
        set => _pose = value;
    }

    internal DeployerInventory Inventory { get; }
    internal ItemFilter Filter { get; } = new(FilterTag);
    internal bool IsPunching => _mode == DeployerMode.Punch;
    private Direction Facing => FacingKineticBlock.FacingOf(GetState());
    private Vec3 Center => new(Pos.X + 0.5, Pos.Y + 0.5, Pos.Z + 0.5);
    private int Step => Speed == 0.0f ? 0 : (int)Math.Clamp(Math.Abs(Speed * 2.0f), SlowestStep, FastestStep);

    public override ulong GetType() => CreateMachines.DeployerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new DeployerBlockEntity();
        Clone(copy);
        return copy;
    }

    internal void SetOwner(string owner)
    {
        _hand.Owner = owner;
        MarkUnsaved();
    }

    FilterSlot? IFiltered.FindFilterSlot(Direction side)
    {
        BlockState state = GetState();
        return (state.GetBlock() as DeployerBlock)?.FindFilterSlot(state, side);
    }

    ItemFilter IFiltered.FindFilter(Direction side) => Filter;

    void IFiltered.OnFilterChanged()
    {
    }

    internal void ChangeMode()
    {
        _mode = IsPunching ? DeployerMode.Use : DeployerMode.Punch;
        MarkChanged();
    }

    internal ItemInstance Swap(ItemInstance given)
    {
        ItemInstance held = Inventory.Held;
        Inventory.Held = given;
        MarkChanged();
        return held;
    }

    internal void CheckPower() => _checkPower = true;

    internal float GetHandOffset(float partialTicks)
    {
        if (_pose is { } pose)
            return pose;
        float left = (_timer - partialTicks * Step) / FullStroke;
        float progress = _phase switch
        {
            DeployerPhase.Expanding => _bumpsFist ? (1.0f - left) * (1.0f - left) : 1.0f - left,
            DeployerPhase.Retracting => left,
            _ => 0.0f
        };
        float length = IsPunching ? PunchingLength : Inventory.Held.IsEmpty() ? 0.0f : HoldingLength;
        return Math.Min(Math.Clamp(progress, 0.0f, 1.0f) * (_reach + length), FurthestHand);
    }

    public bool Catch(ItemInstance stack)
    {
        if (Speed == 0.0f || IsPunching || Facing != Direction.Down)
            return false;
        if (_phase != DeployerPhase.Waiting)
            return true;
        if (_isPowered)
            return false;
        if (Inventory.Held.IsEmpty())
            return true;
        if (DeployerRecipes.Find(stack, Inventory.Held) == null)
            return false;
        Start();
        return true;
    }

    public bool Hold(ItemInstance stack, List<ItemInstance> results)
    {
        if (Speed == 0.0f || Facing != Direction.Down)
            return false;
        if (Inventory.Held.IsEmpty())
            return true;
        if (DeployerRecipes.Find(stack, Inventory.Held) is not { } recipe)
            return false;
        if (_phase == DeployerPhase.Retracting && _timer == FullStroke)
        {
            Apply(recipe, stack, results);
            return true;
        }

        if (_phase != DeployerPhase.Waiting)
            return true;
        if (_isPowered)
            return false;
        Start();
        return true;
    }

    private void Apply(ProcessingRecipe recipe, ItemInstance stack, List<ItemInstance> results)
    {
        _hand.Used = stack.Copy();
        _hand.Used.SetCount(1);
        recipe.Apply(1, Level.Random, results);
        stack.Shrink(1);
        if (!recipe.KeepsHeldItem)
            Spend();
        if (Inventory.Held.IsEmpty())
            PlaySound(SoundEvents.ItemBreak, QuietVolume, 1.0f);
        PlaySound(SoundEvents.ItemPickup, QuietVolume, PickupPitch);
        if (recipe.Ingredients.Count == 1)
            PlaySound(CreateMod.SandingSound, SandingVolume, 1.0f);
        foreach (ItemInstance result in results)
            CasingAdvancements.Find(result)?.AwardTo(this);
        MarkChanged();
    }

    private void Spend()
    {
        ItemInstance held = Inventory.Held;
        if (held.IsDamageableItem())
        {
            held.HurtAndBreak(1, DeployerPlayer.For(Level));
            if (held.IsEmpty())
                Inventory.Held = ItemInstance.Empty;
            return;
        }

        Item remainder = held.GetItem().CraftingRemainingItem;
        held.Shrink(1);
        if (held.IsEmpty())
            Inventory.Held = remainder == null ? ItemInstance.Empty : new ItemInstance(remainder);
        else if (remainder != null)
            AddOverflow(new ItemInstance(remainder));
    }

    protected override void TickClient()
    {
        if (_timer > 0)
            _timer -= Step;
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        if (_checkPower)
            UpdatePower();
        if (Speed == 0.0f)
            return;
        _hand.CheckTarget(Level);
        if (_timer > 0)
            _timer -= Step;
        else if (_phase == DeployerPhase.Waiting)
            Wait();
        else if (_phase == DeployerPhase.Expanding)
            Work();
        else
            Enter(DeployerPhase.Waiting, Pause);
    }

    private void UpdatePower()
    {
        _checkPower = false;
        bool isPowered = Level.HasNeighborSignal(Pos);
        if (isPowered == _isPowered)
            return;
        _isPowered = isPowered;
        MarkChanged();
    }

    private void Wait()
    {
        _timer = Step * IdleTicks;
        if (Inventory.HasOverflow)
            return;
        ItemInstance held = Inventory.Held;
        if (!held.IsEmpty() && !Filter.Accepts(held))
        {
            Inventory.Held = ItemInstance.Empty;
            AddOverflow(held);
            MarkChanged();
            return;
        }

        Direction facing = Facing;
        if (!IsPunching && !DeployerActions.IsUseful(held, Level, Pos.Relative(facing, WorkDistance), facing))
            return;
        _timer = 0;
        if (IsPunching && !_bumpsFist && TryFistBump(facing) || _isPowered)
            return;
        Start();
    }

    private void Work()
    {
        if (_bumpsFist)
            FinishFistBump();
        Direction facing = Facing;
        BlockPos target = Pos.Relative(facing, WorkDistance);
        if (facing != Direction.Down || !DeployerActions.IsCarrier(Level, target))
            Activate(target, facing);
        if (!IsRemoved())
            Enter(DeployerPhase.Retracting, FullStroke);
    }

    private void Activate(BlockPos target, Direction facing)
    {
        _hand.Held = Inventory.Held;
        Inventory.Held = ItemInstance.Empty;
        DeployerActions.Activate(Level, _hand, Center, target, facing,
            facing.Axis == DirectionAxis.Y ? Direction.South : facing, _mode);
        BrassAdvancements.Deployer.AwardTo(this);
        Inventory.Held = _hand.Held;
        foreach (ItemInstance extra in _hand.Extra)
            AddOverflow(extra);
        _hand.Extra.Clear();
        if (IsRemoved())
            ConsolesForever.Menus.Containers.Containers.DropContents(Level, Pos, Inventory);
    }

    private void AddOverflow(ItemInstance stack)
    {
        ItemInstance left = Inventory.AddOverflow(stack);
        if (!left.IsEmpty())
            Block.PopResource(Level, Pos, left);
    }

    private void Start()
    {
        Direction facing = Facing;
        var click = new DeployerClick(Level, Center, Pos.Relative(facing, WorkDistance), facing);
        _reach = ShortestReach + Math.Min((float)click.Reach, LongestTouch);
        Enter(DeployerPhase.Expanding, FullStroke);
    }

    private void Enter(DeployerPhase phase, int timer)
    {
        _phase = phase;
        _timer = timer;
        MarkChanged();
    }

    private DeployerBlockEntity FindPartner(Direction facing)
    {
        for (int i = WorkDistance; i <= FurthestPartner; i++)
        {
            BlockPos at = Pos.Relative(facing, i);
            if (!Level.HasChunkAt(at))
                return null;
            if (Level.GetBlockEntity(at) is DeployerBlockEntity partner)
                return partner;
        }

        return null;
    }

    private bool TryFistBump(Direction facing)
    {
        if (FindPartner(facing) is not { } partner || partner.Facing.GetOpposite() != facing || !partner.IsPunching ||
            partner.Speed == 0.0f)
            return false;
        float reach = (AxisMath.Distance(partner.Pos - Pos) - WorkDistance) * 0.5f;
        StartFistBump(reach);
        partner.StartFistBump(reach);
        return true;
    }

    private void StartFistBump(float reach)
    {
        _bumpsFist = true;
        _reach = reach;
        Enter(DeployerPhase.Expanding, FullStroke);
    }

    private void FinishFistBump()
    {
        if (FindPartner(Facing) is not { _bumpsFist: true, _phase: DeployerPhase.Expanding, _timer: <= 0 } partner)
            return;
        _bumpsFist = false;
        partner._bumpsFist = false;
        BrassAdvancements.FistBump.AwardTo(this);
        partner.Enter(DeployerPhase.Retracting, FullStroke);
        BlockPos between = Pos.Relative(Facing, AxisMath.Distance(partner.Pos - Pos) / 2);
        Level.PlaySound(null, between, SoundEvents.PlayerAttackNodamage, SoundSource.Blocks, BumpVolume, BumpVolume,
            SoundRange);
    }

    private void PlaySound(SoundEvent sound, float volume, float pitch)
    {
        Level.PlaySound(null, Pos, sound, SoundSource.Blocks, volume, pitch, SoundRange);
    }

    private void MarkChanged()
    {
        RequestSync();
        MarkUnsaved();
    }

    public override void SetRemoved()
    {
        if (Level is { IsClientSide: false })
            _hand.StopPunching(Level);
        base.SetRemoved();
    }

    private void ShowUse(ItemInstance used)
    {
        Direction facing = Facing;
        float reach = _reach + 1.0f;
        var at = new Vec3(Pos.X + 0.5 + facing.StepX * reach, Pos.Y + 0.5 + facing.StepY * reach,
            Pos.Z + 0.5 + facing.StepZ * reach);
        for (int i = 0; i < Crumbs; i++)
            ItemCrumbs.Throw(Level, used, at, new Vec3(ItemCrumbs.Scatter(Level, CrumbReach),
                ItemCrumbs.Scatter(Level, CrumbReach), ItemCrumbs.Scatter(Level, CrumbReach)));
    }

    private protected override void AddGoggleInfo(InfoText text)
    {
        text.Add().Tell(InfoPrefix + "header");
        text.Add().Tell(InfoPrefix + (IsPunching ? "punching" : "using"), InfoColour.Yellow);
        ItemInstance held = Inventory.Held;
        if (!held.IsEmpty())
            text.Add().Tell(InfoPrefix + "contains", InfoColour.Green, held.GetHoverName(),
                held.GetCount().ToString(CultureInfo.InvariantCulture));
        if (StressImpact == 0.0f)
            return;
        text.Separate();
        KineticInfo.AddImpact(text, this);
    }

    private protected override void AddHoverInfo(InfoText text, bool isSneaking)
    {
        base.AddHoverInfo(text, isSneaking);
        if (text.IsSectionEmpty && Speed != 0.0f && _isFull)
            text.AddHint("create.hint.full_deployer");
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        ReadState(tag);
        Inventory.Held = tag.Contains(HeldTag) ? new ItemInstance(tag.GetCompound(HeldTag)) : ItemInstance.Empty;
        _isFull = tag.GetBoolean(FullTag);
        _bumpsFist = tag.GetBoolean(FistBumpTag);
        _reach = tag.GetFloat(ReachTag);
        if (tag.Contains(UsedTag) && Level != null)
            ShowUse(new ItemInstance(tag.GetCompound(UsedTag)));
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        WriteState(tag);
        if (!Inventory.Held.IsEmpty())
            tag.Put(HeldTag, Inventory.Held.Save(new CompoundTag()));
        tag.PutBoolean(FullTag, Inventory.HasOverflow);
        tag.PutBoolean(FistBumpTag, _bumpsFist);
        tag.PutFloat(ReachTag, _reach);
        if (_hand.Used.IsEmpty())
            return ClientTag.Fit(tag);
        tag.Put(UsedTag, _hand.Used.Save(new CompoundTag()));
        _hand.Used = ItemInstance.Empty;
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ReadState(tag);
        Inventory.Load(tag.GetCompound(InventoryTag));
        _hand.Owner = tag.GetString(OwnerTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        WriteState(tag);
        tag.Put(InventoryTag, Inventory.Save());
        tag.PutString(OwnerTag, _hand.Owner);
        return tag;
    }

    private void ReadState(CompoundTag tag)
    {
        _phase = (DeployerPhase)tag.GetByte(PhaseTag);
        _mode = (DeployerMode)tag.GetByte(ModeTag);
        _timer = tag.GetInt(TimerTag);
        _isPowered = tag.GetBoolean(PoweredTag);
        Filter.Load(tag);
    }

    private void WriteState(CompoundTag tag)
    {
        tag.PutByte(PhaseTag, (byte)_phase);
        tag.PutByte(ModeTag, (byte)_mode);
        tag.PutInt(TimerTag, _timer);
        tag.PutBoolean(PoweredTag, _isPowered);
        Filter.Save(tag);
    }
}
