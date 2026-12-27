using System;
using ArcCreate.Belts;
using ArcCreate.Decoration.Cloths;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class TableClothRenderer : BlockEntityRenderer
{
    private const float Height = 3.0f / 16.0f;
    private const float Spread = 5.0f / 16.0f;
    private const float Drop = 0.005f;
    private const float FirstAngle = 45.0f;
    private const float HalfTurn = 180.0f;
    private const float FullTurn = 360.0f;
    private const float RadiansPerDegree = MathF.PI / HalfTurn;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var cloth = (TableClothBlockEntity)blockEntity;
        int count = cloth.Items.Count;
        if (breakProgress >= 0 || count == 0)
            return;
        float turn = HalfTurn - cloth.Facing.ToYRot();
        for (int i = 0; i < count; i++)
        {
            (float sin, float cos) = MathF.SinCos((turn + FirstAngle + i * FullTurn / count) * RadiansPerDegree);
            float spread = count > 1 ? Spread : 0.0f;
            float drop = count > 1 && i % 2 == 0 ? Drop : 0.0f;
            Draw(cloth.Items[i], turn, (float)x + 0.5f + sin * spread, (float)y + Height - drop,
                (float)z + 0.5f + cos * spread);
        }
    }

    private static void Draw(ItemInstance item, float turn, float x, float y, float z)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z);
        if (!BeltItem.IsUpright(item))
            GlStateManager.Rotatef(BeltItemPainter.IsSolid(item) ? turn : HalfTurn, 0.0f, 1.0f, 0.0f);
        BeltItemPainter.DrawStack(item, 0, x, y, z);
        GlStateManager.PopMatrix();
    }
}
