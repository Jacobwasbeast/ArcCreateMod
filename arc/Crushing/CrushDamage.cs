using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Network.Packets.Clientbound;

namespace ArcCreate.Crushing;

internal sealed class CrushDamage : DamageSource
{
    private CrushDamage() : base(ChatPacketMessage.DeathGeneric)
    {
        ScalesDifficulty = true;
    }

    internal static CrushDamage Instance { get; } = new();

    public override ClientboundChatPacket GetDeathMessagePacket(LivingEntity entity)
    {
        return new ClientboundChatPacket(entity.GetNetworkName() + " was processed by Crushing Wheels",
            ChatPacketMessage.Text, -1);
    }

    public override DamageSource Copy() => this;
}
