using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Settings;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.ChainConveyors;

internal static class ChainPackets
{
    private const int Leeway = 16;
    private const float SoundRange = 16.0f;

    internal static Identifier Link { get; } = new(CreateMod.Id, "chain_link");
    internal static Identifier Ride { get; } = new(CreateMod.Id, "chain_ride");
    internal static Identifier Break { get; } = new(CreateMod.Id, "chain_break");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Link, (server, player, handler, buffer, sender) =>
            Change(player, buffer.ReadBlockPos(), buffer.ReadBlockPos(), buffer.ReadBoolean()));
        ServerPlayNetworking.RegisterGlobalReceiver(Ride, (server, player, handler, buffer, sender) =>
        {
            BlockPos pos = buffer.ReadBlockPos();
            bool holds = buffer.ReadBoolean();
            if (FindNear(player, pos, 2 * ChainRules.LongestLink) != null)
                ChainRiders.Hold(player, holds);
        });
    }

    internal static PacketByteBuf WriteLink(BlockPos first, BlockPos second, bool connect)
    {
        return PacketByteBufs.Create().WriteBlockPos(first).WriteBlockPos(second).WriteBoolean(connect);
    }

    internal static PacketByteBuf WriteRide(BlockPos pos, bool holds)
    {
        return PacketByteBufs.Create().WriteBlockPos(pos).WriteBoolean(holds);
    }

    internal static void SendBreak(Level level, BlockPos conveyor, ChainLink link)
    {
        foreach (ServerPlayer player in PlayerLookup.Tracking((ServerLevel)level, conveyor))
            ServerPlayNetworking.Send(player, Break,
                PacketByteBufs.Create().WriteBlockPos(conveyor).WriteBlockPos(link.Offset));
    }

    private static void Change(ServerPlayer player, BlockPos first, BlockPos second, bool connect)
    {
        if (!SettingRights.MayChange(player) ||
            FindNear(player, first, ChainRules.LongestLink + Leeway) is not { } conveyor)
            return;
        BlockPos offset = second - first;
        if (connect)
        {
            if (ChainRules.FindProblem(player.Level, player, first, second) != null)
                return;
            ChainSupply.Take(player, ChainLink.GetCost(offset));
            conveyor.LinkTo((ChainConveyorBlockEntity)player.Level.GetBlockEntity(second));
        }
        else if (conveyor.IsLinkedTo(offset))
        {
            ChainSupply.Return(player, ChainLink.GetCost(offset));
            conveyor.Unlink(offset);
            player.Level.PlaySound(null, new BlockPos(player), SoundType.Chain.BreakSound, SoundSource.Blocks, 1.0f,
                1.0f, SoundRange);
        }
    }

    private static ChainConveyorBlockEntity FindNear(ServerPlayer player, BlockPos pos, double reach)
    {
        return pos.DistSqr(player.X, player.Y, player.Z) <= reach * reach && player.Level.HasChunkAt(pos)
            ? player.Level.GetBlockEntity(pos) as ChainConveyorBlockEntity
            : null;
    }
}
