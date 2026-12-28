using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcCreate.Contraptions.Interactions;

internal static class InteractionPackets
{
    private const double Reach = 10.0;

    internal static Identifier Use { get; } = new(CreateMod.Id, "contraption_use");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Use, (server, player, handler, buf, sender) =>
            Receive(player, buf.ReadVarInt(), buf.ReadBlockPos(),
                buf.ReadBoolean() ? InteractionHand.OffHand : InteractionHand.MainHand));
    }

    internal static PacketByteBuf Write(ContraptionEntity entity, BlockPos local, InteractionHand hand)
    {
        return PacketByteBufs.Create().WriteVarInt(entity.Id).WriteBlockPos(local)
            .WriteBoolean(hand == InteractionHand.OffHand);
    }

    private static void Receive(ServerPlayer player, int id, BlockPos local, InteractionHand hand)
    {
        if (player.IsSpectator() || !player.IsAlive() ||
            player.Level.GetEntity(id) is not ContraptionEntity { Contraption: not null, Removed: false } entity ||
            !entity.Contraption.Blocks.TryGetValue(local, out MovedBlock block) ||
            entity.FindInteraction(block, player) is not { } interaction ||
            PlayerPermissions.IsAllowedToUse(player, block.State.GetBlock()) == 0)
            return;
        Vector3d centre = entity.ToWorld(Vector3d.CentreOf(local), 1.0f);
        if (player.DistanceToSqr(centre.X, centre.Y, centre.Z) > Reach * Reach)
            return;
        player.ResetLastActionTime();
        if (interaction.Use(entity, block, player, hand))
            player.Swing(hand);
    }
}
