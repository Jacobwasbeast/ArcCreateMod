using ArcCreate.Notices;
using ArcCreate.Settings;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Placement;

public sealed class TrackItem : BlockItem
{
    internal const string Messages = "create.track.";
    private const float SelectVolume = 0.75f;
    private const float DenyPitch = 0.5f;
    private const float SoundRange = 16.0f;

    public TrackItem(TrackBlock block) : base(block)
    {
    }

    internal static bool IsHeldBy(Player player) => player.GetMainHandItem().GetItem() is TrackItem;

    internal static string FindStartProblem(Level level, BlockPos pos, BlockState state)
    {
        if (TrackBlock.ShapeOf(state).IsJunction)
            return "junction_start";
        return JointTrackBlockEntity.At(level, pos)?.Tilt.Angle != null ? "turn_start" : null;
    }

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (hand != InteractionHand.MainHand || held.GetItem() is not TrackItem || !SettingRights.MayChange(player))
            return InteractionResult.Pass;
        BlockState state = level.GetBlockState(hit.AsBlockPos);
        TrackStart? start = TrackStart.Read(held);
        if (!TrackBlock.Is(state) && (start == null || !player.IsSneaking()))
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        if (start == null)
            Select(player, level, hit.AsBlockPos, state, held);
        else if (player.IsSneaking())
            Clear(player, level, held);
        else
            Connect(player, level, held, start.Value, hit);
        return InteractionResult.Success;
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.IsSneaking() || !TrackStart.Exists(held))
            return base.Use(level, player, hand);
        if (!level.IsClientSide)
            Clear(player, level, held);
        return new InteractionResultHolder(InteractionResult.Success, held);
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (simulate || TrackStart.Read(held) is not { } start)
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (!level.IsClientSide)
            Connect(player, level, held, start,
                new HitResult(new Vec3(pos.X + hitX, pos.Y + hitY, pos.Z + hitZ), direction, pos));
        return InteractionResult.Success;
    }

    public override bool IsFoil(ItemInstance itemInstance)
    {
        return TrackStart.Exists(itemInstance) || base.IsFoil(itemInstance);
    }

    internal static void Refuse(Player player, string problem)
    {
        PlayerNotice.Tell(player, Messages + problem);
        Play(player, SoundEvents.NoteBass, 1.0f, DenyPitch);
    }

    private static void Select(Player player, Level level, BlockPos pos, BlockState state, ItemInstance held)
    {
        if (FindStartProblem(level, pos, state) is { } problem)
        {
            Refuse(player, problem);
            return;
        }

        TrackStart.Find(pos, state, TrackBlock.LookOf(player)).Write(held);
        Play(player, SoundEvents.ItemframeAddItem, SelectVolume, 1.0f);
    }

    private static void Clear(Player player, Level level, ItemInstance held)
    {
        TrackStart.Clear(held);
        PlayerNotice.Tell(player, Messages + "selection_cleared");
        Play(player, SoundEvents.ItemframeRemoveItem, SelectVolume, 1.0f);
    }

    private static void Connect(Player player, Level level, ItemInstance held, TrackStart start, HitResult hit)
    {
        if (TrackProposal.FindTarget(player, level, hit) is not { } target)
            return;
        TrackPlan plan = TrackProposal.Make(player, level, start, target.Pos, target.State,
            StretchedTurns.IsHeld(player));
        if (!plan.IsValid)
        {
            Refuse(player, plan.Problem);
            return;
        }

        TrackStart.Clear(held);
        TrackProposal.Build(player, level, plan);
        SoundType sounds = CreateTracks.Track.GetSoundType();
        level.PlaySound(null, target.Pos, sounds.PlaceSound, SoundSource.Blocks, (sounds.Volume + 1.0f) / 2.0f,
            sounds.Pitch * 0.8f, SoundRange);
    }

    private static void Play(Player player, SoundEvent sound, float volume, float pitch)
    {
        player.Level.PlaySound(null, new BlockPos(player.X, player.Y, player.Z), sound, SoundSource.Blocks, volume,
            pitch, SoundRange);
    }
}
