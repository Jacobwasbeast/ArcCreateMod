using System;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcCreate.Screens;
using ArcCreate.Settings.Server;
using ArcCreate.Wrenches;
using ConsolesForever.Client;
using ConsolesForever.Client.Network;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Logistics.Ejectors;

internal sealed class EjectorAim
{
    private const string Prefix = "create.weighted_ejector.";
    private const double Reach = 5.0;
    private const int NoSlot = -1;
    private const int FittingColor = 0x9EDE73;
    private const int FailingColor = 0xFF7171;
    private const int ColorBits = 8;
    private const float ColorMask = 255.0f;
    private const int RedShift = 2 * ColorBits;
    private const double TicksPerDot = 3.0;

    private static readonly EjectorAim[] s_all = { new(), new(), new(), new() };

    private Level _level;
    private int _slot = NoSlot;
    private BlockPos? _shown;
    private LaunchArc _arc;
    private int _ticks;

    internal BlockPos? Target { get; private set; }
    internal BlockPos? Start { get; private set; }
    internal bool Fits { get; private set; }
    internal int Color => Fits ? FittingColor : FailingColor;

    internal static EjectorAim Of(int pad) => s_all[pad];

    internal static void Register()
    {
        EjectorInput.TargetChosen = Select;
        ClientPlayNetworking.RegisterGlobalReceiver(EjectorPackets.Request,
            (client, handler, buffer, sender) => Answer(client, handler, buffer.ReadBlockPos(), sender));
    }

    internal static void Tick(Minecraft game)
    {
        if (game.AppPaused)
            return;
        foreach (LocalPlayer player in game.LocalPlayers)
            if (player is { Level: not null, UserIndex: >= 0 })
                s_all[player.UserIndex].Tick(player);
    }

    internal static InteractionResult Deselect(Player player, Level level, InteractionHand hand, BlockPos pos,
        Direction direction)
    {
        if (player is not LocalPlayer local || !player.IsSneaking() || !EjectorItem.IsHeldBy(player) ||
            !s_all[local.UserIndex].Target.Equals(pos))
            return InteractionResult.Pass;
        s_all[local.UserIndex].Target = null;
        return InteractionResult.Fail;
    }

    private static void Select(Player player, BlockPos pos)
    {
        if (player is LocalPlayer { UserIndex: >= 0 } local)
            Of(local.UserIndex).Select(local, pos);
    }

    private void Select(LocalPlayer player, BlockPos pos)
    {
        Follow(player);
        Target = pos;
        PadMessages.Show(player.UserIndex, Prefix + "target_set");
    }

    private static void Answer(Minecraft client, ClientPacketListener handler, BlockPos ejector, IPacketSender sender)
    {
        for (int pad = 0; pad < s_all.Length; pad++)
            if (client.LocalPlayers[pad]?.PacketListener == handler)
                s_all[pad].Answer(ejector, pad, sender);
    }

    private static Direction FindFacing(BlockPos from, BlockPos target)
    {
        int x = target.X - from.X;
        int z = target.Z - from.Z;
        int farthest = KineticSettings.FarthestLaunch.Value;
        if (x != 0 == (z != 0) || Math.Abs(x) > farthest || Math.Abs(z) > farthest)
            return null;
        if (x == 0)
            return z < 0 ? Direction.North : Direction.South;
        return x < 0 ? Direction.West : Direction.East;
    }

    private void Answer(BlockPos ejector, int pad, IPacketSender sender)
    {
        if (Target is not { } target)
        {
            PadMessages.Show(pad, Prefix + "no_target");
            return;
        }

        Target = null;
        if (FindFacing(ejector, target) is not { } facing)
        {
            PadMessages.Show(pad, Prefix + "target_not_valid");
            return;
        }

        PadMessages.Show(pad, Prefix + "targeting", target.X.ToString(), target.Y.ToString(), target.Z.ToString());
        int distance = Math.Abs(target.X - ejector.X) + Math.Abs(target.Z - ejector.Z);
        sender.SendPacket(EjectorPackets.Target,
            EjectorPackets.WriteTarget(ejector, distance, target.Y - ejector.Y, facing));
    }

    private void Tick(LocalPlayer player)
    {
        _ticks++;
        Start = null;
        bool holdsEjector = Follow(player);
        if (!holdsEjector && player.GetMainHandItem().GetItem() is not WrenchItem)
        {
            Target = null;
            return;
        }

        HitResult hit = player.Pick(Reach, 1.0f);
        if (hit is not { Type: HitResultType.Block })
        {
            if (!holdsEjector)
                Target = null;
            return;
        }

        BlockPos pos = hit.AsBlockPos;
        if (!holdsEjector)
            Target = (player.Level.GetBlockEntity(pos) as EjectorBlockEntity)?.Target;
        if (Target is { } target)
            ShowArc(player.Level, holdsEjector ? pos.Relative(hit.Direction) : pos, target);
    }

    private bool Follow(LocalPlayer player)
    {
        bool holds = EjectorItem.IsHeldBy(player);
        int slot = holds ? player.Inventory.Selected : NoSlot;
        if (slot != _slot || _level != player.Level)
            Target = null;
        _slot = slot;
        _level = player.Level;
        return holds;
    }

    private void ShowArc(Level level, BlockPos aimed, BlockPos target)
    {
        int x = target.X - aimed.X;
        int z = target.Z - aimed.Z;
        bool isAcross = Math.Abs(x) >= Math.Abs(z);
        var start = new BlockPos(isAcross ? aimed.X : target.X, aimed.Y, isAcross ? target.Z : aimed.Z);
        if (FindFacing(start, target) is not { } facing)
            return;
        Start = start;
        Fits = start.Equals(aimed);
        int distance = isAcross ? Math.Abs(x) : Math.Abs(z);
        if (_arc == null || !start.Equals(_shown) || _arc.Distance != distance || _arc.Rise != target.Y - start.Y)
            _arc = new LaunchArc(distance, target.Y - start.Y);
        _shown = start;
        double whole = _arc.Ticks + TicksPerDot;
        int dots = (int)whole / (int)TicksPerDot + 1;
        double spacing = whole / dots;
        for (int i = 0; i < dots; i++)
        {
            double time = _ticks / TicksPerDot % spacing + i * spacing;
            (double dotX, double dotY, double dotZ) = _arc.GetPoint(time, facing);
            level.AddParticle(ParticleType.ParticleRedDust, start.X + dotX, start.Y + dotY, start.Z + dotZ,
                (Color >> RedShift) / ColorMask, (Color >> ColorBits & (int)ColorMask) / ColorMask,
                (Color & (int)ColorMask) / ColorMask, Array.Empty<int>());
        }
    }
}
