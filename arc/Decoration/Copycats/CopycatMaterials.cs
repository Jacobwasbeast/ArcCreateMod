using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Copycats;

internal static class CopycatMaterials
{
    private static readonly Tag<Block> s_allowed = TagRegistry.Block(new Identifier(CreateMod.Id, "copycat_allow"));
    private static readonly Tag<Block> s_denied = TagRegistry.Block(new Identifier(CreateMod.Id, "copycat_deny"));

    internal static BlockState Plain => CreateCopycats.Base.DefaultBlockState;

    internal static bool IsPlain(BlockState material) => material.GetBlock() == CreateCopycats.Base;

    internal static BlockState Get(LevelSource level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is CopycatBlockEntity copycat ? copycat.Material : Plain;
    }

    internal static Block FindBlock(LevelSource level, BlockPos pos)
    {
        Block block = level.GetBlock(pos);
        return block is CopycatBlock ? Get(level, pos).GetBlock() : block;
    }

    internal static bool IsBars(BlockState material)
    {
        return material.GetBlock() is ThinFenceBlock && material.GetMaterial() == Material.Metal;
    }

    internal static bool IsTrapdoor(BlockState material) => material.GetBlock() is TrapDoorBlock;

    internal static bool IsClear(BlockState material)
    {
        return material.GetBlock().GetRenderLayer() == RenderLayers.Translucent;
    }

    internal static bool Blend(BlockState material, BlockState other)
    {
        return material.GetBlock() is HalfTransparentBlock && material.GetBlock() == other.GetBlock();
    }

    internal static bool MayFill(Block block)
    {
        if (block.BlockEntity)
            return s_allowed.Contains(block);
        return block is ThinFenceBlock or TrapDoorBlock ||
               block is not StairBlock && block.IsCubeShaped(block.DefaultBlockState);
    }

    internal static BlockState Find(CopycatBlock copycat, Level level, BlockPos pos, ItemInstance stack,
        Direction face)
    {
        if (stack.IsEmpty() || stack.GetItem() is not BlockItem { Block: var block } || block is CopycatBlock)
            return null;
        BlockState material = block.GetBlockState(stack.AuxValue);
        if (!s_allowed.Contains(block) && !copycat.AcceptsAnyway(material) &&
            (s_denied.Contains(block) || !FillsBlock(material, level, pos)))
            return null;
        return MaterialTurning.Face(material, face);
    }

    private static bool FillsBlock(BlockState material, Level level, BlockPos pos)
    {
        Block block = material.GetBlock();
        if (block.BlockEntity || block is StairBlock)
            return false;
        AABB shape = block.GetShape(material, level, pos);
        return shape.MinX == 0.0 && shape.MinY == 0.0 && shape.MinZ == 0.0 && shape.MaxX == 1.0 && shape.MaxY == 1.0 &&
               shape.MaxZ == 1.0 && material.GetClipAABB(level, pos) != Block.NullAABB;
    }
}
