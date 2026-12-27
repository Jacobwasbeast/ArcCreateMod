using System.Collections.Generic;
using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building.Glass;

namespace ArcCreate.Decoration.Glass;

internal static class CreateGlass
{
    internal static FramedGlassBlock Framed { get; private set; }
    internal static FramedGlassBlock HorizontalFramed { get; private set; }
    internal static FramedGlassBlock VerticalFramed { get; private set; }
    internal static WindowPaneBlock FramedPane { get; private set; }
    internal static WindowPaneBlock HorizontalFramedPane { get; private set; }
    internal static WindowPaneBlock VerticalFramedPane { get; private set; }
    internal static List<WindowSet> Windows { get; } = new();
    internal static WindowSet OrnateIron { get; private set; }
    internal static WindowSet IndustrialIron { get; private set; }
    internal static WindowSet WeatheredIron { get; private set; }

    internal static void Register()
    {
        ArcBlockSettings glass = MakeSettings(Blocks.Glass, MaterialColor.None);
        BuildingBlocks.Add("tiled_glass", new GlassBlock(Material.Glass, false), glass);
        Framed = BuildingBlocks.Add("framed_glass", new FramedGlassBlock(), glass);
        HorizontalFramed = BuildingBlocks.Add("horizontal_framed_glass", new FramedGlassBlock(), glass);
        VerticalFramed = BuildingBlocks.Add("vertical_framed_glass", new FramedGlassBlock(), glass);
        AddPane("tiled_glass", false, MaterialColor.None);
        FramedPane = AddPane("framed_glass", false, MaterialColor.None);
        HorizontalFramedPane = AddPane("horizontal_framed_glass", false, MaterialColor.None);
        VerticalFramedPane = AddPane("vertical_framed_glass", false, MaterialColor.None);
        AddWooden("oak", Blocks.OakPlanks, false);
        AddWooden("spruce", Blocks.SprucePlanks, false);
        AddWooden("birch", Blocks.BirchPlanks, true);
        AddWooden("jungle", Blocks.JunglePlanks, false);
        AddWooden("acacia", Blocks.AcaciaPlanks, false);
        AddWooden("dark_oak", Blocks.DarkOakPlanks, false);
        AddWooden("crimson", Blocks.CrimsonPlanks, false);
        AddWooden("warped", Blocks.WarpedPlanks, false);
        OrnateIron = new WindowSet("ornate_iron_window", MaterialColor.TerracottaSilver, false);
        IndustrialIron = new WindowSet("industrial_iron_window", MaterialColor.ColorGrey, false);
        WeatheredIron = new WindowSet("weathered_iron_window", MaterialColor.TerracottaSilver, true);
    }

    internal static WindowPaneBlock AddPane(string glass, bool isTinted, MaterialColor color)
    {
        return BuildingBlocks.Add(glass + "_pane", new WindowPaneBlock(isTinted),
            MakeSettings(Blocks.GlassPane, color));
    }

    internal static ArcBlockSettings MakeSettings(Block like, MaterialColor color)
    {
        return ArcBlockSettings.CopyOf(like).MaterialColor(color).NonOpaque();
    }

    private static void AddWooden(string wood, Block planks, bool isTinted)
    {
        Windows.Add(new WindowSet(wood + "_window", planks.MaterialColor, isTinted));
    }
}
