using Arc.Api.GameRules;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;

namespace ArcCreate.Settings.Server;

internal static class WorldRules
{
    internal const string Movable = "movable";
    internal const string NoPickup = "no_pickup";
    internal const string Unmovable = "unmovable";
    internal const string Everything = "all";
    internal const string Nothing = "none";
    internal const string OnlyCreepers = "creepers";
    internal const string AllowTagged = "allow_tagged";
    internal const string DenyTagged = "deny_tagged";

    internal static GameRuleKey<bool> Stress { get; private set; }
    internal static GameRuleKey<bool> StoresMinedItems { get; private set; }
    internal static GameRuleKey<bool> DropsReplacedBlocks { get; private set; }
    internal static GameRuleKey<bool> CartPickup { get; private set; }
    internal static GameRuleKey<bool> CartsInContainers { get; private set; }
    internal static GameRuleKey<string> SpawnerMovement { get; private set; }
    internal static GameRuleKey<string> ObsidianMovement { get; private set; }
    internal static GameRuleKey<bool> HarvestsYoungCrops { get; private set; }
    internal static GameRuleKey<bool> Replants { get; private set; }
    internal static GameRuleKey<string> ForgivesDeployers { get; private set; }
    internal static GameRuleKey<bool> SeatsMonsters { get; private set; }
    internal static GameRuleKey<bool> PressesStacks { get; private set; }
    internal static GameRuleKey<bool> CutsStacks { get; private set; }
    internal static GameRuleKey<string> EndlessFluids { get; private set; }
    internal static GameRuleKey<bool> FillsEndlessly { get; private set; }
    internal static GameRuleKey<bool> HosesPlaceFluid { get; private set; }
    internal static GameRuleKey<bool> PipesPlaceFluid { get; private set; }
    internal static GameRuleKey<bool> PrintsAir { get; private set; }

    internal static void Register()
    {
        Stress = Add("createStress",
            GameRuleFactory.CreateBooleanRule(true, (server, value) => KineticNetworks.Refresh()));
        StoresMinedItems = Add("createStoreMinedItems", true);
        DropsReplacedBlocks = Add("createDropReplacedBlocks", true);
        CartPickup = Add("createCartPickup", true);
        CartsInContainers = Add("createCartsInContainers", false);
        SpawnerMovement = Add("createSpawnerMovement",
            GameRuleFactory.CreateChoiceRule(NoPickup, Movable, NoPickup, Unmovable));
        ObsidianMovement = Add("createObsidianMovement",
            GameRuleFactory.CreateChoiceRule(Unmovable, Movable, NoPickup, Unmovable));
        HarvestsYoungCrops = Add("createHarvestYoungCrops", false);
        Replants = Add("createReplantCrops", true);
        ForgivesDeployers = Add("createForgiveDeployers",
            GameRuleFactory.CreateChoiceRule(OnlyCreepers, Everything, OnlyCreepers, Nothing));
        SeatsMonsters = Add("createSeatMonsters", true);
        PressesStacks = Add("createPressStacks", false);
        CutsStacks = Add("createCutStacks", false);
        EndlessFluids = Add("createEndlessFluids",
            GameRuleFactory.CreateChoiceRule(AllowTagged, Everything, AllowTagged, DenyTagged, Nothing));
        FillsEndlessly = Add("createFillEndlessly", false);
        HosesPlaceFluid = Add("createHosesPlaceFluid", true);
        PipesPlaceFluid = Add("createPipesPlaceFluid", true);
        PrintsAir = Add("createPrintAir", false);
    }

    internal static bool IsOn(Level level, GameRuleKey<bool> rule)
    {
        return level is ServerLevel world && ModGameRules.Of(world.Server).GetBoolean(rule);
    }

    internal static string Get(Level level, GameRuleKey<string> rule)
    {
        return level is ServerLevel world ? ModGameRules.Of(world.Server).Get(rule) : null;
    }

    internal static string FindMovement(Level level, Block block)
    {
        if (block is MobSpawnerBlock)
            return Get(level, SpawnerMovement);
        return block == Blocks.Obsidian || block == Blocks.CryingObsidian || block == Blocks.RespawnAnchor
            ? Get(level, ObsidianMovement)
            : Movable;
    }

    private static GameRuleKey<bool> Add(string name, bool usual)
    {
        return Add(name, GameRuleFactory.CreateBooleanRule(usual));
    }

    private static GameRuleKey<T> Add<T>(string name, GameRuleType<T> type)
    {
        return GameRuleRegistry.Register(name, GameRuleCategory.Misc, type);
    }
}
