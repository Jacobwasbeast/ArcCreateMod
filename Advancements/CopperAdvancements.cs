namespace ArcCreate.Advancements;

internal static class CopperAdvancements
{
    internal static Advancement CopperCasing { get; private set; }
    internal static Advancement Spout { get; private set; }
    internal static Advancement Drain { get; private set; }
    internal static Advancement SteamEngine { get; private set; }
    internal static Advancement SteamWhistle { get; private set; }
    internal static Advancement Backtank { get; private set; }
    internal static Advancement DivingSuit { get; private set; }
    internal static Advancement Pump { get; private set; }
    internal static Advancement GlassPipe { get; private set; }
    internal static Advancement WaterSupply { get; private set; }
    internal static Advancement HosePulley { get; private set; }
    internal static Advancement HoneyDrain { get; private set; }
    internal static Advancement EndlessLava { get; private set; }
    internal static Advancement StrongestBoiler { get; private set; }
    internal static Advancement Foods { get; private set; }
    internal static Advancement LavaDiving { get; private set; }
    internal static Advancement ChainedDrain { get; private set; }
    internal static Advancement CrossStreams { get; private set; }
    internal static Advancement PipeOrgan { get; private set; }

    internal static void Register()
    {
        var page = new AdvancementPage("copper", "create:copper_casing");
        page.AddCollected("copper", "create:copper_ingot");
        CopperCasing = page.Add("copper_casing", "create:copper_casing");
        Spout = page.Add("spout", "create:spout");
        Drain = page.Add("drain", "create:item_drain");
        SteamEngine = page.Add("steam_engine", "create:steam_engine");
        SteamWhistle = page.Add("steam_whistle", "create:steam_whistle");
        Backtank = page.Add("backtank", "create:copper_backtank");
        DivingSuit = page.Add("diving_suit", "create:copper_diving_helmet");
        Pump = page.Add("mechanical_pump_0", "create:mechanical_pump");
        GlassPipe = page.Add("glass_pipe", "create:fluid_pipe");
        WaterSupply = page.Add("water_supply", "minecraft:water_bucket");
        HosePulley = page.Add("hose_pulley", "create:hose_pulley");
        page.AddCollected("chocolate_bucket", "create:chocolate_bucket");
        HoneyDrain = page.Add("honey_drain", "minecraft:beehive");
        EndlessLava = page.Add("hose_pulley_lava", "create:hose_pulley");
        StrongestBoiler = page.Add("steam_engine_maxed", "create:steam_engine");
        Foods = page.Add("foods", "create:chocolate_glazed_berries");
        LavaDiving = page.Add("diving_suit_lava", "create:netherite_diving_helmet");
        ChainedDrain = page.AddHidden("chained_drain", "create:item_drain");
        CrossStreams = page.AddHidden("cross_streams", "minecraft:cobblestone");
        PipeOrgan = page.AddHidden("pipe_organ", "create:steam_whistle");
    }
}
