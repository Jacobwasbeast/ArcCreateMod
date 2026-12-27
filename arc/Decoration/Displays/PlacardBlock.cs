using System;
using ArcCreate.Decoration.Metalwork;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Displays;

public sealed class PlacardBlock : HorizontalBlock, IEntityBlock, IGirderFixture
{
    private const int Signal = 15;
    private const int PulseLength = 19;
    private const int Sparks = 10;
    private const double SparkDistance = 0.45;
    private const double SparkGreen = 0.2;
    private const float SoundRange = 16.0f;
    private const float ConfirmVolume = 0.5f;
    private const float ConfirmPitch = 0.8f;
    private const float DenyPitch = 0.5f;

    private static readonly DirectionalBoxes s_shapes = new((2.0, 0.0, 2.0, 14.0, 3.0, 14.0));

    public PlacardBlock() : base(Material.Metal, Face, Facing, Powered)
    {
        BlockEntity = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Face, GrindstoneBlock.Wall)
            .SetValue(Facing, Direction.North).SetValue(Powered, false));
    }

    private static AbstractProperty<AttachFace> Face => GrindstoneBlock.Face;

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    internal static AttachFace FaceOf(BlockState state) => state.GetValue(Face);

    internal static Direction OutwardOf(BlockState state)
    {
        AttachFace face = FaceOf(state);
        if (face == GrindstoneBlock.Wall)
            return FacingOf(state);
        return face == GrindstoneBlock.Ceiling ? Direction.Down : Direction.UP;
    }

    public Direction GetGirderSide(BlockState state) => OutwardOf(state);

    public BlockEntity NewBlockEntity(Level level, int data) => CreateDisplays.PlacardType.Instantiate();

    public override bool CanContainLiquid(BlockState state) => true;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override bool MayPlace(Level level, BlockPos pos, Direction direction) => MayPlace(level, pos);

    public override bool MayPlace(Level level, BlockPos pos)
    {
        if (!base.MayPlace(level, pos))
            return false;
        foreach (Direction side in Direction.Values)
            if (Holds(level, pos, side))
                return true;
        return false;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        foreach (Direction side in PlacementAssist.SortByLook(placer, direction))
        {
            if (!Holds(level, pos, side))
                continue;
            if (side == Direction.UP)
                return Place(GrindstoneBlock.Ceiling, placer.GetDirection());
            return side == Direction.Down
                ? Place(GrindstoneBlock.Floor, placer.GetDirection().GetOpposite())
                : Place(GrindstoneBlock.Wall, side.GetOpposite());
        }

        return DefaultBlockState;
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return Holds(level, pos, OutwardOf(state).GetOpposite());
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide || CanSurvive(level, pos, state))
            return;
        SpawnResources(level, pos, state, 0);
        level.RemoveBlock(pos);
    }

    public override bool IsSignalSource(BlockState state) => true;

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return state.GetValue(Powered) ? Signal : 0;
    }

    public override int GetDirectSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return OutwardOf(state) == direction ? GetSignal(state, levelSource, pos, direction) : 0;
    }

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (player.IsSneaking() || held.IsEmpty() || level.GetBlockEntity(pos) is not PlacardBlockEntity placard)
            return false;
        if (placard.Item.IsEmpty())
            return player.Abilities.MayBuild && Hang(level, pos, player, held, placard);
        if (state.GetValue(Powered))
            return false;
        if (level.IsClientSide)
            return true;
        if (!placard.Item.SameItemWithTags(held, null))
        {
            level.PlaySound(null, pos, SoundEvents.NoteBass, SoundSource.Players, 1.0f, DenyPitch, SoundRange);
            return true;
        }

        level.PlaySound(null, pos, SoundEvents.NoteBell, SoundSource.Players, ConfirmVolume, ConfirmPitch, SoundRange);
        SetPowered(level, pos, state, true);
        level.AddToTickNextTick(pos, this, PulseLength);
        Sparkle(level, pos, OutwardOf(state));
        return true;
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (!level.IsClientSide && state.GetValue(Powered))
            SetPowered(level, pos, state, false);
    }

    public override void Attack(Level level, BlockPos pos, Player player)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not PlacardBlockEntity placard ||
            placard.Item.IsEmpty())
            return;
        player.Inventory.PlaceItemBackInInventory(level, placard.Item);
        placard.SetItem(ItemInstance.Empty);
        level.PlaySound(null, pos, SoundEvents.ItemframeRemoveItem, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide)
        {
            if (state.GetValue(Powered))
                UpdateNeighbours(level, pos, state);
            if (level.GetBlockEntity(pos) is PlacardBlockEntity placard && !placard.Item.IsEmpty())
                PopResource(level, pos, placard.Item);
        }

        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    protected override BoxSet GetBoxes(BlockState state) => s_shapes.Get(OutwardOf(state));

    private static bool Hang(Level level, BlockPos pos, Player player, ItemInstance held, PlacardBlockEntity placard)
    {
        if (level.IsClientSide)
            return true;
        ItemInstance hung = held.Copy();
        hung.SetCount(1);
        placard.SetItem(hung);
        level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        return true;
    }

    private static bool Holds(Level level, BlockPos pos, Direction side)
    {
        BlockPos beside = pos.Relative(side);
        return level.GetBlockState(beside).GetClipAABB(level, beside) != null;
    }

    private static void Sparkle(Level level, BlockPos pos, Direction outward)
    {
        for (int i = 0; i < Sparks; i++)
        {
            (float sin, float cos) = MathF.SinCos(level.Random.NextFloat() * MathF.Tau);
            double x = outward.Axis == DirectionAxis.X ? -outward.StepX : cos;
            double y = outward.Axis == DirectionAxis.Y ? -outward.StepY : sin;
            double z = outward.Axis == DirectionAxis.Z ? -outward.StepZ :
                outward.Axis == DirectionAxis.X ? cos : sin;
            level.SendParticles(ParticleType.ParticleRedDust, pos.X + 0.5 + x * SparkDistance,
                pos.Y + 0.5 + y * SparkDistance, pos.Z + 0.5 + z * SparkDistance, 0, 1.0, SparkGreen, 0.0, 1.0,
                Array.Empty<int>());
        }
    }

    private BlockState Place(AttachFace face, Direction facing)
    {
        return DefaultBlockState.SetValue(Face, face).SetValue(Facing, facing);
    }

    private void SetPowered(Level level, BlockPos pos, BlockState state, bool isPowered)
    {
        level.SetBlock(pos, state.SetValue(Powered, isPowered), UpdateAll, false);
        UpdateNeighbours(level, pos, state);
    }

    private void UpdateNeighbours(Level level, BlockPos pos, BlockState state)
    {
        level.UpdateNeighborsAt(pos, this, false);
        level.UpdateNeighborsAt(pos.Relative(OutwardOf(state).GetOpposite()), this, false);
    }
}
