using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Advancements;
using ArcCreate.Notices;
using ArcCreate.Settings;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Targets;

public sealed class TargetItem : BlockItem
{
    internal const string Messages = "create.track_target.";
    internal const double CurveRange = 48.0;

    private const double Range = 16.0;
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;
    private const float ClearPitch = 0.5f;
    private const float DenyVolume = 0.5f;
    private const float SoundRange = 16.0f;

    internal TargetItem(Block block, EdgePointKind kind) : base(block)
    {
        Kind = kind;
    }

    internal EdgePointKind Kind { get; }

    internal static ArcBlockSettings MakeSettings()
    {
        return ArcBlockSettings.Of(Material.Metal, MaterialColor.Podzol).Strength(Hardness, Resistance)
            .Sounds(SoundType.Metal).BreakByTool(ArcToolTags.Pickaxes).NonOpaque();
    }

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (hand != InteractionHand.MainHand || held.GetItem() is not TargetItem item ||
            !SettingRights.MayChange(player))
            return InteractionResult.Pass;
        BlockPos pos = hit.AsBlockPos;
        bool isTrack = TrackBlock.Is(level.GetBlockState(pos));
        TrackPick? pick = TrackPick.Read(held);
        if (!isTrack && (pick == null || !player.IsSneaking()))
            return InteractionResult.Pass;
        if (level.IsClientSide)
            return InteractionResult.Success;
        if (pick != null && player.IsSneaking())
            Clear(player, held);
        else
            item.Select(player, held, TargetAim.Find(level, pos, TrackBlock.LookOf(player)));
        return InteractionResult.Success;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!simulate && TrackPick.Read(held) == null)
        {
            Tell(player, "missing");
            return InteractionResult.Fail;
        }

        if (simulate || TrackPick.Read(held) is not { } pick)
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        BlockPos placed = level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos)
            ? pos
            : pos.Relative(direction);
        double range = pick.CurveTarget == null ? Range : CurveRange;
        if (pick.Pos.DistSqr(placed) >= range * range)
        {
            Tell(player, "too_far");
            return InteractionResult.Fail;
        }

        InteractionResult result = base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, false);
        if (result != InteractionResult.Success || level.IsClientSide)
            return result;
        if (level.GetBlockEntity(placed) is ITrackTargeting block)
            block.Target.Aim(pick);
        TrackPick.Clear(held);
        Tell(player, "success");
        if (Kind == EdgePointKind.Signal)
            TrainAdvancements.Signal.AwardTo(player);
        return result;
    }

    public override bool IsFoil(ItemInstance itemInstance)
    {
        return TrackPick.Read(itemInstance) != null || base.IsFoil(itemInstance);
    }

    internal void Select(Player player, ItemInstance held, TrackPick pick)
    {
        if (TargetAim.FindProblem(player.Level, pick, Kind) is { } problem)
        {
            Tell(player, problem);
            Play(player, SoundEvents.NoteBass, DenyVolume, 1.0f);
            return;
        }

        pick.Write(held);
        Tell(player, "set");
        Play(player, SoundEvents.UIButtonClick, 1.0f, 1.0f);
    }

    internal static void Clear(Player player, ItemInstance held)
    {
        TrackPick.Clear(held);
        Tell(player, "clear");
        Play(player, SoundEvents.UIButtonClick, 1.0f, ClearPitch);
    }

    private static void Tell(Player player, string message) => PlayerNotice.Tell(player, Messages + message);

    private static void Play(Player player, SoundEvent sound, float volume, float pitch)
    {
        player.Level.PlaySound(null, new BlockPos(player.X, player.Y, player.Z), sound, SoundSource.Blocks, volume,
            pitch, SoundRange);
    }
}
