using System.Collections.Generic;
using ArcCreate.Fluids.Tanks;
using ArcCreate.Kinetics;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Steam.Whistles;

public sealed class WhistleBlock : BaseEntityBlock, IWrenchable, IBoilerPart
{
    private const int MostExtensions = 6;
    private const float GrowRange = 16.0f;

    public WhistleBlock() : base(Material.Metal)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(Powered, false)
            .SetValue(Size, WhistleSize.Medium).SetValue(Wall, false));
    }

    public bool IsEngine => false;

    internal static EnumProperty<WhistleSize> Size { get; } =
        new("size", typeof(WhistleSize), new HashSet<WhistleSize>(WhistleSize.All));

    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;
    private static BooleanProperty Powered { get; } = new("powered");
    private static BooleanProperty Wall { get; } = new("wall");

    internal static bool IsPowered(BlockState state) => state.GetValue(Powered);

    internal static Direction GetFacing(BlockState state) => state.GetValue(Facing);

    internal static bool IsWhistle(ItemInstance held) => held.GetItem() == Item.ByBlock(CreateSteam.Whistle);

    internal static void QueuePitch(Level level, BlockPos pos)
    {
        if (!level.IsClientSide && level.GetBlockState(pos).GetBlock() is WhistleBlock whistle &&
            !level.IsBlockToBeTickedAt(pos, whistle))
            level.AddToTickNextTick(pos, whistle, 1);
    }

    internal static void Grow(Level level, BlockPos pos)
    {
        WhistleSize size = level.GetBlockState(pos).GetValue(Size);
        for (int i = 1; i <= MostExtensions; i++)
        {
            BlockPos next = pos.Above(i);
            BlockState state = level.GetBlockState(next);
            if (state.GetBlock() is WhistleExtensionBlock)
            {
                if (state.GetValue(WhistleExtensionBlock.Shape) != ExtensionShape.Single)
                    continue;
                level.SetBlock(next, state.SetValue(WhistleExtensionBlock.Shape, ExtensionShape.Double), UpdateAll,
                    false);
                QueuePitch(level, pos);
                PlayGrowth(level, next, i * 2);
                return;
            }

            if (!PlacementAid.IsFree(level, next))
                return;
            level.SetBlock(next, CreateSteam.WhistleExtension.DefaultBlockState.SetValue(Size, size), UpdateAll,
                false);
            PlayGrowth(level, next, i * 2 - 1);
            return;
        }
    }

    private static void PlayGrowth(Level level, BlockPos pos, int note)
    {
        SoundType sounds = CreateSteam.Whistle.GetSoundType();
        float volume = (sounds.Volume + 1.0f) / 2.0f;
        float pitch = WhistleBlockEntity.PitchOf(note);
        level.PlaySound(null, pos, SoundEvents.NoteXylophone, SoundSource.Blocks, volume / 4.0f, pitch, GrowRange);
        level.PlaySound(null, pos, sounds.HitSound, SoundSource.Blocks, volume, pitch, GrowRange);
    }

    public Direction GetTankSide(BlockState state)
    {
        return state.GetValue(Wall) ? state.GetValue(Facing) : Direction.Down;
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateSteam.WhistleType.Instantiate();

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return WhistleShapes.GetOutline(state.GetValue(Size), GetTankSide(state).GetOpposite());
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        WhistleShapes.Collide(pos, entityBox, collidingBoxes, state.GetValue(Size),
            GetTankSide(state).GetOpposite());
    }

    public override bool MayPlace(Level level, BlockPos pos, Direction direction)
    {
        Direction side = direction.Axis == DirectionAxis.Y ? Direction.Down : direction.GetOpposite();
        return base.MayPlace(level, pos, direction) && IsTank(level, pos.Relative(side));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        bool isOnWall = direction.Axis != DirectionAxis.Y;
        return DefaultBlockState.SetValue(Wall, isOnWall).SetValue(Powered, level.HasNeighborSignal(pos))
            .SetValue(Facing, isOnWall ? direction.GetOpposite() : placer.GetDirection());
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        if (level.IsClientSide)
            return;
        TankBlock.Find(level, pos.Relative(GetTankSide(state)))?.UpdateBoiler();
        QueuePitch(level, pos);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        if (!level.IsClientSide)
            TankBlock.Find(level, pos.Relative(GetTankSide(state)))?.UpdateBoiler();
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        BlockPos tank = pos.Relative(GetTankSide(state));
        if (fromPos == tank && !IsTank(level, tank))
            level.DestroyBlock(pos, true);
        else if (state.GetValue(Powered) != level.HasNeighborSignal(pos))
            level.SetBlock(pos, state.SetValue(Powered, !state.GetValue(Powered)), UpdateClients, false);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        (level.GetBlockEntity(pos) as WhistleBlockEntity)?.MeasurePitch();
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return IsWhistle(player.GetMainHandItem());
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!IsWhistle(player.GetItemInHand(hand)))
            return false;
        if (!level.IsClientSide)
            Grow(level, pos);
        return true;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        level.SetBlock(pos, state.SetValue(Size, state.GetValue(Size).Next), UpdateAll, false);
        return true;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(state.GetValue(Facing)));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, Powered, Size, Wall }, 4);
    }

    private static bool IsTank(Level level, BlockPos pos) => level.GetBlockState(pos).GetBlock() is TankBlock;
}
