using Arc.Api.Client.Models;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Stock.Gauges;

internal static class GaugeParts
{
    private const string Folder = "block/factory_gauge/";
    private const string Still = "connections/";
    private const string Moving = "moving/";
    private const string Line = "line";
    private const string Arrow = "arrow";

    private static readonly SpinningPart s_panel = Load("panel");
    private static readonly SpinningPart s_litPanel = Load("panel_with_bulb");
    private static readonly SpinningPart s_restocker = Load("panel_restocker");
    private static readonly SpinningPart s_litRestocker = Load("panel_restocker_with_bulb");
    private static readonly SpinningPart[] s_lines = LoadSides(Still + Line);
    private static readonly SpinningPart[] s_arrows = LoadSides(Still + Arrow);
    private static readonly SpinningPart[] s_dots = LoadSides(Still + "dotted");
    private static readonly SpinningPart[] s_movingLines = LoadSides(Moving + Line);
    private static readonly SpinningPart[] s_movingArrows = LoadSides(Moving + Arrow);

    internal static SpinningPart Bulb { get; } = Load("bulb_light");
    internal static SpinningPart RedBulb { get; } = Load("bulb_red");

    internal static SpinningPart GetPanel(GaugePanel panel)
    {
        if (panel.Gauge.IsRestocker)
            return panel.IsActive ? s_litRestocker : s_restocker;
        return panel.IsActive ? s_litPanel : s_panel;
    }

    internal static SpinningPart GetWire(Direction side, bool isDotted, bool isArrow, bool isMoving)
    {
        SpinningPart[] parts = isDotted ? s_dots
            : isMoving ? isArrow ? s_movingArrows : s_movingLines
            : isArrow ? s_arrows : s_lines;
        return parts[side.Data2D];
    }

    internal static void Load(ModelLoadingContext context)
    {
        foreach (SpinningPart part in new[] { s_panel, s_litPanel, s_restocker, s_litRestocker, Bulb, RedBulb })
            part.Request(context);
        foreach (SpinningPart[] parts in new[] { s_lines, s_arrows, s_dots, s_movingLines, s_movingArrows })
            foreach (SpinningPart part in parts)
                part.Request(context);
    }

    private static SpinningPart Load(string name) => new(Folder + name, Direction.UP);

    private static SpinningPart[] LoadSides(string name)
    {
        var parts = new SpinningPart[4];
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            parts[side.Data2D] = Load(name + "_" + side.Name);
        return parts;
    }
}
