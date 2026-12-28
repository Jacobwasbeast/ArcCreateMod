using System.Collections.Generic;
using Arc;
using ArcCreate.Advancements;
using ConsolesForever.Client.Gui.Scenes.Menus;
using ConsolesForever.Platform;
using ConsolesForever.Stats;

namespace ArcCreate.Hooks;

[Mixin(typeof(AchievementsMenuScene))]
public static class HiddenAchievementHooks
{
    [ModifyValue(".ctor", "AchievementPage::get_Achievements")]
    public static IReadOnlyList<Achievement> HideAtStart(IReadOnlyList<Achievement> achievements,
        AchievementsMenuScene self) => FindShown(achievements, self.PlayerId);

    [ModifyValue("Refresh", "AchievementPage::get_Achievements")]
    public static IReadOnlyList<Achievement> HideFromTotal(IReadOnlyList<Achievement> achievements,
        AchievementsMenuScene self) => FindShown(achievements, self.PlayerId);

    [ModifyValue("RefreshPage", "AchievementPage::get_Achievements")]
    public static IReadOnlyList<Achievement> HideFromPage(IReadOnlyList<Achievement> achievements,
        AchievementsMenuScene self) => FindShown(achievements, self.PlayerId);

    private static IReadOnlyList<Achievement> FindShown(IReadOnlyList<Achievement> achievements, int playerId)
    {
        List<Achievement> shown = null;
        for (int i = 0; i < achievements.Count; i++)
        {
            Achievement achievement = achievements[i];
            bool isShown = !AdvancementPage.IsHidden(achievement) ||
                           C4JProfile.Instance.IsUnlocked(playerId, achievement);
            if (isShown)
            {
                shown?.Add(achievement);
                continue;
            }

            if (shown != null)
                continue;
            shown = new List<Achievement>(achievements.Count);
            for (int before = 0; before < i; before++)
                shown.Add(achievements[before]);
        }

        return shown ?? achievements;
    }
}
