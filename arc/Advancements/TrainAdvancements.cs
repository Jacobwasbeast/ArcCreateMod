namespace ArcCreate.Advancements;

internal static class TrainAdvancements
{
    internal static Advancement RailwayCasing { get; private set; }
    internal static Advancement TrackFactory { get; private set; }

    internal static void Register()
    {
        var page = new AdvancementPage("trains", "create:railway_casing");
        page.AddCollected("sturdy_sheet", "create:sturdy_sheet");
        RailwayCasing = page.Add("train_casing_00", "create:railway_casing");
        page.AddCollected("track_0", "create:track");
        TrackFactory = page.Add("track_crafting_factory", "create:mechanical_press");
    }
}
