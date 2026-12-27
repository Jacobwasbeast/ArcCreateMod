using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ConsolesForever.Blocks;

namespace ArcCreate.Decoration.Copycats;

internal static class CreateCopycats
{
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    internal static CopycatBaseBlock Base { get; private set; }
    internal static CopycatBarsBlock Bars { get; private set; }
    internal static CopycatStepBlock Step { get; private set; }
    internal static CopycatPanelBlock Panel { get; private set; }
    internal static CopycatStepBlock ClearStep { get; private set; }
    internal static CopycatPanelBlock ClearPanel { get; private set; }
    internal static BlockEntityType<CopycatBlockEntity> CopycatType { get; private set; }

    internal static void Register()
    {
        Base = CreateRegistry.AddBlock("copycat_base", new CopycatBaseBlock(), MakeSettings(MaterialColor.Clay));
        ClearStep = new CopycatStepBlock(true);
        ClearPanel = new CopycatPanelBlock(true);
        Step = Add("copycat_step", new CopycatStepBlock(false), ClearStep);
        Panel = Add("copycat_panel", new CopycatPanelBlock(false), ClearPanel);
        Bars = CreateRegistry.AddBlock("copycat_bars", new CopycatBarsBlock(),
            MakeSettings(MaterialColor.None).NonOpaque());
        CopycatType = CreateRegistry.AddType("copycat", () => new CopycatBlockEntity(), Step, ClearStep,
            Panel, ClearPanel);
    }

    private static T Add<T>(string name, T block, T clear) where T : CopycatBlock
    {
        ArcBlockSettings settings = MakeSettings(MaterialColor.None).BreakByTool(ArcToolTags.Axes).NonOpaque();
        block.SetTwin(clear);
        CreateRegistry.AddBlock("clear_" + name, clear, settings);
        return BuildingBlocks.Add(name, block, settings);
    }

    private static ArcBlockSettings MakeSettings(MaterialColor color)
    {
        return ArcBlockSettings.Of(Material.Metal, color).Strength(Hardness, Resistance).Sounds(SoundType.Metal)
            .BreakByTool(ArcToolTags.Pickaxes);
    }
}
