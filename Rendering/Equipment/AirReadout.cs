using System;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Backtanks;
using ArcCreate.Equipment.Diving;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal static class AirReadout
{
    private const int Left = 181;
    private const int Lift = 31;
    private const int NetheriteDrop = 9;
    private const int TextLeft = 16;
    private const int TextTop = 5;
    private const int SecondsPerMinute = 60;
    private const int LowSeconds = 60;
    private const float LeastRed = 0.25f;
    private const int White = 0xFFFFFF;
    private const int Red = 0xFF0000;
    private const int ByteMask = 0xFF;
    private const int OpacityShift = 24;

    internal static void Register()
    {
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Air, new Identifier(CreateMod.Id, "remaining_air"), Draw);
    }

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        if (player == null || player.IsCreative() || player.IsSpectator())
            return;
        ItemInstance tank = DivingSuit.FindSupply(player);
        if (tank.IsEmpty())
            return;
        int air = AirTank.GetAir(tank);
        int seconds = Math.Max(0, air - 1);
        int x = context.HotbarLeft + Left;
        int y = context.HotbarTop - Lift + (tank.GetItem().IsFireResistant ? NetheriteDrop : 0);
        context.DrawItem(tank, x, y);
        string minutes = (seconds / SecondsPerMinute).ToString();
        string rest = (seconds % SecondsPerMinute).ToString();
        context.DrawTextWithShadow(minutes + (rest.Length < 2 ? ":0" : ":") + rest, x + TextLeft, y + TextTop,
            GetColour(air) | (int)(context.Opacity * ByteMask) << OpacityShift);
    }

    private static int GetColour(int air)
    {
        if (air >= LowSeconds || air % 2 != 0)
            return White;
        float calm = Math.Max(air / (float)LowSeconds, LeastRed);
        int faded = (int)(ByteMask * calm);
        return Red | faded << 8 | faded;
    }
}
