using Arc;
using ArcCreate.Equipment.Grips;
using ConsolesForever.Server.Network;

namespace ArcCreate.Hooks;

[Mixin(typeof(ServerGamePacketListenerImpl))]
public static class GripPacketHooks
{
    [ModifyConstant("HandleUseItemOn", 64.0)]
    [ModifyConstant("HandleInteract", 36.0)]
    public static double AllowReach(double limit, ServerGamePacketListenerImpl self)
    {
        return ExtendoGripItem.Extend(limit, self.Player);
    }
}
