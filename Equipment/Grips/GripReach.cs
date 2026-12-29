using Arc.Api.Entity;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Util;
using ConsolesForever.Entities.Attributes;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server;
using ConsolesForever.Server.Players;

namespace ArcCreate.Equipment.Grips;

internal static class GripReach
{
    private const double Single = 3.0;
    private const double Double = 5.0;
    private const double SurvivalEntityGain = 1.0;
    private const double CreativeEntityLoss = 1.0;

    private static readonly ModifierId s_id = AttributeModifierIds.Get(new Identifier(CreateMod.Id, "extendo_grip"));

    internal static void Register() => ServerTickEvents.StartServerTick.Register(Tick);

    private static void Tick(MinecraftServer server)
    {
        foreach (ServerPlayer player in server.Players.Players)
        {
            double reach = Find(player);
            Extend(player, SharedMonsterAttributes.BlockReach, reach);
            if (reach != 0.0)
                reach += player.IsCreative() ? -CreativeEntityLoss : SurvivalEntityGain;
            Extend(player, SharedMonsterAttributes.EntityReach, reach);
        }
    }

    private static double Find(Player player)
    {
        bool isInMain = ExtendoGripItem.IsGrip(player.GetMainHandItem());
        bool isInOff = ExtendoGripItem.IsGrip(player.GetOffhandItem());
        if (isInMain && isInOff)
            return Double;
        return isInMain || isInOff ? Single : 0.0;
    }

    private static void Extend(Player player, Attribute attribute, double amount)
    {
        AttributeInstance reach = player.GetAttribute(attribute);
        AttributeModifier held = reach.GetModifier(s_id);
        if ((held?.Amount ?? 0.0) == amount)
            return;
        reach.RemoveModifier(s_id);
        if (amount != 0.0)
            reach.AddModifier(new AttributeModifier(s_id, amount, 0, false));
    }
}
