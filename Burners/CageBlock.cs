using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcCreate.Burners;

public abstract class CageBlock : Block, IWrenchable
{
    protected const float SoundRange = 16.0f;
    private const int CrackleChance = 10;

    private static readonly AABB s_shape = AABB.NewPermanent(1.0 / 16.0, 0.0, 1.0 / 16.0, 15.0 / 16.0, 14.0 / 16.0,
        15.0 / 16.0);

    protected CageBlock() : base(Material.Metal)
    {
        DerivedInit();
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override Item GetResource(BlockState state, Random random, int lootBonus) => ItemFor(state);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(ItemFor(state));
    }

    protected virtual Item ItemFor(BlockState state) => CreateMod.EmptyBurner;

    protected static void Crackle(Level level, BlockPos pos, Random random, float volume, float range)
    {
        if (random.NextInt(CrackleChance) == 0)
            level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, SoundEvents.CampfireCrackle,
                SoundSource.Blocks, volume + random.NextFloat() * range, random.NextFloat() * 0.7f + 0.6f, false,
                SoundRange);
    }
}
