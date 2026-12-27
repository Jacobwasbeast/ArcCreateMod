using Arc.Api.Client.Hints;
using Arc.Api.Client.Screen;
using Arc.Api.Util;
using ArcCreate.Settings;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Screens;

internal static class CreateScreens
{
    private const string ChangePrompt = "tooltip.arccreate.change";

    private static ClientScreenType s_number;

    internal static int NumberId => s_number.SceneId;

    internal static void Register()
    {
        s_number = ClientScreenType.Register(new Identifier(CreateMod.Id, "number"),
            (pad, data, layer) => new NumberScene(pad, layer, (NumberRequest)data));
        BlockNumbers.Opening += OpenNumber;
        ButtonPromptCallback.Event.Register(ShowPrompt);
    }

    private static void OpenNumber(Player player, BlockPos pos)
    {
        if (player is LocalPlayer local && player.Level.GetBlockEntity(pos) is INumbered numbered)
            s_number.Open(local.UserIndex, new NumberRequest(pos, numbered.Number.Range, numbered.Number.Value));
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        Player player = prompts.GetPlayer();
        if (!player.IsSneaking() &&
            BlockNumbers.Find(player, player.Level, Minecraft.GetInstance().HitResult) != null)
            prompts.SetUse(ChangePrompt);
    }
}
