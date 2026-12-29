using Arc.Api.Achievements;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Items;
using ConsolesForever.Stats;

namespace ArcCreate.Advancements;

internal sealed class AdvancementPage
{
    private const string Prefix = "advancement.create.";
    private const string DescriptionSuffix = ".desc";

    private readonly AchievementPage _page;

    internal AdvancementPage(string id, string icon)
    {
        _page = ArcAchievements.RegisterPage(IdOf(id), new ItemInstance(FindItem(icon)));
    }

    internal static Item FindItem(string id) => Registry.Items.Get(new Identifier(id));

    internal Advancement Add(string id, string icon) => new(AddAchievement(id, icon));

    internal Advancement AddHidden(string id, string icon) => new(AddAchievement(id, icon, true));

    internal void AddCollected(string id, string item) => CollectedItems.Add(FindItem(item), Add(id, item));

    internal void AddCollectedSet(string id, params string[] items)
    {
        var steps = new AchievementStep[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            Item item = FindItem(items[i]);
            Stat stat = ArcAchievements.RegisterStat(IdOf(id + "_" + i));
            CollectedItems.Add(item, new Advancement(stat));
            steps[i] = new AchievementStep(new ItemInstance(item), stat);
        }

        AddAchievement(id, items[0]).SetGoal(new AchievementGoal(steps));
    }

    private Achievement AddAchievement(string id, string icon, bool isHidden = false)
    {
        return ArcAchievements.Register(IdOf(id), _page, new Achievement(new ItemInstance(FindItem(icon)))
        {
            Title = Prefix + id,
            Description = Prefix + id + DescriptionSuffix,
            IsHidden = isHidden
        });
    }

    private static Identifier IdOf(string id) => new(CreateMod.Id, id);
}
