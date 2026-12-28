using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Breaking;
using ArcCreate.Kinetics;
using ArcCreate.Logistics;
using ArcCreate.Machines;
using ArcCreate.Packages.Orders;
using ArcCreate.Packages.Packagers;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Crafters;

public sealed class CrafterBlockEntity : KineticBlockEntity, IUnpackTarget
{
    private const string ItemTag = "Inventory";
    private const string InputsTag = "ConnectedInput";
    private const string GridTag = "GroupedItems";
    private const string BeforeTag = "Before";
    private const string PhaseTag = "Phase";
    private const string TimerTag = "CountDown";
    private const string CoverTag = "Cover";
    private const string CoverName = "create:crafter_slot_cover";
    private const int ExportTime = 1000;
    private const int CraftTime = 2000;
    private const int SlowestStep = 4;
    private const int FastestStep = 250;
    private const int CheckInterval = 20;
    private const int Crumbs = 10;
    private const double FrontDistance = 0.75;
    private const double SparkDistance = 0.65;
    private const float CrumbCircle = 0.25f;
    private const float CrumbSpeed = 0.35f;
    private const float LazySpeed = 5.0f;
    private const float FillVolume = 0.25f;
    private const float FillPitch = 0.5f;
    private const float ClickVolume = 0.25f;
    private const float ClackVolume = 0.125f;
    private const float CraftVolume = 0.125f;
    private const float CraftPitch = 0.75f;
    private const float HighestClick = 2.0f;
    private const float SoundRange = 16.0f;

    private CrafterGrid _grid = new();
    private CrafterGrid _before = new();
    private CrafterContainer _container;
    private BlockState _removedState;
    private int _timer;
    private int _untilCheck;
    private bool _isPowered = true;
    private bool _checkPower = true;
    private bool _checkRecipe;

    public CrafterBlockEntity()
    {
        Inputs = new CrafterInputs(this);
    }

    internal CrafterInputs Inputs { get; }
    internal CrafterPhase Phase { get; private set; }
    internal ItemInstance Item { get; private set; } = ItemInstance.Empty;
    internal bool IsCovered { get; private set; }
    internal bool HasRoom => Phase == CrafterPhase.Idle && !IsCovered && Item.IsEmpty();
    internal bool IsMade => Phase == CrafterPhase.Crafting && _timer < CraftTime / 2;
    internal CrafterGrid Grid => _grid;
    internal CrafterGrid GridBefore => _before;
    internal BlockState Layout => _removedState ?? GetState();
    internal int Step => Speed == 0.0f ? 0 : Math.Clamp((int)Math.Abs(Speed), SlowestStep, FastestStep);

    internal CrafterContainer Container
    {
        get
        {
            if (_container is not { IsCurrent: true })
                _container = new CrafterContainer(Inputs.CollectInOrder());
            return _container;
        }
    }

    private Direction Facing => HorizontalKineticBlock.FacingOf(Layout);

    public override ulong GetType() => CreateMachines.CrafterType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CrafterBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        if (Speed == 0.0f)
            return;
        BrassAdvancements.Crafter.AwardTo(this);
        if (Math.Abs(Speed) < LazySpeed)
            BrassAdvancements.LazyCrafter.AwardTo(this);
    }

    internal float GetExportProgress(float partialTicks) => GetProgress(ExportTime, partialTicks);

    internal float GetGatherProgress(float partialTicks) => GetProgress(CraftTime, partialTicks);

    internal void CheckPower() => _checkPower = true;

    internal void OnInputsChanged()
    {
        _container = null;
        MarkChanged();
    }

    internal void Fill(ItemInstance stack)
    {
        Item = stack;
        if (!stack.IsEmpty())
            PlaySound(SoundEvents.ItemframeAddItem, FillVolume, FillPitch);
        _checkRecipe = true;
        MarkChanged();
    }

    IStorage<ItemVariant> IUnpackTarget.FindIntake(PackageOrder order)
    {
        return order?.Pattern is { } pattern ? InventoryStorage.Of(new CrafterIntake(Container, pattern)) : null;
    }

    void IUnpackTarget.FinishUnpacking(PackageOrder order)
    {
        if (order?.Pattern != null)
            TryBegin(true);
    }

    internal bool Use(Player player, InteractionHand hand)
    {
        if (Phase != CrafterPhase.Idle)
        {
            if (!Level.IsClientSide)
                EjectAll();
            return true;
        }

        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty())
            return hand == InteractionHand.MainHand && TakeOut(player);
        if (held.GetItem() == ConsolesForever.Items.Item.ByRegistryName(CoverName))
            return Cover(player, held);
        if (!Level.IsClientSide)
            Container.Insert(held);
        return true;
    }

    internal void BreakUp(BlockState state)
    {
        _removedState = state;
        if (IsCovered)
            Block.PopResource(Level, Pos, new ItemInstance(ConsolesForever.Items.Item.ByRegistryName(CoverName)));
        EjectAll();
        foreach (Direction side in Direction.Values)
            if (CrafterInputs.Find(Level, Pos.Relative(side)) is { } beside && CrafterInputs.AreJoined(this, beside))
                CrafterInputs.Toggle(this, beside);
    }

    private bool TakeOut(Player player)
    {
        if (Item.IsEmpty() && !IsCovered)
            return false;
        if (Level.IsClientSide)
            return true;
        if (!Item.IsEmpty())
        {
            MachineItems.Give(player, Level, Item);
            Item = ItemInstance.Empty;
        }
        else
        {
            IsCovered = false;
            if (!player.Abilities.Instabuild)
                MachineItems.Give(player, Level,
                    new ItemInstance(ConsolesForever.Items.Item.ByRegistryName(CoverName)));
        }

        MarkChanged();
        return true;
    }

    private bool Cover(Player player, ItemInstance held)
    {
        if (IsCovered || !Item.IsEmpty())
            return false;
        if (Level.IsClientSide)
            return true;
        IsCovered = true;
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        MarkChanged();
        return true;
    }

    protected override void TickClient()
    {
        if (Phase == CrafterPhase.Crafting)
            ShowCrafting();
        if (Phase is CrafterPhase.Assembling or CrafterPhase.Exporting or CrafterPhase.Crafting)
            _timer = Math.Max(0, _timer - Step);
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        if (_checkPower)
            UpdatePower();
        switch (Phase)
        {
            case CrafterPhase.Idle:
                TickIdle();
                break;
            case CrafterPhase.Assembling:
                if (HasTimePassed())
                    FinishAssembling();
                break;
            case CrafterPhase.Exporting:
                if (HasTimePassed())
                    Export();
                break;
            case CrafterPhase.Crafting:
                TickCrafting();
                break;
            case CrafterPhase.Inserting:
                if (FindBelt() != null || IsCheckDue())
                    DeliverAll();
                break;
        }
    }

    private void UpdatePower()
    {
        _checkPower = false;
        bool isPowered = Level.HasNeighborSignal(Pos);
        if (isPowered == _isPowered)
            return;
        _isPowered = isPowered;
        if (isPowered && Phase != CrafterPhase.Accepting)
            TryBegin(true);
    }

    private void TickIdle()
    {
        if (!_checkRecipe && !IsCheckDue())
            return;
        _checkRecipe = false;
        if (!Item.IsEmpty())
            TryBegin(false);
    }

    private bool IsCheckDue()
    {
        if (_untilCheck-- > 0)
            return false;
        _untilCheck = CheckInterval;
        return true;
    }

    private bool HasTimePassed()
    {
        int step = Step;
        _timer -= step;
        if (step == 0 || _timer >= 0)
            return false;
        _timer = 0;
        return true;
    }

    internal void TryBegin(bool isForced)
    {
        if (Speed == 0.0f || CrafterChain.Collect(this) is not { } chain)
            return;
        bool isAnyFilled = false;
        foreach (CrafterBlockEntity crafter in chain)
        {
            bool isFilled = !crafter.Item.IsEmpty() || crafter.IsCovered && !isForced;
            if (!isFilled && !isForced)
                return;
            isAnyFilled |= isFilled;
        }

        if (!isAnyFilled)
            return;
        foreach (CrafterBlockEntity crafter in chain)
            crafter.Begin();
    }

    private void Begin()
    {
        _grid = new CrafterGrid(Item);
        Item = ItemInstance.Empty;
        if (CrafterChain.HasFeeders(this))
            Enter(CrafterPhase.Accepting, 0);
        else
            Enter(CrafterPhase.Assembling, 1);
    }

    private void FinishAssembling()
    {
        if (CrafterChain.FindTarget(this) != null)
        {
            Enter(CrafterPhase.Exporting, _grid.IsBlank ? 0 : ExportTime);
            return;
        }

        ItemInstance made = CrafterRecipes.Make(Level, _grid);
        if (made.IsEmpty())
        {
            EjectAll();
            return;
        }

        _before = _grid;
        _grid = new CrafterGrid(made);
        AddRemainders();
        Enter(CrafterPhase.Crafting, CraftTime);
    }

    private void AddRemainders()
    {
        int column = 1;
        foreach (GridItem item in _before.Items)
            if (!item.Stack.IsEmpty() && item.Stack.GetItem().CraftingRemainingItem is { } remainder)
                _grid.Items.Add(new GridItem(column++, 0, new ItemInstance(remainder)));
    }

    private void Export()
    {
        if (CrafterChain.FindTarget(this) is not { } target)
        {
            EjectAll();
            return;
        }

        bool isBlank = _grid.IsBlank;
        _grid.MoveInto(target._grid, CrafterBlock.PointingOf(GetState()));
        _grid = new CrafterGrid();
        if (!isBlank)
            Click(target._grid.Items.Count / 16.0f + 0.5f);
        Enter(CrafterPhase.Waiting, 0);
        if (CrafterChain.HaveAllFeedersFinished(target))
            target.Enter(CrafterPhase.Assembling, 1);
        target.MarkChanged();
    }

    private void TickCrafting()
    {
        bool wasMade = IsMade;
        bool isDone = HasTimePassed();
        if (!wasMade && IsMade)
        {
            Click(HighestClick);
            PlaySound(SoundEvents.ItemBreak, CraftVolume, CraftPitch);
        }

        if (isDone)
            DeliverAll();
    }

    private IBeltTarget FindBelt()
    {
        Direction direction = CrafterBlock.TargetOf(GetState());
        return Level.GetBlockEntity(Pos.Relative(direction)) is IBeltTarget target && target.AcceptsFrom(direction)
            ? target
            : null;
    }

    private void DeliverAll()
    {
        Direction direction = CrafterBlock.TargetOf(GetState());
        IBeltTarget belt = FindBelt();
        IStorage<ItemVariant> storage = belt != null
            ? null
            : ItemStorage.Sided.Find(Level, Pos.Relative(direction), direction.GetOpposite());
        if (belt == null && storage == null)
        {
            EjectAll();
            return;
        }

        bool isMoved = false;
        foreach (GridItem item in _grid.Items)
            isMoved |= belt != null ? Deliver(belt, item, direction) : Deliver(storage, item);
        _grid.Items.RemoveAll(item => item.Stack.IsEmpty());
        if (_grid.Items.Count == 0)
            EjectAll();
        else if (Phase != CrafterPhase.Inserting)
            Enter(CrafterPhase.Inserting, 0);
        else if (isMoved)
            MarkChanged();
    }

    private bool Deliver(IBeltTarget belt, GridItem item, Direction direction)
    {
        if (!belt.CanReceive(direction))
            return false;
        int count = item.Stack.GetCount();
        var moved = new BeltItem(item.Stack, Level.Random);
        belt.Receive(moved, direction);
        item.Stack = moved.Stack;
        return moved.Stack.GetCount() != count;
    }

    private static bool Deliver(IStorage<ItemVariant> storage, GridItem item)
    {
        if (!ItemStorages.Insert(storage, item.Stack, false, out int moved))
            return false;
        item.Stack.Shrink(moved);
        return true;
    }

    internal void EjectAll()
    {
        if (CrafterChain.Collect(this) is not { } chain)
            return;
        foreach (CrafterBlockEntity crafter in chain)
            crafter.Eject();
    }

    private void Eject()
    {
        Vec3 at = GetFront(FrontDistance);
        foreach (GridItem item in _grid.Items)
            Drop(at, item.Stack);
        Drop(at, Item);
        Item = ItemInstance.Empty;
        _grid = new CrafterGrid();
        Enter(CrafterPhase.Idle, 0);
    }

    private void Drop(Vec3 at, ItemInstance stack)
    {
        if (!stack.IsEmpty())
            DroppedItems.DropLoose(Level, at, stack);
    }

    private void Enter(CrafterPhase phase, int timer)
    {
        Phase = phase;
        _timer = timer;
        MarkChanged();
    }

    private void MarkChanged()
    {
        RequestSync();
        MarkUnsaved();
    }

    private float GetProgress(int duration, float partialTicks)
    {
        return Math.Clamp((duration - _timer + Step * partialTicks) / ExportTime, 0.0f, 1.0f);
    }

    internal float GetMakeProgress(float partialTicks) => GetProgress(CraftTime / 2, partialTicks);

    private Vec3 GetFront(double distance)
    {
        Direction facing = Facing;
        return new Vec3(Pos.X + 0.5 + facing.StepX * distance, Pos.Y + 0.5, Pos.Z + 0.5 + facing.StepZ * distance);
    }

    private void Click(float pitch)
    {
        PlaySound(SoundType.NetheriteBlock.HitSound, ClickVolume, pitch);
        PlaySound(SoundEvents.WoodenTrapdoorOpen, ClackVolume, pitch);
    }

    private void PlaySound(SoundEvent sound, float volume, float pitch)
    {
        if (!Level.IsClientSide)
            Level.PlaySound(null, Pos, sound, SoundSource.Blocks, volume, pitch, SoundRange);
    }

    private void ShowCrafting()
    {
        float left = (float)_timer / CraftTime;
        if (left > 0.5f)
        {
            Vec3 aside = GetScatter(left * 0.5f);
            Vec3 at = GetFront(SparkDistance);
            Level.AddParticle(ParticleType.ParticleCrit, at.X + aside.X, at.Y + aside.Y, at.Z + aside.Z, 0.0, 0.0, 0.0,
                Array.Empty<int>());
            return;
        }

        if (_before.Items.Count == 0)
            return;
        _before = new CrafterGrid();
        ItemInstance made = _grid.GetMiddleItem();
        for (int i = 0; i < Crumbs && !made.IsEmpty(); i++)
        {
            Vec3 aside = GetScatter(CrumbCircle);
            Vec3 at = GetFront(SparkDistance);
            ItemCrumbs.Throw(Level, made, new Vec3(at.X + aside.X, at.Y + aside.Y, at.Z + aside.Z),
                new Vec3(aside.X * CrumbSpeed, aside.Y * CrumbSpeed, aside.Z * CrumbSpeed));
        }
    }

    private Vec3 GetScatter(float reach)
    {
        Direction right = Facing.GetCounterClockWise();
        float angle = Level.Random.NextFloat() * MathF.Tau;
        float along = MathF.Cos(angle) * reach;
        return new Vec3(right.StepX * along, MathF.Sin(angle) * reach, right.StepZ * along);
    }

    private void ShowExport()
    {
        Direction target = CrafterBlock.TargetOf(GetState());
        Vec3 at = GetFront(FrontDistance);
        Level.AddParticle(ParticleType.ParticleCrit, at.X + target.StepX, at.Y + target.StepY, at.Z + target.StepZ,
            0.0, 0.0, 0.0, Array.Empty<int>());
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        CrafterPhase before = Phase;
        bool wasBlank = _grid.IsBlank;
        ReadState(tag);
        if (before == CrafterPhase.Exporting && Phase == CrafterPhase.Waiting && !wasBlank && Level != null)
            ShowExport();
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        WriteState(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ReadState(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        WriteState(tag);
        return tag;
    }

    private void ReadState(CompoundTag tag)
    {
        Item = tag.Contains(ItemTag) ? new ItemInstance(tag.GetCompound(ItemTag)) : ItemInstance.Empty;
        Inputs.Load(tag.GetCompound(InputsTag));
        _container = null;
        _grid = CrafterGrid.Load(tag.GetList(GridTag, Tag.TagCompound));
        Phase = (CrafterPhase)tag.GetByte(PhaseTag);
        _before = Phase == CrafterPhase.Crafting
            ? CrafterGrid.Load(tag.GetList(BeforeTag, Tag.TagCompound))
            : new CrafterGrid();
        _timer = tag.GetInt(TimerTag);
        IsCovered = tag.GetBoolean(CoverTag);
    }

    private void WriteState(CompoundTag tag)
    {
        if (!Item.IsEmpty())
            tag.Put(ItemTag, Item.Save(new CompoundTag()));
        tag.Put(InputsTag, Inputs.Save());
        tag.Put(GridTag, _grid.Save());
        if (Phase == CrafterPhase.Crafting)
            tag.Put(BeforeTag, _before.Save());
        tag.PutByte(PhaseTag, (byte)Phase);
        tag.PutInt(TimerTag, _timer);
        tag.PutBoolean(CoverTag, IsCovered);
    }
}
