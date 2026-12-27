using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;

namespace ArcCreate.Packages;

internal static class PackageStyles
{
    private const int RareChance = 7500;
    private const int RareWidth = 12;
    private const int RareHeight = 10;
    private const float RareHook = 21.0f;

    private static readonly string[] s_rareNames =
        { "creeper", "darcy", "evan", "jinx", "kryppers", "simi", "starlotte", "thunder", "up", "vector" };

    private static readonly List<PackageItem> s_standard = new();
    private static readonly List<PackageItem> s_rare = new();

    internal static IReadOnlyList<PackageItem> Standard => s_standard;
    internal static IReadOnlyList<PackageItem> Rare => s_rare;
    internal static PackageItem Default => s_standard[0];

    internal static void Register()
    {
        AddCardboard(12, 12, 23.0f);
        AddCardboard(10, 12, 22.0f);
        AddCardboard(10, 8, 18.0f);
        AddCardboard(12, 10, 21.0f);
        foreach (string name in s_rareNames)
            s_rare.Add(Add(new PackageStyle("rare_" + name + "_package", RareWidth, RareHeight, RareHook, true)));
    }

    internal static ItemInstance PickBox(Random random)
    {
        List<PackageItem> pool = random.NextInt(RareChance) == 0 ? s_rare : s_standard;
        return new ItemInstance(pool[random.NextInt(pool.Count)]);
    }

    private static void AddCardboard(int width, int height, float hook)
    {
        s_standard.Add(Add(new PackageStyle("cardboard_package_" + width + "x" + height, width, height, hook, false)));
    }

    private static PackageItem Add(PackageStyle style)
    {
        var item = new PackageItem(style);
        if (style.IsRare)
            CreateRegistry.AddUnlistedItem(style.Name, item);
        else
            CreateRegistry.AddItem(style.Name, item);
        return item;
    }
}
