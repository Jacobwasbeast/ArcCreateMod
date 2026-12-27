using System;
using Arc;
using ArcCreate.Ponder;
using ArcCreate.Ponder.Menus;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Core;
using ConsolesForever.Sounds;

namespace ArcCreate.Hooks;

[Mixin(typeof(UINativeContainerScene))]
public static class ItemHelpHooks
{
    private const ToolTipButton HelpButton = (ToolTipButton)5;
    private const int DropAction = 5;
    private const float LowestDrop = 146.0f;

    [Inject(nameof(UINativeContainerScene.SetToolTip), At.Head)]
    public static void Offer(UINativeContainerScene self, ToolTipButton button, ToolTipItem item, ref CallbackInfo ci)
    {
        if (button != HelpButton || item == ToolTipItem.WhatIsThis || Find(self) == null)
            return;
        self.SetToolTip(button, ToolTipItem.WhatIsThis);
        ci.Cancel();
    }

    [Inject(nameof(UINativeContainerScene.HandleKeyDown), At.Head)]
    public static void Open(UINativeContainerScene self, int pad, int action, bool repeat, ref CallbackInfo ci,
        ref bool result)
    {
        if (action != (int)ControllerActionId.MenuPageDown || repeat || Find(self) is not { } item)
            return;
        ConsoleUIController.Instance.PlayUISFX(SoundEvents.UIPress);
        PonderScreens.Open(pad, item);
        result = true;
        ci.Cancel();
    }

    [Inject("ActionTop", At.Return)]
    public static void MakeRoom(UINativeContainerScene self, int action, ref CallbackInfo ci, ref float result)
    {
        if (action == DropAction && Find(self) != null)
            result = MathF.Max(result, self.WindowY0 + LowestDrop);
    }

    private static string Find(UINativeContainerScene scene)
    {
        SceneSection section = scene.CurrentSection;
        if (section == SceneSection.None || scene.CurrentSlotX < 0 || scene.CurrentSlotY < 0 ||
            !scene.IsSectionSlotList(section))
            return null;
        int slot = scene.GetCurrentIndex(section);
        return slot < 0 || slot >= scene.Menu.Slots.Count
            ? null
            : PonderBook.Find(scene.Menu.GetSlot(slot).GetItem());
    }
}
