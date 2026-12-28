using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;

namespace ArcCreate.Decoration.Clocks;

internal static class CreateClocks
{
    private const float Hardness = 2.0f;
    private const float Resistance = 3.0f;
    private const float StressImpact = 1.0f;

    internal static BlockEntityType<CuckooClockBlockEntity> ClockType { get; private set; }

    internal static void Register()
    {
        CuckooClockBlock regular = AddBlock("cuckoo_clock", false);
        CuckooClockBlock mysterious = AddBlock("mysterious_cuckoo_clock", true);
        CreateRegistry.AddItem("cuckoo_clock", new KineticItem(regular));
        CreateRegistry.AddUnlistedItem("mysterious_cuckoo_clock", new KineticItem(mysterious));
        ClockType = CreateRegistry.AddType("cuckoo_clock", () => new CuckooClockBlockEntity(), regular, mysterious);
    }

    private static CuckooClockBlock AddBlock(string name, bool isMysterious)
    {
        var clock = new CuckooClockBlock(isMysterious) { StressImpact = StressImpact };
        CreateRegistry.AddBlock(name, clock, ArcBlockSettings.Of(Material.Wood, MaterialColor.TerracottaYellow)
            .Strength(Hardness, Resistance).Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes)
            .BreakByTool(ArcToolTags.Pickaxes).NonOpaque());
        return clock;
    }
}
