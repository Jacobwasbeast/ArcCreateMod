using Arc.Api.Event.Player;
using ArcCreate.Burners;
using ArcCreate.Decoration.Seats;
using ArcCreate.Notices;
using ArcCreate.Packages;
using ArcCreate.Stock.Networks;
using ArcCreate.Stock.Shops;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Stock.Tickers;

internal static class StockKeepers
{
    private const string LockedKey = "create.stock_keeper.locked";

    internal static void Register()
    {
        UseEntityCallback.Event.Register((player, level, hand, entity, hit) =>
        {
            if (level.IsClientSide || player.IsSpectator() || FindTicker(entity) is not { } pos)
                return InteractionResult.Pass;
            Serve(player, level, pos);
            return InteractionResult.Success;
        });
    }

    internal static bool IsPresent(Level level, BlockPos ticker)
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            BlockPos beside = ticker.Relative(side);
            if (level.GetBlockEntity(beside) is BurnerBlockEntity || SeatBlock.FindSitting(level, beside) != null ||
                SeatBlock.FindSitting(level, beside.Below()) != null)
                return true;
        }

        return false;
    }

    internal static BlockPos? FindTicker(Entity keeper)
    {
        if (keeper is not LivingEntity || keeper is PackageEntity || keeper.GetVehicle() is not SeatEntity)
            return null;
        BlockPos pos = keeper.GetCommandSenderBlockPosition();
        BlockPos? found = null;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            for (int rise = 0; rise <= 1; rise++)
            {
                BlockPos at = pos.Relative(side).Above(rise);
                if (keeper.Level.GetBlockState(at).GetBlock() is not TickerBlock)
                    continue;
                if (found != null)
                    return null;
                found = at;
            }
        }

        return found;
    }

    internal static BlockPos? FindTicker(Level level, BlockPos burner)
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            if (level.GetBlockState(burner.Relative(side)).GetBlock() is TickerBlock)
                return burner.Relative(side);
        return null;
    }

    internal static void Serve(Player player, Level level, BlockPos pos)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not TickerBlockEntity ticker)
            return;
        if (player.GetMainHandItem().GetItem() is ShoppingListItem)
            CashRegister.CheckOut(player, ticker);
        else if (StockNetworks.MayUse(ticker.Network, player))
            TickerPackets.OpenRequest(player, ticker);
        else
            PlayerNotice.Tell(player, LockedKey);
    }
}
