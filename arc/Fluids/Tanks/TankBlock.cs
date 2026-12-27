using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Storage;
using ArcCreate.Multiblocks;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Tanks;

public sealed class TankBlock : BaseEntityBlock, IWrenchable, IMovedFluidHolder
{
    private const int LitLight = 12;

    private readonly bool _isCreative;

    public TankBlock(bool isCreative) : base(Material.Metal)
    {
        _isCreative = isCreative;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Top, true).SetValue(Bottom, true)
            .SetValue(Shape, TankShape.Window).SetValue(Lit, false));
    }

    internal static BooleanProperty Top { get; } = new("top");
    internal static BooleanProperty Bottom { get; } = new("bottom");
    internal static BooleanProperty Lit { get; } = new("lit");

    internal static EnumProperty<TankShape> Shape { get; } = new("shape", typeof(TankShape), new HashSet<TankShape>
    {
        TankShape.Plain, TankShape.Window, TankShape.WindowNorthWest, TankShape.WindowSouthWest,
        TankShape.WindowNorthEast, TankShape.WindowSouthEast
    });

    internal static TankBlockEntity Find(LevelSource level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as TankBlockEntity)?.Controller;
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsTransparent(BlockState state) => true;

    public override int GetLightEmission(BlockState state) => state.GetValue(Lit) ? LitLight : 0;

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return (_isCreative ? CreateMod.CreativeTankType : CreateMod.TankType).Instantiate();
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return Find(level, pos)?.Signal ?? 0;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (Find(level, pos) is not { } tank)
            return false;
        tank.ToggleWindows();
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        var tank = level.IsClientSide ? null : level.GetBlockEntity(pos) as TankBlockEntity;
        base.OnRemove(level, pos, state);
        if (tank != null)
            MultiblockAssembly.Split(tank, tank.MainAxis);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && fromPos == pos.Below())
            Find(level, pos)?.Boiler.MarkHeatChanged();
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return CanUse(player, InteractionHand.MainHand);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!CanUse(player, hand))
            return false;
        if (level.IsClientSide || Find(level, pos) is not { } tank)
            return true;
        FluidVariant poured = HeldFluid.Pour(player, hand, tank.Storage, true);
        if (poured.IsBlank && HeldFluid.Draw(player, hand, tank.Storage, true).IsBlank)
            return true;
        if (_isCreative)
            tank.Fill(poured);
        return true;
    }

    MovedFluid IMovedFluidHolder.Mount(MovedBlock block)
    {
        return MultiblockEntity.ReadControllerSize(block.Data) is int size
            ? new MovedFluid(block, TankBlockEntity.ContentTag, size * TankBlockEntity.BlockCapacity, _isCreative)
            : null;
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Top, Bottom, Shape, Lit }, 4);
    }

    private bool CanUse(Player player, InteractionHand hand)
    {
        return (_isCreative || player.IsCreative()) && HeldFluid.IsContainer(player, hand);
    }
}
