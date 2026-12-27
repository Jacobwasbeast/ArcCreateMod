using Arc.Api.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal static class ToolboxParts
{
    private const float HingeHeight = 6.0f / 16.0f - 0.5f;
    private const float HingeDepth = 12.0f / 16.0f - 0.5f;
    private const float LidDegrees = 135.0f;
    private const float DrawerHeight = 1.0f / 8.0f;
    private const float DrawerReach = 0.175f;
    private const int DrawerCount = 2;

    private static readonly SpinningPart[] s_bodies = MakeParts("block/{0}_toolbox");
    private static readonly SpinningPart[] s_lids = MakeParts("block/toolbox/lid/{0}");
    private static readonly SpinningPart s_drawer = new("block/toolbox/drawer", Direction.North);

    internal static void Request(ModelLoadingContext context)
    {
        s_drawer.Request(context);
        foreach (DyeColor color in DyeColor.ByBlockData)
        {
            s_bodies[color.BlockData].Request(context);
            s_lids[color.BlockData].Request(context);
        }
    }

    internal static void DrawBody(DyeColor color) => s_bodies[color.BlockData].DrawHere(Direction.North);

    internal static void DrawMoving(DyeColor color, float lid, float drawers)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, HingeHeight, HingeDepth);
        GlStateManager.Rotatef(LidDegrees * lid, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -HingeHeight, -HingeDepth);
        s_lids[color.BlockData].DrawHere(Direction.North);
        GlStateManager.PopMatrix();
        for (int i = 0; i < DrawerCount; i++)
        {
            GlStateManager.PushMatrix();
            GlStateManager.Translatef(0.0f, i * DrawerHeight, -drawers * DrawerReach * (DrawerCount - i));
            s_drawer.DrawHere(Direction.North);
            GlStateManager.PopMatrix();
        }
    }

    private static SpinningPart[] MakeParts(string model)
    {
        var parts = new SpinningPart[DyeColor.ByBlockData.Length];
        foreach (DyeColor color in DyeColor.ByBlockData)
            parts[color.BlockData] = new SpinningPart(model.Replace("{0}", color.GetJavaName()), Direction.North);
        return parts;
    }
}
