using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Shapes;
using ArcCreate.Trains.Curves;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Trains.Tracks;

public sealed class FakeTrackBlock : PropertyBlock
{
    private const int Oldest = 2;
    private const int QuietUpdate = (int)(UpdateFlag.Clients | UpdateFlag.NoObservers);

    public FakeTrackBlock() : base(Material.StructuralAir, Age)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Age, 0));
    }

    private static AbstractProperty<int> Age { get; } =
        (AbstractProperty<int>)IntegerProperty.Create("age", 0, Oldest);

    internal static void Fill(Level level, Curve curve)
    {
        BlockState state = CreateTracks.FakeTrack.DefaultBlockState;
        foreach (BlockPos pos in CurveCells.Find(curve))
        {
            if (!level.HasChunkAt(pos))
                continue;
            BlockState existing = level.GetBlockState(pos);
            if (existing.GetBlock() is FakeTrackBlock ? existing != state : CanReplace(existing))
                level.SetBlock(pos, state, QuietUpdate, false);
        }
    }

    internal static void Clear(Level level, Curve curve)
    {
        foreach (BlockPos pos in CurveCells.Find(curve))
            if (level.HasChunkAt(pos) && level.GetBlockState(pos).GetBlock() is FakeTrackBlock)
                level.RemoveBlock(pos);
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Invisible;

    public override bool CanContainLiquid(BlockState state) => true;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool MayReplaceWithPlace(LevelSource levelSource, BlockPos pos) => true;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos) => null;

    public override HitResult Clip(BlockState state, Level level, BlockPos pos, Vec3 from, Vec3 to) => null;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
    }

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override void RandomTick(Level level, BlockPos pos, BlockState state, Random random)
    {
        int age = state.GetValue(Age);
        if (age < Oldest)
            level.SetBlock(pos, state.SetValue(Age, age + 1), QuietUpdate, false);
        else
            level.RemoveBlock(pos);
    }

    private static bool CanReplace(BlockState state)
    {
        Material material = state.GetMaterial();
        return material.IsReplaceable() && (!material.IsLiquid() || material == Material.Water);
    }
}
