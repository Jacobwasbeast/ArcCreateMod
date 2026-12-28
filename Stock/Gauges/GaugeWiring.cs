using Arc.Api.Client.Networking;
using Arc.Api.Event.Player;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Screens;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Stock.Gauges;

internal sealed class GaugeWiring
{
    private const int Pads = 4;
    private const float Nudge = 1.0f / 32.0f;
    private const float SoundVolume = 0.5f;
    private const float SoundPitch = 0.5f;
    private const float SoundRange = 16.0f;

    private static readonly GaugeWiring[] s_all = MakeAll();

    private GaugePlace? _from;

    internal bool IsActive => _from != null;
    internal bool IsMoving { get; private set; }

    internal static GaugeWiring Of(int pad) => s_all[pad];

    internal static void Register() => UseBlockCallback.Event.Register(Use);

    internal void Start(GaugePlace from, bool isMoving, int pad)
    {
        _from = from;
        IsMoving = isMoving;
        PadMessages.Show(pad, GaugeRules.KeyPrefix + (isMoving ? "click_to_relocate" : "click_second_panel"));
    }

    internal GaugePanel Follow(Player player)
    {
        if (_from is not { } from)
            return null;
        var feet = new BlockPos(player.X, player.Y, player.Z);
        if (GaugeRules.IsWithin(from.Pos, feet, GaugeRules.LongestWire) &&
            GaugePanel.Find(player.Level, from) is { } panel)
            return panel;
        _from = null;
        return null;
    }

    internal GaugePlace? FindTarget(Player player, GaugePanel panel)
    {
        return IsMoving && Minecraft.GetInstance().HitResult is { Type: HitResultType.Block } hit
            ? FindSpot(player.Level, panel, hit)
            : null;
    }

    private static GaugeWiring[] MakeAll()
    {
        var all = new GaugeWiring[Pads];
        for (int i = 0; i < all.Length; i++)
            all[i] = new GaugeWiring();
        return all;
    }

    private static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        if (player is not MultiplayerLocalPlayer { UserIndex: >= 0 } local || !Of(local.UserIndex).IsActive)
            return InteractionResult.Pass;
        if (hand == InteractionHand.MainHand)
            Of(local.UserIndex).Click(local, hit);
        return InteractionResult.Fail;
    }

    private static GaugePlace? FindSpot(Level level, GaugePanel panel, HitResult hit)
    {
        double x = hit.Location.X + hit.Direction.StepX * Nudge;
        double y = hit.Location.Y + hit.Direction.StepY * Nudge;
        double z = hit.Location.Z + hit.Direction.StepZ * Nudge;
        var pos = new BlockPos(x, y, z);
        BlockState state = level.GetBlockState(panel.Gauge.Pos);
        BlockState existing = level.GetBlockState(pos);
        var place = new GaugePlace(pos,
            GaugeSlots.FindNearest(GaugeFrame.Of(state), (float)(x - pos.X), (float)(y - pos.Y), (float)(z - pos.Z)));
        return (existing == state || existing.GetMaterial() == Material.Air) && GaugeRules.CanMove(panel, pos) &&
               GaugeRules.IsInReach(panel, pos) && GaugePanel.Find(level, place) == null
            ? place
            : null;
    }

    private void Click(MultiplayerLocalPlayer player, HitResult hit)
    {
        GaugePanel panel = Follow(player);
        _from = null;
        if (panel == null)
            return;
        if (IsMoving)
            Move(player, panel, hit);
        else if (GaugeLinks.Find(player.Level, hit.AsBlockPos) != null)
            Connect(player, panel, hit.AsBlockPos);
        else if (player.Level.GetBlockEntity(hit.AsBlockPos) is FactoryGaugeBlockEntity gauge)
            Connect(player, panel, gauge.GetPanel(gauge.FindSlot((float)(hit.Location.X - gauge.Pos.X),
                (float)(hit.Location.Y - gauge.Pos.Y), (float)(hit.Location.Z - gauge.Pos.Z))));
        else
            Tell(player, "connection_aborted");
    }

    private static void Move(MultiplayerLocalPlayer player, GaugePanel panel, HitResult hit)
    {
        if (!player.IsSneaking() && FindSpot(player.Level, panel, hit) is { } place)
            Send(player, GaugePackets.WriteWire(panel.Place, place, true));
        else
            Tell(player, "relocation_aborted");
    }

    private static void Connect(MultiplayerLocalPlayer player, GaugePanel panel, GaugePanel source)
    {
        if (source == null || source == panel)
        {
            Tell(player, "connection_aborted");
            return;
        }

        if (GaugeRules.FindProblem(panel, source) is { } problem)
        {
            Refuse(player, problem);
            return;
        }

        Send(player, GaugePackets.WriteWire(panel.Place, source.Place, false));
        Tell(player, "panels_connected", source.Item.GetHoverName(), panel.Item.GetHoverName());
        Play(player, SoundEvents.NoteChime);
    }

    private static void Connect(MultiplayerLocalPlayer player, GaugePanel panel, BlockPos link)
    {
        if (GaugeRules.FindLinkProblem(panel, link) is { } problem)
        {
            Refuse(player, problem);
            return;
        }

        Send(player, GaugePackets.WriteWire(panel.Place, GaugeRules.FindNearestCorner(panel, link), false));
        Tell(player, "link_connected",
            L10N.GetString(player.Level.GetBlockState(link).GetBlock().GetDescriptionId(-1)));
        Play(player, SoundEvents.NoteChime);
    }

    private static void Refuse(MultiplayerLocalPlayer player, string problem)
    {
        PadMessages.Show(player.UserIndex, problem);
        Play(player, SoundEvents.NoteBass);
    }

    private static void Tell(MultiplayerLocalPlayer player, string key, params string[] values)
    {
        PadMessages.Show(player.UserIndex, GaugeRules.KeyPrefix + key, values);
    }

    private static void Play(MultiplayerLocalPlayer player, SoundEvent sound)
    {
        player.Level.PlayLocalSound(player.X, player.Y, player.Z, sound, SoundSource.Blocks, SoundVolume, SoundPitch,
            false, SoundRange);
    }

    private static void Send(MultiplayerLocalPlayer player, (Identifier Channel, PacketByteBuf Buffer) packet)
    {
        player.PacketListener.Send(ClientPlayNetworking.CreateC2SPacket(packet.Channel, packet.Buffer));
    }
}
