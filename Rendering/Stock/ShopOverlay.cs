using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Packages.Orders;
using ArcCreate.Screens.Boards;
using ArcCreate.Screens.Stock;
using ArcCreate.Stock.Shops;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Stock;

internal static class ShopOverlay
{
    private const string Sheet = "widgets";
    private const int SlotStep = 21;
    private const int SlotSize = 22;
    private const int ItemInset = 3;
    private const int ArrowRoom = 30;
    private const int ArrowWidth = 20;
    private const int ArrowHeight = 15;
    private const int ArrowTop = 51;
    private const int ArrowU = 24;
    private const int BadArrowU = 52;
    private const int SlotV = 68;
    private const int ActiveSlotV = 46;
    private const int FrameU = 128;
    private const int FrameV = 98;
    private const int FrameWidth = 96;
    private const int FrameHeight = 46;
    private const int FrameRise = 19;
    private const int Lift = 34;
    private const int ListX = 20;
    private const int TextDrop = 5;
    private const int ItemSize = 16;
    private const int Shade = 0x55000000;
    private const int White = 0xEEEEEE;

    private static readonly ShopAim[] s_aims = { new(), new(), new(), new() };
    private static readonly List<CountedItem> s_costs = new();

    internal static void Register()
    {
        WorldRenderEvents.AfterEntities.Register(context =>
        {
            if (context.CameraEntity is LocalPlayer { UserIndex: >= 0 } player)
                s_aims[player.UserIndex].Look(player);
        });
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Chat, new Identifier(CreateMod.Id, "shop"), Draw);
        StockScreens.Listen(ShopPackets.Trades,
            (player, pos, buffer) => s_aims[player.UserIndex].Take(pos, buffer.ReadVarInt()));
    }

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        ShopAim aim = s_aims[context.PlayerId];
        if (player == null || !aim.IsSeen(player.Level) || player.IsSpectator())
            return;
        s_costs.Clear();
        IReadOnlyList<CountedItem> goods;
        if (aim.Shop is { } shop)
        {
            s_costs.Add(new CountedItem(shop.Price.Item, shop.Amount.Value));
            goods = shop.Order.Stacks;
        }
        else
        {
            s_costs.AddRange(aim.List.SumCosts(player.Level).ByCount);
            goods = aim.List.SumGoods(player.Level).ByCount;
        }

        DrawTrade(context, player, aim, goods);
    }

    private static void DrawTrade(HudDrawContext context, LocalPlayer player, ShopAim aim,
        IReadOnlyList<CountedItem> goods)
    {
        bool isShop = aim.Shop != null;
        bool isPriced = !isShop || !s_costs[0].Stack.IsEmpty();
        bool isLeft = !isShop || aim.Trades > aim.Bought;
        bool isBroken = !isPriced || isShop && aim.Trades == 0;
        int middle = context.ScaledWidth / 2;
        int width = SlotStep * (s_costs.Count + goods.Count) + ArrowRoom;
        int x = middle - width / 2;
        int y = context.StatusTop - Lift;
        context.Fill(x - 2, y + 1, x + width + 2, y + SlotSize - 1, Shade);
        GuiSheets.Draw(context.GetPainter(), Sheet, FrameU, FrameV, FrameWidth, FrameHeight, middle - FrameWidth / 2,
            y - FrameRise);
        if (aim.Bought > 0)
            DrawBought(context, aim.Bought, middle + ListX, y - FrameRise);
        foreach (CountedItem cost in s_costs)
        {
            DrawSlot(context, cost, x, y, isShop ? isPriced && isLeft :
                player.IsCreative() || CashRegister.CountCarried(player, cost) >= cost.Count);
            x += SlotStep;
        }

        x += (ArrowRoom - ArrowWidth) / 2;
        GuiSheets.Draw(context.GetPainter(), Sheet, isBroken ? BadArrowU : ArrowU, ArrowTop, ArrowWidth, ArrowHeight, x,
            y + (SlotSize - ArrowHeight) / 2);
        x += (ArrowRoom + ArrowWidth) / 2;
        foreach (CountedItem item in goods)
        {
            DrawSlot(context, item, x, y, isPriced && isLeft);
            x += SlotStep;
        }
    }

    private static void DrawBought(HudDrawContext context, int count, int x, int y)
    {
        context.DrawItem(new ItemInstance(CreateShops.ShoppingList), x, y);
        context.DrawTextWithShadow("x" + count.ToString(CultureInfo.InvariantCulture), x + ItemSize, y + TextDrop,
            White);
    }

    private static void DrawSlot(HudDrawContext context, CountedItem item, int x, int y, bool isActive)
    {
        GuiSheets.Draw(context.GetPainter(), Sheet, 0, isActive ? ActiveSlotV : SlotV, SlotSize, SlotSize, x, y);
        if (item.Stack.IsEmpty())
            return;
        context.DrawItem(item.Stack, x + ItemInset, y + ItemInset);
        if (item.Count > 1)
            CountText.Draw(context.GetPainter(), item.Count, x + SlotSize - 2, y + SlotSize - 2);
    }
}
