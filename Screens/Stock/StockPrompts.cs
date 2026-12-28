using Arc.Api.Client.Hints;
using ArcCreate.Burners;
using ArcCreate.Decoration.Cloths;
using ArcCreate.Logistics.Filters;
using ArcCreate.Stock.Links;
using ArcCreate.Stock.Networks;
using ArcCreate.Stock.Requesters;
using ArcCreate.Stock.Shops;
using ArcCreate.Stock.Tickers;
using ArcCreate.Wrenches;
using ConsolesForever.Client;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Stock;

internal static class StockPrompts
{
    private const string OrderPrompt = "tooltip.arccreate.stock_order";
    private const string PayPrompt = "tooltip.arccreate.shop_pay";
    private const string PricePrompt = "tooltip.arccreate.shop_price";
    private const string TunePrompt = "tooltip.arccreate.stock_tune";

    internal static void Register() => ButtonPromptCallback.Event.Register(Show);

    private static void Show(ButtonPrompts prompts)
    {
        if (prompts.GetTargetEntity() is { } entity)
        {
            if (StockKeepers.FindTicker(entity) != null)
                prompts.SetUse(FindKeeperPrompt(prompts));
            return;
        }

        if (prompts.GetTargetBlock() is not { } state || prompts.GetPlayer().IsSneaking() ||
            prompts.GetHeldItem().GetItem() is WrenchItem)
            return;
        Level level = prompts.GetPlayer().Level;
        BlockPos pos = Minecraft.GetInstance().HitResult.AsBlockPos;
        if (prompts.GetHeldItem().GetItem() is LinkedItem)
        {
            if (level.GetBlockEntity(pos) is StockNodeBlockEntity)
                prompts.SetUse(TunePrompt);
        }
        else if (BlockFilters.FindOpened(prompts.GetPlayer(), level, InteractionHand.MainHand,
                     Minecraft.GetInstance().HitResult) is TableClothBlockEntity)
        {
            prompts.SetUse(PricePrompt);
        }
        else if (state.GetBlock() is TickerBlock or RequesterBlock)
        {
            prompts.SetUse(StringId.TooltipsOpen);
        }
        else if (state.GetBlock() is BurnerBlock && StockKeepers.FindTicker(level, pos) != null)
        {
            prompts.SetUse(FindKeeperPrompt(prompts));
        }
    }

    private static string FindKeeperPrompt(ButtonPrompts prompts)
    {
        return prompts.GetHeldItem().GetItem() is ShoppingListItem ? PayPrompt : OrderPrompt;
    }
}
