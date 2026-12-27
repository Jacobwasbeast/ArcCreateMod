using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Pistons;

public sealed class MechanicalPistonBlock : SidewaysKineticBlock
{
    private const double Depth = 12.0;
    private const float SlimeVolume = 0.5f;
    private const float SoundRange = 16.0f;

    private static readonly FacingBoxes s_moving = new(Depth);
    private static readonly BoxShape s_extended = new((0, 0, 0, 16, 12, 16), (6, 12, 6, 10, 16, 10));
    private static readonly Tag<Item> s_slimeBalls = TagRegistry.Item(new Identifier("c", "slime_balls"));

    private readonly MechanicalPistonBlock _stickyForm;

    public MechanicalPistonBlock(MechanicalPistonBlock stickyForm) : base(Material.Wood)
    {
        _stickyForm = stickyForm;
        StoresAllStates = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(AlongFirst, false)
            .SetValue(State, PistonState.Retracted));
    }

    internal static EnumProperty<PistonState> State { get; } = new("state", typeof(PistonState),
        new HashSet<PistonState> { PistonState.Retracted, PistonState.Moving, PistonState.Extended });

    internal bool IsSticky => _stickyForm == null;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateContraptions.PistonType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        Direction facing = FacingOf(state);
        PistonState piston = state.GetValue(State);
        if (piston == PistonState.Retracted)
            return base.GetShape(state, levelSource, pos);
        return piston == PistonState.Moving
            ? s_moving.Get(facing)
            : s_extended.GetOutline(facing, AxisMath.Across(facing.Axis, true));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        Direction facing = FacingOf(state);
        if (state.GetValue(State) == PistonState.Extended)
            s_extended.Collide(pos, entityBox, collidingBoxes, facing, AxisMath.Across(facing.Axis, true));
        else
            AddCollisionAABB(pos, entityBox, collidingBoxes, GetShape(state, level, pos));
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (!player.MayBuild() || player.IsSneaking())
            return false;
        ItemInstance held = player.GetMainHandItem();
        return held.IsEmpty() || TakesSlime(state) && s_slimeBalls.Contains(held.GetItem());
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!TestUse(level, pos, state, player))
            return false;
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty())
        {
            if (!level.IsClientSide && level.GetBlockEntity(pos) is MechanicalPistonBlockEntity piston)
                piston.StartOrStop();
            return true;
        }

        if (direction != FacingOf(state))
            return false;
        if (level.IsClientSide)
        {
            level.AddParticle(ParticleType.ParticleSlime, pos.X + hitX, pos.Y + hitY, pos.Z + hitZ, 0.0, 0.0, 0.0,
                System.Array.Empty<int>());
            return true;
        }

        level.PlaySound(null, pos, SoundEvents.SlimeSquish, SoundSource.Blocks, SlimeVolume, 1.0f, SoundRange);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        level.SetBlockAndUpdate(pos, _stickyForm.DefaultBlockState.SetValue(Facing, direction)
            .SetValue(AlongFirst, state.GetValue(AlongFirst)));
        return true;
    }

    private bool TakesSlime(BlockState state) => !IsSticky && state.GetValue(State) == PistonState.Retracted;

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        Direction back = FacingOf(state).GetOpposite();
        if (!level.IsClientSide && fromPos == pos.Relative(back) &&
            PistonLine.IsPole(level.GetBlockState(fromPos), back.Axis))
            (level.GetBlockEntity(pos) as MechanicalPistonBlockEntity)?.ForgetError();
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        return state.GetValue(State) == PistonState.Retracted && base.Turn(level, pos, state, face, player);
    }

    public override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (!level.IsClientSide)
            PistonLine.BreakAround(level, pos, FacingOf(state), !player.Abilities.Instabuild);
        return base.PlayerWillDestroy(level, pos, state, player);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is MechanicalPistonBlockEntity { IsRunning: true } piston)
        {
            piston.Disassemble();
            PistonLine.BreakAround(level, pos, FacingOf(state), true);
        }

        base.OnRemove(level, pos, state);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, AlongFirst, State }, 3);
    }
}
