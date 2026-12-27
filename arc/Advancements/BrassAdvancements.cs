namespace ArcCreate.Advancements;

internal static class BrassAdvancements
{
    internal static Advancement BrassCasing { get; private set; }
    internal static Advancement Deployer { get; private set; }
    internal static Advancement SpeedController { get; private set; }
    internal static Advancement MechanicalArm { get; private set; }
    internal static Advancement Crafter { get; private set; }
    internal static Advancement CrushingWheel { get; private set; }
    internal static Advancement HauntedBell { get; private set; }
    internal static Advancement ClockworkBearing { get; private set; }
    internal static Advancement DisplayLink { get; private set; }
    internal static Advancement PotatoCannon { get; private set; }
    internal static Advancement ExtendoGrip { get; private set; }
    internal static Advancement LinkedController { get; private set; }
    internal static Advancement ArmBurner { get; private set; }
    internal static Advancement FastestCrusher { get; private set; }
    internal static Advancement ArmManyTargets { get; private set; }
    internal static Advancement CollidingPotatoes { get; private set; }
    internal static Advancement SelfDeploying { get; private set; }
    internal static Advancement FistBump { get; private set; }
    internal static Advancement LazyCrafter { get; private set; }
    internal static Advancement DualGrips { get; private set; }
    internal static Advancement MusicalArm { get; private set; }

    internal static void Register()
    {
        var page = new AdvancementPage("brass", "create:brass_casing");
        page.AddCollected("brass", "create:brass_ingot");
        BrassCasing = page.Add("brass_casing", "create:brass_casing");
        page.AddCollected("rose_quartz", "create:polished_rose_quartz");
        Deployer = page.Add("deployer", "create:deployer");
        page.AddCollected("precision_mechanism", "create:precision_mechanism");
        SpeedController = page.Add("speed_controller", "create:rotation_speed_controller");
        MechanicalArm = page.Add("mechanical_arm", "create:mechanical_arm");
        Crafter = page.Add("mechanical_crafter", "create:mechanical_crafter");
        CrushingWheel = page.Add("crushing_wheel", "create:crushing_wheel");
        HauntedBell = page.Add("haunted_bell", "create:haunted_bell");
        ClockworkBearing = page.Add("clockwork_bearing", "create:clockwork_bearing");
        DisplayLink = page.Add("display_link", "create:display_link");
        PotatoCannon = page.Add("potato_cannon", "create:potato_cannon");
        ExtendoGrip = page.Add("extendo_grip", "create:extendo_grip");
        LinkedController = page.Add("linked_controller", "create:linked_controller");
        ArmBurner = page.Add("arm_blaze_burner", "create:blaze_burner");
        FastestCrusher = page.Add("crusher_maxed_0000", "create:crushing_wheel");
        ArmManyTargets = page.Add("arm_many_targets", "create:mechanical_arm");
        CollidingPotatoes = page.Add("potato_cannon_collide", "minecraft:carrot");
        SelfDeploying = page.Add("self_deploying", "minecraft:rail");
        FistBump = page.AddHidden("fist_bump", "create:deployer");
        LazyCrafter = page.AddHidden("crafter_lazy_000", "create:mechanical_crafter");
        DualGrips = page.AddHidden("extendo_grip_dual", "create:extendo_grip");
        MusicalArm = page.AddHidden("musical_arm", "minecraft:jukebox");
    }
}
