using Arc;
using ArcCreate.Equipment.Grips;
using ConsolesForever.Network.Packets.Serverbound;
using ConsolesForever.Server.Network;

namespace ArcCreate.Hooks;

[Mixin(typeof(ServerPlayerActionHandler))]
public static class GripActionHooks
{
    [ModifyConstant("HandlePlayerAction", 36.0)]
    public static double AllowMining(double limit, ServerGamePacketListenerImpl listener,
        ServerboundPlayerActionPacket packet) => ExtendoGripItem.Extend(limit, listener.Player);
}
