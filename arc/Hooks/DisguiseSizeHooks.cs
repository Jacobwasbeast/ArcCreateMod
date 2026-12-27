using Arc;
using ArcCreate.Equipment.Cardboard;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Hooks;

[Mixin(typeof(Player))]
public static class DisguiseSizeHooks
{
    [Inject("UpdatePlayerSize", At.Head)]
    public static void Resize(Player self, ref CallbackInfo ci)
    {
        if (CardboardDisguise.Resize(self))
            ci.Cancel();
    }

    [Inject("GetEyeHeight", At.Return)]
    public static void LowerEyes(Player self, ref CallbackInfo ci, ref float result)
    {
        if (CardboardDisguise.IsBoxSized(self))
            result = CardboardDisguise.EyeHeight;
    }
}
