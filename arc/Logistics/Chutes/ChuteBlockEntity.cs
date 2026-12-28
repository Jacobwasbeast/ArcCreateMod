using System;
using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Machines;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Chutes;

public class ChuteBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable, IBeltTarget, IGoggleInfo
{
    private const string ItemTag = "Item";
    private const string PositionTag = "ItemPosition";
    private const float Middle = 0.5f;
    private const float Top = 1.0f;
    private const float Bottom = 0.0f;
    private const int Handful = 16;
    private const int RetryInterval = 5;
    private const int CrumbChance = 3;

    private readonly ChuteContainer _container;
    private readonly ChuteOutput _output;
    private readonly Predicate<ItemInstance> _accepts;
    private bool _isConnected;
    private bool _canCatch;
    private int _untilTake;

    public ChuteBlockEntity()
    {
        _container = new ChuteContainer(this);
        _output = new ChuteOutput(this);
        _accepts = Accepts;
        Air = new ChuteAir(this);
    }

    internal ItemInstance Item { get; private set; } = ItemInstance.Empty;
    internal float Position { get; private set; }
    internal float LastPosition { get; private set; }
    internal ChuteAir Air { get; }
    internal IWorldlyContainer Container => _container;
    internal BlockState State => Level.GetBlockState(Pos);

    public override ulong GetType() => CreateMod.ChuteType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ChuteBlockEntity();
        Clone(copy);
        return copy;
    }

    internal virtual bool IsActive => true;
    protected virtual int MostTaken => Handful;
    protected virtual bool TakesExactly => false;

    internal virtual bool Accepts(ItemInstance stack) => Item.IsEmpty();

    internal void SetItem(ItemInstance stack) => SetItem(stack, Air.Motion < 0.0f ? Top : Bottom);

    internal void SetItem(ItemInstance stack, float position)
    {
        Item = stack.IsEmpty() ? ItemInstance.Empty : stack;
        Position = LastPosition = position;
        _untilTake = 0;
        MarkChanged();
        if (!Item.IsEmpty())
            AndesiteAdvancements.Chute.AwardTo(this);
    }

    internal float GetPosition(float partialTicks) => LastPosition + (Position - LastPosition) * partialTicks;

    internal void MarkChanged()
    {
        if (Level.IsClientSide)
            return;
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    internal IStorage<ItemVariant> FindStorage(Direction side)
    {
        BlockPos pos = Pos.Relative(side);
        return Level.GetBlockState(pos).GetBlock() is BaseChuteBlock
            ? null
            : ItemStorage.Sided.Find(Level, pos, side.GetOpposite());
    }

    internal void Dismantle(BlockState state)
    {
        SetRemoved();
        if (!Item.IsEmpty())
            Block.PopResource(Level, Pos, Item);
        Item = ItemInstance.Empty;
        Air.Disconnect(state);
    }

    public bool CarriesFunnels => false;

    public bool AcceptsFrom(Direction movement) => _canCatch;

    public bool CanReceive(Direction movement) => _canCatch && Item.IsEmpty();

    public int CountRoom(ItemInstance stack, Direction movement)
    {
        return CanReceive(movement) && Accepts(stack) ? stack.GetCount() : 0;
    }

    public void Receive(BeltItem item, Direction movement)
    {
        if (!CanReceive(movement) || !Accepts(item.Stack))
            return;
        SetItem(item.Stack);
        item.Stack = ItemInstance.Empty;
    }

    public override void Tick()
    {
        LastPosition = Position;
        BlockState state = State;
        if (state.GetBlock() is not BaseChuteBlock block)
            return;
        float motion = Air.Motion;
        if (Level.IsClientSide)
        {
            Air.Show(block, state, motion);
        }
        else
        {
            if (!_isConnected)
                Air.Connect();
            _isConnected = true;
            _canCatch = CanCatch(block, state, motion);
            Air.Tick(block.FacingOf(state) == Direction.Down, motion);
            if (Item.IsEmpty())
                Take(motion);
        }

        if (!Item.IsEmpty())
            Move(motion);
    }

    private bool CanCatch(BaseChuteBlock block, BlockState state, float motion)
    {
        return block.IsOpen(state) &&
               BaseChuteBlock.FindFacing(Level.GetBlockState(Pos.Above())) != Direction.Down &&
               (motion <= 0.0f || ChuteLinks.CountInputs(Level, Pos) > 0);
    }

    private void Take(float motion)
    {
        if (motion == 0.0f || !IsActive || _untilTake-- > 0)
            return;
        _untilTake = RetryInterval;
        if (FindStorage(motion < 0.0f ? Direction.UP : Direction.Down) is not { } storage)
            return;
        ItemInstance taken = ItemStorages.Take(storage, MostTaken, TakesExactly, _accepts);
        if (!taken.IsEmpty())
            SetItem(taken);
    }

    protected void Hurry() => _untilTake = 0;

    private void Move(float motion)
    {
        float next = Position + motion;
        bool rises = motion > 0.0f;
        if (rises ? next <= Middle : next >= Middle)
        {
            Position = next;
            return;
        }

        if (!_output.TryMove(rises, true))
            Position = Middle;
        else if (rises ? next <= Top : next >= Bottom)
            Position = next;
        else
            _output.TryMove(rises, Level.IsClientSide);
    }

    void IGoggleInfo.AddGoggleInfo(InfoText text) => ChuteInfo.Add(text, this);

    public void FromClientTag(CompoundTag tag)
    {
        ItemInstance before = Item;
        Read(tag);
        if (Level == null || Item.IsEmpty() || ItemInstance.Matches(before, Item, true) ||
            Level.Random.NextInt(CrumbChance) != 0)
            return;
        ItemCrumbs.Throw(Level, Item, new Vec3(Pos.X + Level.Random.NextFloat(), Pos.Y + Level.Random.NextFloat(),
            Pos.Z + Level.Random.NextFloat()), new Vec3(0.0, 0.0, 0.0));
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        return tag;
    }

    protected virtual void Read(CompoundTag tag)
    {
        Item = tag.Contains(ItemTag) ? new ItemInstance(tag.GetCompound(ItemTag)) : ItemInstance.Empty;
        Position = LastPosition = tag.GetFloat(PositionTag);
        Air.Load(tag);
    }

    protected virtual void Write(CompoundTag tag)
    {
        if (!Item.IsEmpty())
            tag.Put(ItemTag, Item.Save(new CompoundTag()));
        tag.PutFloat(PositionTag, Position);
        Air.Save(tag);
    }
}
