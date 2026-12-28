using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Settings;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Sequencing;

internal static class SequenceChannel
{
    internal static Identifier Id { get; } = new(CreateMod.Id, "sequence");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Id, (server, player, handler, buffer, sender) =>
            Change(player, buffer.ReadBlockPos(), Sequence.Read(buffer)));
    }

    internal static PacketByteBuf Write(BlockPos pos, Sequence sequence)
    {
        return sequence.Write(PacketByteBufs.Create().WriteBlockPos(pos));
    }

    private static void Change(Player player, BlockPos pos, Sequence sequence)
    {
        if (sequence != null && SettingRights.MayChange(player, pos) &&
            player.Level.GetBlockEntity(pos) is SequencedGearshiftBlockEntity entity)
            entity.Configure(sequence);
    }
}
