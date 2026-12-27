using Arc.Api.Client.Models;
using ArcCreate.Burners;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class BurnerParts
{
    private const string Folder = "block/blaze_burner/";
    private const float FlameSize = 32.0f;

    private static readonly SpinningPart s_inert = Load("blaze/inert");
    private static readonly SpinningPart s_idle = Load("blaze/idle");
    private static readonly SpinningPart s_active = Load("blaze/active");
    private static readonly SpinningPart s_super = Load("blaze/super");
    private static readonly SpinningPart s_superActive = Load("blaze/super_active");
    private static readonly SpinningPart s_smallRods = Load("rods_small");
    private static readonly SpinningPart s_largeRods = Load("rods_large");
    private static readonly SpinningPart s_superSmallRods = Load("superheated_rods_small");
    private static readonly SpinningPart s_superLargeRods = Load("superheated_rods_large");
    private static readonly SpinningPart s_goggles = Load("goggles");
    private static readonly SpinningPart s_smallGoggles = Load("goggles_small");
    private static readonly StandaloneTexture s_flame = new("block/blaze_burner_flame_scroll");
    private static readonly StandaloneTexture s_superFlame = new("block/blaze_burner_flame_superheated_scroll");

    internal static ScrollingSurface Flame { get; } = new(Folder + "flame", FlameSize, FlameSize);

    internal static void Request(ModelLoadingContext context)
    {
        foreach (SpinningPart part in new[]
                 {
                     s_inert, s_idle, s_active, s_super, s_superActive, s_smallRods, s_largeRods, s_superSmallRods,
                     s_superLargeRods, s_goggles, s_smallGoggles
                 })
            part.Request(context);
        Flame.Request(context);
    }

    internal static SpinningPart Blaze(HeatLevel heat, bool isLifted)
    {
        if (heat == HeatLevel.Seething)
            return isLifted ? s_superActive : s_super;
        if (heat == HeatLevel.Kindled && isLifted)
            return s_active;
        return heat.IsAtLeast(HeatLevel.Fading) ? s_idle : s_inert;
    }

    internal static SpinningPart Goggles(HeatLevel heat)
    {
        return heat.IsAtLeast(HeatLevel.Fading) ? s_goggles : s_smallGoggles;
    }

    internal static SpinningPart SmallRods(HeatLevel heat)
    {
        return heat == HeatLevel.Seething ? s_superSmallRods : s_smallRods;
    }

    internal static SpinningPart LargeRods(HeatLevel heat)
    {
        return heat == HeatLevel.Seething ? s_superLargeRods : s_largeRods;
    }

    internal static StandaloneTexture FlameTexture(HeatLevel heat)
    {
        return heat == HeatLevel.Seething ? s_superFlame : s_flame;
    }

    private static SpinningPart Load(string name) => new(Folder + name, Direction.UP);
}
