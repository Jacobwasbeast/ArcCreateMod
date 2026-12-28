namespace ArcCreate.Advancements;

internal static class TrainAdvancements
{
    internal static Advancement RailwayCasing { get; private set; }
    internal static Advancement Train { get; private set; }
    internal static Advancement Conductor { get; private set; }
    internal static Advancement Signal { get; private set; }
    internal static Advancement Portal { get; private set; }
    internal static Advancement TrackFactory { get; private set; }
    internal static Advancement DisplayBoard { get; private set; }
    internal static Advancement Whistle { get; private set; }
    internal static Advancement LongTrain { get; private set; }
    internal static Advancement LongTravel { get; private set; }
    internal static Advancement RedSignal { get; private set; }
    internal static Advancement Roadkill { get; private set; }
    internal static Advancement Crash { get; private set; }
    internal static Advancement BackwardsCrash { get; private set; }

    internal static void Register()
    {
        var page = new AdvancementPage("trains", "create:railway_casing");
        page.AddCollected("sturdy_sheet", "create:sturdy_sheet");
        RailwayCasing = page.Add("train_casing_00", "create:railway_casing");
        Train = page.Add("train", "create:track_station");
        Conductor = page.Add("conductor", "create:schedule");
        Signal = page.Add("track_signal", "create:track_signal");
        page.AddCollected("track_0", "create:track");
        Portal = page.Add("train_portal", "minecraft:crying_obsidian");
        TrackFactory = page.Add("track_crafting_factory", "create:mechanical_press");
        DisplayBoard = page.Add("display_board_0", "create:display_board");
        Whistle = page.Add("train_whistle", "create:steam_whistle");
        LongTrain = page.Add("long_train", "minecraft:minecart");
        LongTravel = page.Add("long_travel", "create:green_seat");
        RedSignal = page.AddHidden("red_signal", "create:track_signal");
        Roadkill = page.AddHidden("train_roadkill", "minecraft:diamond_sword");
        Crash = page.AddHidden("train_crash", "create:incomplete_track");
        BackwardsCrash = page.AddHidden("train_crash_backwards", "create:incomplete_track");
    }
}
