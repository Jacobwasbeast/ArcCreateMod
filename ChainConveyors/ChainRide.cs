using Arc.Api.Client.Networking;
using ConsolesForever.Blocks;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.ChainConveyors;

internal sealed class ChainRide
{
    private const string LetGoKey = "tooltip.arccreate.let_go";
    private const int CatchUpTicks = 20;
    private const int ReportInterval = 10;
    private const double HangingRoom = 0.5;
    private const double LongestArm = 3.0;
    private const double Keep = 0.75;
    private const double Pull = 0.25;

    private int _catchingUp;
    private int _untilReport;

    internal ChainTravel Travel { get; private set; }

    internal void Start(MultiplayerLocalPlayer player, ChainAim aim)
    {
        Travel = new ChainTravel(aim.Conveyor, aim.Link?.Offset, aim.Position);
        _catchingUp = CatchUpTicks;
        _untilReport = 0;
        player.DisplayClientMessage(LetGoKey, true);
        player.Minecraft.SoundEngine.PlayUI(SoundType.Chain.HitSound, 1.0f, 0.5f);
    }

    internal void Tick(MultiplayerLocalPlayer player, bool isHolding)
    {
        if (Travel == null)
            return;
        ChainConveyorBlockEntity conveyor = Travel.FindConveyor(player.Level);
        if (!isHolding || player.IsSneaking() || !player.IsAlive() || conveyor == null)
        {
            Stop(player);
            return;
        }

        Travel.Advance(conveyor, Travel.Link == null ? FindExit(player, conveyor) : null);
        conveyor = Travel.FindConveyor(player.Level);
        if (conveyor == null)
            return;
        if (_catchingUp > 0)
            _catchingUp--;
        Vec3 target = Travel.GetPoint(conveyor);
        double x = target.X - player.X;
        double y = target.Y - (player.Y + player.BbHeight + HangingRoom);
        double z = target.Z - player.Z;
        if (_catchingUp == 0 && (y < -1.0 || x * x + y * y + z * z > LongestArm * LongestArm))
        {
            Stop(player);
            return;
        }

        player.Xd = player.Xd * Keep + x * Pull;
        player.Yd = player.Yd * Keep + y * Pull;
        player.Zd = player.Zd * Keep + z * Pull;
        if (_untilReport-- > 0)
            return;
        _untilReport = ReportInterval - 1;
        Report(player, true);
    }

    private void Stop(MultiplayerLocalPlayer player)
    {
        Report(player, false);
        Travel = null;
        player.Minecraft.SoundEngine.PlayUI(SoundType.Chain.HitSound, 0.75f, 0.35f);
    }

    private void Report(MultiplayerLocalPlayer player, bool holds)
    {
        ClientPlayNetworking.Send(player.PacketListener, ChainPackets.Ride,
            ChainPackets.WriteRide(Travel.Conveyor, holds));
    }

    private static BlockPos? FindExit(MultiplayerLocalPlayer player, ChainConveyorBlockEntity conveyor)
    {
        Vec3 view = player.GetViewVector(1.0f);
        BlockPos? exit = null;
        double best = double.MinValue;
        foreach (ChainLink link in conveyor.Links)
        {
            BlockPos offset = link.Offset;
            double facing = (offset.X * view.X + offset.Y * view.Y + offset.Z * view.Z) / ChainLink.GetSpan(offset);
            if (facing < best)
                continue;
            best = facing;
            exit = offset;
        }

        return exit;
    }
}
