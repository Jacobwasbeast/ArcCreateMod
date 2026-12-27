using System;
using System.Collections.Generic;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.ChainConveyors;
using ArcCreate.Logistics;
using ArcCreate.Trains.Placement;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Hud;

internal static class PlacementCosts
{
    private const int LargestStack = 64;

    private static readonly List<(ItemInstance Stack, bool IsMet)> s_costs = new();

    internal static void Register()
    {
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Hotbar, new Identifier(CreateMod.Id, "placement_costs"), Draw);
    }

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        if (Minecraft.GetInstance().LocalPlayers[context.PlayerId] is not MultiplayerLocalPlayer player ||
            player.IsSpectator() || player.Abilities.Instabuild)
            return;
        s_costs.Clear();
        if (TrackPreview.Of(player).Plan is { HasCost: true } plan)
        {
            Add(player, new ItemInstance(CreateTracks.TrackItem), plan.Tracks);
            Add(player, player.GetOffhandItem(), plan.Pavement);
        }
        else if (ChainHands.Of(player).Selection is { Cost: > 0 and var chains })
        {
            Add(player, new ItemInstance(ChainSupply.Chain), chains);
        }

        if (s_costs.Count == 0)
            return;
        var row = new IngredientRow(context, IngredientRow.Pitch * s_costs.Count);
        foreach ((ItemInstance stack, bool isMet) in s_costs)
            if (isMet)
                row.AddHeld(stack);
            else
                row.AddMissing(stack, stack.GetCount());
    }

    private static void Add(MultiplayerLocalPlayer player, ItemInstance kind, int count)
    {
        bool isMet = PlayerSupply.Has(player, kind.GetItem(), count);
        for (; count > 0; count -= LargestStack)
        {
            ItemInstance stack = kind.Copy();
            stack.SetCount(Math.Min(count, LargestStack));
            s_costs.Add((stack, isMet));
        }
    }
}
