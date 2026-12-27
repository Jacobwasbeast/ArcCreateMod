using System;
using Arc.Api.BlockEntities;
using Arc.Api.Transfer;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Tanks;

public sealed class TankBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable
{
    internal const int MaxWidth = 3;
    internal const int MaxHeight = 32;
    internal const long BlockCapacity = 8 * FluidConstants.Bucket;

    private const string LooseTag = "Loose";
    private const string OffsetXTag = "OffsetX";
    private const string OffsetYTag = "OffsetY";
    private const string OffsetZTag = "OffsetZ";
    private const string WidthTag = "Width";
    private const string HeightTag = "Height";
    private const string WindowTag = "Window";
    private const string ContentTag = "Content";
    private const int SyncInterval = 8;

    private readonly bool _isCreative;
    private BlockPos _offset = BlockPos.Zero;
    private bool _isLoose = true;
    private bool _isChecked;
    private bool _changed = true;
    private bool _needsSync = true;
    private int _untilSync;
    private int _signal;
    private bool _hasWindows = true;
    private int _litLayers;

    public TankBlockEntity(bool isCreative)
    {
        _isCreative = isCreative;
        Cell = new FluidCell(BlockCapacity, () => _changed = true);
        Storage = isCreative ? new EndlessFluid(Cell) : Cell;
    }

    internal FluidCell Cell { get; }
    internal IStorage<FluidVariant> Storage { get; }
    internal EasedLevel Shown { get; } = new();
    internal int Width { get; private set; } = 1;
    internal int Height { get; private set; } = 1;
    internal int Size => Width * Width * Height;
    internal bool IsController => _offset.Equals(BlockPos.Zero);
    internal BlockPos ControllerPos => Pos.Offset(_offset);
    internal int Signal => Cell.Signal;

    internal TankBlockEntity Controller
    {
        get
        {
            if (IsController)
                return this;
            return PartAt(ControllerPos) is { IsController: true } tank ? tank : null;
        }
    }

    public override ulong GetType() => (_isCreative ? CreateMod.CreativeTankType : CreateMod.TankType).GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new TankBlockEntity(_isCreative);
        Clone(copy);
        return copy;
    }

    internal TankBlockEntity PartAt(BlockPos pos)
    {
        return Level.HasChunkAt(pos) && Level.GetBlockEntity(pos) is TankBlockEntity tank && !tank.IsRemoved() &&
               tank._isCreative == _isCreative
            ? tank
            : null;
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
        {
            Shown.Tick();
            return;
        }

        if (!_isChecked)
        {
            _isChecked = true;
            if (Level.HasChunkAt(ControllerPos) && Controller == null)
                Detach(FluidVariant.Blank, 0);
        }

        if (_isLoose)
        {
            _isLoose = false;
            new TankAssembly(this).Join();
        }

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

    internal void Detach(FluidVariant fluid, long amount)
    {
        _offset = BlockPos.Zero;
        Reshape(1, 1);
        Cell.Set(fluid, _isCreative ? Cell.Capacity : amount);
        _isLoose = true;
        _changed = true;
    }

    internal void Attach(TankBlockEntity controller)
    {
        BlockPos to = controller.Pos;
        _offset = new BlockPos(to.X - Pos.X, to.Y - Pos.Y, to.Z - Pos.Z);
        Reshape(1, 1);
        Take(controller);
        _isLoose = false;
        _changed = true;
    }

    internal void Settle() => _isLoose = false;

    internal void Reshape(int width, int height)
    {
        Width = width;
        Height = height;
        Cell.Resize(Size * BlockCapacity);
        if (_isCreative)
            Cell.Set(Cell.Resource, Cell.Capacity);
        _changed = true;
    }

    internal void ToggleWindows()
    {
        _hasWindows = !_hasWindows;
        _changed = true;
        Arrange();
    }

    internal void Arrange()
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

    private void Take(TankBlockEntity controller)
    {
        if (!Cell.IsEmpty)
            controller.Cell.Set(Cell.Resource, controller.Cell.Amount + Cell.Amount);
        Cell.Set(FluidVariant.Blank, 0);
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
            Arrange();
        }

        if (Signal == _signal)
            return;
        _signal = Signal;
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                for (int z = 0; z < Width; z++)
                {
                    BlockPos pos = Pos.Offset(x, y, z);
                    Level.UpdateNeighbourForOutputSignal(pos, Level.GetBlockState(pos).GetBlock());
                }
    }

    public void FromClientTag(CompoundTag tag)
    {
        Read(tag);
        Shown.Aim(Cell.Fill);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
        _isLoose = tag.GetBoolean(LooseTag);
        _litLayers = CountLitLayers();
        _signal = Signal;
        _changed = false;
        _needsSync = false;
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        tag.PutBoolean(LooseTag, _isLoose);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        _offset = new BlockPos(tag.GetInt(OffsetXTag), tag.GetInt(OffsetYTag), tag.GetInt(OffsetZTag));
        Reshape(Math.Clamp(tag.GetInt(WidthTag), 1, MaxWidth), Math.Clamp(tag.GetInt(HeightTag), 1, MaxHeight));
        _hasWindows = !tag.Contains(WindowTag) || tag.GetBoolean(WindowTag);
        Cell.Load(tag.GetCompound(ContentTag));
    }

    private void Write(CompoundTag tag)
    {
        tag.PutInt(OffsetXTag, _offset.X);
        tag.PutInt(OffsetYTag, _offset.Y);
        tag.PutInt(OffsetZTag, _offset.Z);
        tag.PutInt(WidthTag, Width);
        tag.PutInt(HeightTag, Height);
        tag.PutBoolean(WindowTag, _hasWindows);
        tag.Put(ContentTag, Cell.Save());
    }
}
