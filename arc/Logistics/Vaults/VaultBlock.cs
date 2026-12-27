using System.Collections.Generic;
using ArcCreate.Multiblocks;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Vaults;

public sealed class VaultBlock : BaseEntityBlock, IWorldlyContainerHolder, IWrenchable
{
    internal const string ContainerName = "block.create.item_vault";
    internal const int Slots = 20;

    public VaultBlock() : base(Material.Metal)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Axis, DirectionAxis.X).SetValue(Large, false));
    }

    internal static BooleanProperty Large { get; } = new("large");

    private static EnumProperty<DirectionAxis> Axis { get; } = new("axis", typeof(DirectionAxis),
        new HashSet<DirectionAxis> { DirectionAxis.X, DirectionAxis.Z });

    internal static bool IsVault(BlockState state) => state.GetBlock() is VaultBlock;

    internal static DirectionAxis AxisOf(BlockState state) => state.GetValue(Axis);

    internal static VaultBlockEntity Find(LevelSource level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as VaultBlockEntity)?.Controller;
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.VaultType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int data, LivingEntity placer)
    {
        BlockState clicked = level.GetBlockState(pos.Relative(direction.GetOpposite()));
        return DefaultBlockState.SetValue(Axis,
            IsVault(clicked) && !placer.IsSneaking() ? AxisOf(clicked) : placer.GetDirection().Axis);
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return Find(level, pos)?.Contents;
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return Find(level, pos)?.Contents.Signal ?? 0;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (face.Axis != DirectionAxis.Y || level.GetBlockEntity(pos) is not VaultBlockEntity vault)
            return false;
        DirectionAxis axis = AxisOf(state);
        MultiblockAssembly.Split(vault, axis);
        vault.Detach();
        DirectionAxis turned = axis == DirectionAxis.X ? DirectionAxis.Z : DirectionAxis.X;
        level.SetBlock(pos, DefaultBlockState.SetValue(Axis, turned), UpdateAll, false);
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        var vault = level.IsClientSide ? null : level.GetBlockEntity(pos) as VaultBlockEntity;
        vault?.DropContents();
        base.OnRemove(level, pos, state);
        if (vault != null)
            MultiblockAssembly.Split(vault, AxisOf(state));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis, Large }, 2);
    }
}
