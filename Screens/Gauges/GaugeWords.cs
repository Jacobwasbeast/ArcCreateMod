using System;
using System.Globalization;
using ArcCreate.Packages.Orders;
using ArcCreate.Screens.Boards;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;
using static ArcCreate.Screens.Gauges.GaugeCells;

namespace ArcCreate.Screens.Gauges;

internal sealed class GaugeWords
{
    private const string OldPrefix = "create.gui.factory_panel.";
    private const string KeyPrefix = "arccreate.gauge.";
    private const string Shortest = "30s";

    private readonly GaugePanel _panel;
    private readonly GaugeDraft _draft;

    internal GaugeWords(GaugePanel panel, GaugeDraft draft)
    {
        _panel = panel;
        _draft = draft;
    }

    internal static string Print(int number) => number.ToString(CultureInfo.InvariantCulture);

    internal static string DescribeExpiry(int expiry)
    {
        return expiry == GaugeSettings.Never
            ? L10N.GetString(KeyPrefix + "never")
            : Fill(KeyPrefix + "expire", expiry == 0 ? Shortest : Print(expiry) + "m");
    }

    internal string DescribeStock()
    {
        if (_panel.Stock.IsWaiting)
            return L10N.GetString("create.factory_panel.some_links_unloaded");
        if (_panel.IsPaused)
            return L10N.GetString("create.factory_panel.redstone_paused");
        return _panel.Stock.Stored >= CountedItem.Endless
            ? L10N.GetString("arccreate.stock.endless")
            : Fill("arccreate.stock.in_stock", Print(_panel.Stock.Stored));
    }

    internal string Describe(BoardCell cell)
    {
        switch (cell.Kind)
        {
            case InputCell when _draft.IsCrafting:
                return L10N.GetString(KeyPrefix + "crafting");
            case InputCell when cell.Index < _panel.Inputs.Count:
                GaugeWire input = _panel.Inputs[cell.Index];
                return Fill(KeyPrefix + "per_request", Count(_draft.GetItem(input), _draft.GetAmount(input)));
            case InputCell:
                return L10N.GetString(KeyPrefix + "no_inputs");
            case OutputCell when _panel.Gauge.IsRestocker:
                return Fill(OldPrefix + "sending_item", _panel.Item.GetHoverName()) + " " +
                       L10N.GetString(OldPrefix + "sending_item_tip");
            case OutputCell:
                return Fill(KeyPrefix + "output", Count(_panel.Item, _draft.Settings.Output));
            case AddButton:
                return L10N.GetString(OldPrefix + "connect_input");
            case MoveButton:
                return L10N.GetString(OldPrefix + "relocate");
            case CraftButton:
                return L10N.GetString(KeyPrefix + "crafting");
            case TargetSlider when _draft.Settings.Target == 0:
                return L10N.GetString(OldPrefix + "no_target_amount_set");
            case TargetSlider:
                return L10N.GetString("create.factory_panel.target_amount");
            case UnitButton:
                return L10N.GetString(KeyPrefix + "units");
            case AddressField when string.IsNullOrWhiteSpace(_draft.Settings.Address):
                return L10N.GetString(OldPrefix + "address_missing");
            case AddressField:
                return L10N.GetString(KeyPrefix + "address");
            case SavedButton:
                return L10N.GetString("arccreate.address.saved");
            case PromiseCell when _panel.Stock.Promised > 0:
                return Fill(KeyPrefix + "promised", Count(_panel.Item, _panel.Stock.Promised));
            case PromiseCell:
                return L10N.GetString(OldPrefix + "no_open_promises");
            case LinkCell:
                return L10N.GetString(KeyPrefix + "links");
            case ExpirySlider:
                return L10N.GetString(OldPrefix + "promise_prevents_oversending");
            case ResetButton:
                return L10N.GetString(OldPrefix + "reset");
            default:
                return "";
        }
    }

    private static string Count(ItemInstance item, int count) => item.GetHoverName() + " x" + Print(count);

    private static string Fill(string key, string value)
    {
        return L10N.GetString(key).Replace("%1$s", value, StringComparison.Ordinal);
    }
}
