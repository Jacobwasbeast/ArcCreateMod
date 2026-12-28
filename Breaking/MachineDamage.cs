using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Network.Packets.Clientbound;

namespace ArcCreate.Breaking;

internal sealed class MachineDamage : DamageSource
{
    private readonly string _death;

    private MachineDamage(string death) : base(ChatPacketMessage.DeathGeneric)
    {
        _death = death;
        ScalesDifficulty = true;
    }

    internal static MachineDamage CrushingWheels { get; } = new(" was processed by Crushing Wheels");
    internal static MachineDamage Drill { get; } = new(" was impaled by a Mechanical Drill");
    internal static MachineDamage Roller { get; } = new(" was flattened by a Mechanical Roller");
    internal static MachineDamage Saw { get; } = new(" got cut in half by a Mechanical Saw");

    internal static MachineDamage Train(string name) => new(" was run over by " + name);

    public override ClientboundChatPacket GetDeathMessagePacket(LivingEntity entity)
    {
        return new ClientboundChatPacket(entity.GetNetworkName() + _death, ChatPacketMessage.Text, -1);
    }

    public override DamageSource Copy() => this;
}
