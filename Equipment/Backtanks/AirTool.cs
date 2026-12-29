using System;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Equipment.Backtanks;

public abstract class AirTool : Item
{
    internal static Func<Player> FindViewer { get; set; }

    internal abstract int UsesPerTank { get; }

    public override bool IsBarVisible(ItemInstance item) => !FindTank().IsEmpty() || base.IsBarVisible(item);

    public override int GetBarWidth(ItemInstance item)
    {
        ItemInstance tank = FindTank();
        return tank.IsEmpty() ? base.GetBarWidth(item) : tank.GetItem().GetBarWidth(tank);
    }

    public override int GetBarColour(ItemInstance item)
    {
        ItemInstance tank = FindTank();
        return tank.IsEmpty() ? base.GetBarColour(item) : tank.GetItem().GetBarColour(tank);
    }

    private static ItemInstance FindTank()
    {
        return FindViewer?.Invoke() is { } viewer ? AirTank.FindWorn(viewer) : ItemInstance.Empty;
    }
}
