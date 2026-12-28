using Arc.Api.Client.Rendering;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class PlayerAims
{
    private const int Pads = 4;

    private static readonly HitResult[] s_hits = new HitResult[Pads];

    internal static void Register()
    {
        WorldRenderEvents.AfterEntities.Register(context =>
        {
            if (context.CameraEntity is LocalPlayer { UserIndex: >= 0 and < Pads } player)
                s_hits[player.UserIndex] = Minecraft.GetInstance().HitResult;
        });
    }

    internal static HitResult Find(int pad) => pad is >= 0 and < Pads ? s_hits[pad] : null;
}
