namespace ArcCreate.Advancements;

internal static class AndesiteAdvancements
{
    internal static Advancement Root { get; private set; }
    internal static Advancement AndesiteCasing { get; private set; }
    internal static Advancement Press { get; private set; }
    internal static Advancement EncasedFan { get; private set; }
    internal static Advancement FanProcessing { get; private set; }
    internal static Advancement SawProcessing { get; private set; }
    internal static Advancement Compacting { get; private set; }
    internal static Advancement Belt { get; private set; }
    internal static Advancement Funnel { get; private set; }
    internal static Advancement Chute { get; private set; }
    internal static Advancement Mixer { get; private set; }
    internal static Advancement WaterWheel { get; private set; }
    internal static Advancement Windmill { get; private set; }
    internal static Advancement Cogs { get; private set; }
    internal static Advancement Millstone { get; private set; }
    internal static Advancement SuperGlue { get; private set; }
    internal static Advancement ContraptionActors { get; private set; }
    internal static Advancement PortableInterface { get; private set; }
    internal static Advancement Stressometer { get; private set; }
    internal static Advancement CuckooClock { get; private set; }
    internal static Advancement StrongestWindmill { get; private set; }
    internal static Advancement FarthestEjector { get; private set; }
    internal static Advancement DeepestPulley { get; private set; }
    internal static Advancement CartPickup { get; private set; }
    internal static Advancement AnvilPlough { get; private set; }
    internal static Advancement LavaWheel { get; private set; }
    internal static Advancement HandCrank { get; private set; }
    internal static Advancement FunnelKiss { get; private set; }
    internal static Advancement FullStress { get; private set; }

    internal static void Register()
    {
        var page = new AdvancementPage("andesite", "create:andesite_casing");
        Root = page.Add("root", "create:brass_hand");
        page.AddCollected("andesite_alloy", "create:andesite_alloy");
        AndesiteCasing = page.Add("andesite_casing", "create:andesite_casing");
        Press = page.Add("mechanical_press", "create:mechanical_press");
        EncasedFan = page.Add("encased_fan", "create:encased_fan");
        FanProcessing = page.Add("fan_processing", "create:propeller");
        SawProcessing = page.Add("saw_processing", "create:mechanical_saw");
        Compacting = page.Add("compacting", "minecraft:iron_block");
        Belt = page.Add("belt", "create:belt_connector");
        Funnel = page.Add("funnel", "create:andesite_funnel");
        Chute = page.Add("chute", "create:chute");
        Mixer = page.Add("mechanical_mixer", "create:mechanical_mixer");
        page.AddCollected("burner", "create:blaze_burner");
        WaterWheel = page.Add("water_wheel", "create:water_wheel");
        Windmill = page.Add("windmill", "create:sail_frame");
        Cogs = page.Add("shifting_gears", "create:cogwheel");
        Millstone = page.Add("millstone", "create:millstone");
        SuperGlue = page.Add("super_glue", "create:super_glue");
        ContraptionActors = page.Add("contraption_actors", "create:mechanical_harvester");
        PortableInterface = page.Add("portable_storage_interface", "create:portable_storage_interface");
        if (AdvancementPage.FindItem("create:goggles") != null)
            page.AddCollectedSet("wrench_goggles", "create:wrench", "create:goggles");
        Stressometer = page.Add("stressometer", "create:stressometer");
        CuckooClock = page.Add("cuckoo_clock", "create:cuckoo_clock");
        StrongestWindmill = page.Add("windmill_maxed", "create:white_sail");
        FarthestEjector = page.Add("ejector_maxed", "create:weighted_ejector");
        DeepestPulley = page.Add("pulley_maxed", "create:rope_pulley");
        CartPickup = page.Add("cart_pickup", "create:chest_minecart_contraption");
        AnvilPlough = page.Add("anvil_plough", "minecraft:chipped_anvil");
        LavaWheel = page.AddHidden("lava_wheel_00000", "create:water_wheel");
        HandCrank = page.AddHidden("hand_crank_000", "create:hand_crank");
        FunnelKiss = page.AddHidden("belt_funnel_kiss", "create:brass_funnel");
        FullStress = page.AddHidden("stressometer_maxed", "create:stressometer");
    }
}
