using System;
using System.Collections.Generic;
using Arc.Api.Client.Item;
using ArcCreate.Assemblies;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Rendering;

internal static class AssemblyTooltip
{
    private const string Title = "create.recipe.sequenced_assembly";
    private const string Arrow = "-> ";

    internal static void Register() => ItemTooltipCallback.Event.Register(Add);

    private static void Add(ItemInstance stack, TooltipContext context, List<HtmlString> lines)
    {
        if (AssemblyRecipes.FindPlan(stack) is not { } plan)
            return;
        int done = AssemblyPlan.GetStepsDone(stack);
        AddLine(lines, "", MinecraftColour.Notset);
        AddLine(lines, L10N.GetString(Title), MinecraftColour.HTMLColor7);
        AddLine(lines, AssemblyText.Fill("progress", done.ToString(), plan.StepCount.ToString()),
            MinecraftColour.HTMLColor8);
        int shown = Math.Min(plan.Length, plan.StepCount - done);
        for (int i = 0; i < shown; i++)
        {
            AssemblyStep step = plan.StepAt(done + i);
            string text = step.Book.Describe(step.Recipe);
            if (i == 0)
                AddLine(lines, AssemblyText.Fill("next", text), MinecraftColour.HTMLColorB);
            else
                AddLine(lines, Arrow + text, MinecraftColour.HTMLColor3);
        }
    }

    private static void AddLine(List<HtmlString> lines, string text, MinecraftColour colour)
    {
        lines.Add(new HtmlString("", colour, false, false, 0) { Text = text });
    }
}
