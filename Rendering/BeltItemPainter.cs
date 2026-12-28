using System;
using ArcCreate.Belts;
using ArcCreate.Packages;
using ConsolesForever.Blocks;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal static class BeltItemPainter
{
    internal const float Height = 15.0f / 16.0f;
    private const float SlopeLift = 1.0f / 8.0f;
    private const float SlopeAngle = 45.0f;
    private const float ItemScale = 0.5f;
    private const float PackageScale = 1.5f;
    private const float PackageLift = 1.0f / 4.0f;
    private const float FlatDrop = -3.0f / 32.0f;
    private const float FlatTurn = 10.0f;
    private const float FlatLayer = 1.0f / 16.0f;
    private const float SolidLayer = 1.0f / 64.0f;
    private const float SolidJitter = 1.0f / 16.0f;
    private const float UprightLift = 3.0f / 32.0f;
    private const float UprightLayer = 1.0f / 16.0f;
    private const float DetailDistance = 16.0f;
    private const float DegreesPerRadian = 180.0f / MathF.PI;

    internal static void Draw(BeltBlockEntity segment, float x, float y, float z, float partialTicks)
    {
        if (segment.Controller is not { } belt)
            return;
        foreach (BeltItem item in belt.Items.All)
        {
            float position = item.LastPosition + (item.Position - item.LastPosition) * partialTicks;
            int at = Math.Clamp((int)MathF.Floor(position), 0, belt.Length - 1);
            if (at == segment.Index && !item.Stack.IsEmpty())
                Draw(segment, item, position, x, y, z, partialTicks);
        }
    }

    private static void Draw(BeltBlockEntity segment, BeltItem item, float position, float x, float y, float z,
        float partialTicks)
    {
        BeltPath path = segment.Path;
        float along = position - segment.Index - 0.5f;
        float aside = item.LastOffset + (item.Offset - item.LastOffset) * partialTicks;
        x += 0.5f + path.Facing.StepX * along + (path.AlongX ? 0.0f : aside);
        y += Height + path.GetHeight(position, segment.Length) - path.Slope.Rise * segment.Index;
        z += 0.5f + path.Facing.StepZ * along - (path.AlongX ? aside : 0.0f);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z);
        if (path.IsOnSlope(position, segment.Length))
            Tilt(path, BeltItem.IsUpright(item.Stack));
        DrawStack(item.Stack, item.Angle, x, y, z);
        GlStateManager.PopMatrix();
    }

    internal static (float X, float Y, float Z) PlaceOnBlock(BeltItem item, (float X, float Y, float Z) origin,
        float position, float partialTicks)
    {
        Direction movement = item.InsertedFrom;
        bool alongX = movement.Axis == DirectionAxis.X;
        float aside = item.LastOffset + (item.Offset - item.LastOffset) * partialTicks;
        return (origin.X + 0.5f + movement.StepX * (position - 0.5f) + (alongX ? 0.0f : aside), origin.Y + Height,
            origin.Z + 0.5f + movement.StepZ * (position - 0.5f) - (alongX ? aside : 0.0f));
    }

    internal static void DrawStack(ItemInstance stack, int angle, float x, float y, float z)
    {
        bool upright = BeltItem.IsUpright(stack);
        bool package = PackageItem.IsPackage(stack);
        bool solid = package || IsSolid(stack);
        bool detailed = x * x + y * y + z * z < DetailDistance * DetailDistance;
        int copies = detailed ? (int)MathF.Log2(stack.GetCount()) / 2 : 0;
        if (upright)
        {
            GlStateManager.Rotatef(MathF.Atan2(x, z) * DegreesPerRadian + 180.0f, 0.0f, 1.0f, 0.0f);
            GlStateManager.Translatef(0.0f, UprightLift, UprightLayer);
        }

        uint seed = (uint)angle;
        for (int i = 0; i <= copies; i++)
        {
            GlStateManager.PushMatrix();
            GlStateManager.Rotatef(angle, 0.0f, 1.0f, 0.0f);
            if (!solid && !upright)
            {
                GlStateManager.Translatef(0.0f, FlatDrop, 0.0f);
                GlStateManager.Rotatef(90.0f, 1.0f, 0.0f, 0.0f);
            }
            else if (solid)
            {
                GlStateManager.Translatef(Jitter.Next(ref seed) * SolidJitter * i, 0.0f,
                    Jitter.Next(ref seed) * SolidJitter * i);
            }

            if (package)
                GlStateManager.Translatef(0.0f, PackageLift, 0.0f);
            float scale = package ? PackageScale : ItemScale;
            GlStateManager.Scalef(scale, scale, scale);
            Minecraft.GetInstance().ItemRenderer.RenderStatic(stack, null, TransformType.Fixed, 1.0f, false,
                null);
            GlStateManager.PopMatrix();
            if (upright)
            {
                GlStateManager.Translatef(0.0f, 0.0f, -UprightLayer);
                continue;
            }

            if (!solid)
                GlStateManager.Rotatef(FlatTurn, 0.0f, 1.0f, 0.0f);
            GlStateManager.Translatef(0.0f, solid ? SolidLayer : FlatLayer, 0.0f);
        }
    }

    private static void Tilt(BeltPath path, bool upright)
    {
        if (!upright)
        {
            float angle = path.Slope == BeltSlope.Downward != path.IsPositive == path.AlongX ? SlopeAngle : -SlopeAngle;
            GlStateManager.Rotatef(angle, path.AlongX ? 0.0f : 1.0f, 0.0f, path.AlongX ? 1.0f : 0.0f);
        }

        GlStateManager.Translatef(0.0f, SlopeLift, 0.0f);
    }

    internal static bool IsSolid(ItemInstance stack)
    {
        ItemIcons icons = ItemIcons.Get(stack.GetItem());
        if (icons is ModelItemIcons models)
            return models.Resolve(stack, null) is { HasItemGeometry: true };
        Block block = Block.ByItem(stack.GetItem());
        return icons.GetIconType() == 0 && block != null &&
               BlockRenderer.CanRender((BlockRenderShape)block.DefaultBlockState.GetRenderShape());
    }
}
