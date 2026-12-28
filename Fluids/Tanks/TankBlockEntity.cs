using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ArcCreate.Burners;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Multiblocks;
using ArcCreate.Settings.Server;
using ArcCreate.Steam;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Tanks;

public sealed class TankBlockEntity : MultiblockEntity, IBlockEntityClientSerializable,
    ITickable, IHeatUser, IGoggleInfo
{
    internal const string ContentTag = "Content";

    private const string WindowTag = "Window";
    private const string BoilerTag = "Boiler";
    private const int SyncInterval = 8;

    private readonly IStorage<FluidVariant> _contents;
    private bool _changed = true;
    private bool _needsSync = true;
    private int _untilSync;
    private int _signal;
    private bool _hasWindows = true;
    private int _litLayers;

    public TankBlockEntity(bool isCreative)
    {
        IsCreative = isCreative;
        Cell = new FluidCell(BlockCapacity, () => _changed = true);
        _contents = isCreative ? new EndlessFluid(Cell) : Cell;
        Boiler = new Boiler(this);
    }

    internal static long BlockCapacity => FluidSettings.TankBuckets.Value * FluidConstants.Bucket;

    internal FluidCell Cell { get; }
    internal Boiler Boiler { get; }
    internal bool IsCreative { get; }
    internal IStorage<FluidVariant> Storage => Boiler.IsActive ? Boiler.Supply : _contents;
    internal EasedLevel Shown { get; } = new();
    internal int Height => Length;
    internal TankBlockEntity Controller => (TankBlockEntity)FindController();
    internal override DirectionAxis MainAxis => DirectionAxis.Y;
    internal override bool HasContent => !Cell.IsEmpty;
    internal int Signal => Cell.Signal;

    public override ulong GetType() => (IsCreative ? CreateMod.CreativeTankType : CreateMod.TankType).GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new TankBlockEntity(IsCreative);
        Clone(copy);
        return copy;
    }

    internal override int GetMaxLength(int width) => FluidSettings.TallestTank.Value;

    internal override bool CanJoin(MultiblockEntity other)
    {
        return !HasContent || !other.HasContent || Cell.Resource.Equals(((TankBlockEntity)other).Cell.Resource);
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
        {
            Shown.Tick();
            Boiler.TickClient();
            return;
        }

        Assemble();
        _changed |= Boiler.TickServer();
        if (_changed)
            Publish();
        if (_untilSync > 0)
            _untilSync--;
        else if (_needsSync)
        {
            _needsSync = false;
            _untilSync = SyncInterval;
            this.Sync();
        }
    }

    internal void Fill(FluidVariant fluid)
    {
        Cell.Set(fluid, Cell.Capacity);
        _changed = true;
    }

    internal override void Disband(List<MultiblockEntity> parts)
    {
        FluidVariant fluid = Cell.Resource;
        long left = Cell.Amount;
        base.Disband(parts);
        foreach (MultiblockEntity part in parts)
        {
            FluidCell cell = ((TankBlockEntity)part).Cell;
            long share = Math.Min(BlockCapacity, left);
            left -= share;
            cell.Set(fluid, IsCreative ? cell.Capacity : share);
            ((TankBlockEntity)part).Boiler.Clear();
        }
    }

    void IHeatUser.OnHeatChanged() => Controller?.Boiler.MarkHeatChanged();

    internal void UpdateBoiler()
    {
        bool wasActive = Boiler.IsActive;
        if (!Boiler.CountParts())
            return;
        _changed = true;
        if (wasActive || !Boiler.IsActive)
            return;
        _hasWindows = false;
        ArrangeBlocks();
    }

    internal void ToggleWindows()
    {
        if (Boiler.IsActive)
            return;
        _hasWindows = !_hasWindows;
        _changed = true;
        ArrangeBlocks();
    }

    internal override void Arrange()
    {
        ArrangeBlocks();
        UpdateBoiler();
    }

    private void ArrangeBlocks()
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                for (int z = 0; z < Width; z++)
                    Arrange(Pos.Offset(x, y, z), y, _hasWindows ? TankShape.At(Width, x, z) : TankShape.Plain);
    }

    private void Arrange(BlockPos pos, int layer, TankShape shape)
    {
        BlockState state = Level.GetBlockState(pos);
        if (state.GetBlock() is not TankBlock)
            return;
        BlockState arranged = state.SetValue(TankBlock.Bottom, layer == 0).SetValue(TankBlock.Top, layer == Height - 1)
            .SetValue(TankBlock.Shape, shape).SetValue(TankBlock.Lit, layer < _litLayers);
        if (arranged != state)
            Level.SetBlock(pos, arranged, Block.UpdateClients, false);
    }

    private int CountLitLayers()
    {
        if (Cell.IsEmpty || Cell.Resource.Fluid.DefaultBlockState.GetLightEmission() == 0)
            return 0;
        return Math.Min((int)(Cell.Fill * Height) + 1, Height);
    }

    protected override void MoveContentTo(MultiblockEntity controller)
    {
        FluidCell cell = ((TankBlockEntity)controller).Cell;
        if (!Cell.IsEmpty)
            cell.Set(Cell.Resource, cell.Amount + Cell.Amount);
        Cell.Set(FluidVariant.Blank, 0);
        Boiler.Clear();
    }

    protected override void CopySettings(MultiblockEntity next)
    {
        ((TankBlockEntity)next)._hasWindows = _hasWindows;
    }

    protected override void OnReshaped()
    {
        Cell.Resize(Size * BlockCapacity);
        if (IsCreative)
            Cell.Set(Cell.Resource, Cell.Capacity);
        _changed = true;
    }

    private void Publish()
    {
        _changed = false;
        _needsSync = true;
        Level.BlockEntityChanged(Pos, this);
        if (!IsController)
            return;
        int litLayers = CountLitLayers();
        if (litLayers != _litLayers)
        {
            _litLayers = litLayers;
            ArrangeBlocks();
        }

        if (Signal == _signal)
            return;
        _signal = Signal;
        UpdateSignals();
    }

    void IGoggleInfo.AddGoggleInfo(InfoText text)
    {
        if (IsCreative || Controller is not { } controller)
            return;
        if (controller.Boiler.IsActive)
            BoilerInfo.Add(text, controller.Boiler);
        else
            FluidInfo.Add(text, controller.Cell);
    }

    public void FromClientTag(CompoundTag tag)
    {
        ReadShape(tag);
        Read(tag);
        Shown.Aim(Cell.Fill);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        WriteShape(tag);
        Write(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
        _litLayers = CountLitLayers();
        _signal = Signal;
        _changed = false;
        _needsSync = false;
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        _hasWindows = !tag.Contains(WindowTag) || tag.GetBoolean(WindowTag);
        Cell.Load(tag.GetCompound(ContentTag));
        Boiler.Load(tag.GetCompound(BoilerTag));
    }

    private void Write(CompoundTag tag)
    {
        tag.PutBoolean(WindowTag, _hasWindows);
        tag.Put(ContentTag, Cell.Save());
        if (Boiler.IsActive)
            tag.Put(BoilerTag, Boiler.Save());
    }
}
