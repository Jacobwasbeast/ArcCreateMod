using System.Collections.Generic;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Steam.Whistles;

public sealed class WhistleExtensionBlock : Block, IWrenchable, IStrippable
{
    private const float UpperHalf = 0.5f;

    public WhistleExtensionBlock() : base(Material.Metal)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Shape, ExtensionShape.Single)
            .SetValue(WhistleBlock.Size, WhistleSize.Medium));
    }

    internal static EnumProperty<ExtensionShape> Shape { get; } = new("shape", typeof(ExtensionShape),
        new HashSet<ExtensionShape> { ExtensionShape.Single, ExtensionShape.Double, ExtensionShape.Connected });

    private static BlockPos FindRoot(LevelSource level, BlockPos pos)
    {
        BlockPos root = pos.Below();
        while (level.GetBlockState(root).GetBlock() is WhistleExtensionBlock)
            root = root.Below();
        return root;
    }

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return WhistleShapes.GetExtension(state.GetValue(WhistleBlock.Size), state.GetValue(Shape));
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        WhistleBlock.QueuePitch(level, FindRoot(level, pos));
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        WhistleBlock.QueuePitch(level, FindRoot(level, pos));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        BlockState below = level.GetBlockState(pos.Below());
        if (!CanStandOn(below))
        {
            level.DestroyBlock(pos, false);
            return;
        }

        BlockState fitted = state.SetValue(WhistleBlock.Size, below.GetValue(WhistleBlock.Size));
        if (level.GetBlockState(pos.Above()).GetBlock() is WhistleExtensionBlock)
            fitted = fitted.SetValue(Shape, ExtensionShape.Connected);
        else if (state.GetValue(Shape) == ExtensionShape.Connected)
            fitted = fitted.SetValue(Shape, ExtensionShape.Double);
        if (fitted == state)
            return;
        level.SetBlock(pos, fitted, UpdateAll, false);
        WhistleBlock.QueuePitch(level, FindRoot(level, pos));
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return WhistleBlock.IsWhistle(player.GetMainHandItem());
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        BlockPos root = FindRoot(level, pos);
        return level.GetBlockState(root).GetBlock() is WhistleBlock whistle && whistle.Use(level, root,
            level.GetBlockState(root), player, hand, direction, hitX, hitY, hitZ, clientSide);
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        BlockPos root = FindRoot(level, pos);
        BlockState whistle = level.GetBlockState(root);
        return whistle.GetBlock() is WhistleBlock block && block.Turn(level, root, whistle, face, player);
    }

    public bool Strip(Level level, BlockPos pos, BlockState state, Player player, float hitX, float hitY,
        float hitZ)
    {
        if (hitY < UpperHalf || state.GetValue(Shape) == ExtensionShape.Single)
            return false;
        level.SetBlock(pos, state.SetValue(Shape, ExtensionShape.Single), UpdateAll, false);
        WhistleBlock.QueuePitch(level, FindRoot(level, pos));
        WrenchItem.PlayRemoval(level, pos);
        return true;
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => null;

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(CreateSteam.Whistle);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Shape, WhistleBlock.Size }, 2);
    }

    private static bool CanStandOn(BlockState below)
    {
        return below.GetBlock() is WhistleBlock ||
               below.GetBlock() is WhistleExtensionBlock && below.GetValue(Shape) != ExtensionShape.Single;
    }
}
