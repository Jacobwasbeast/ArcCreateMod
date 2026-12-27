using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcCreate.Equipment.Blueprints;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal sealed class BlueprintRenderer : EntityRenderer
{
    private const float RightAngle = 90.0f;
    private const float Sink = 0.5f - 1.0f / 32.0f;
    private const float Raise = 1.0f / 32.0f + 0.001f;
    private const float ItemScale = 0.5f;
    private const float ItemDepth = 1.0f / 1024.0f;
    private const float SecondaryShift = 0.325f;
    private const float SecondaryScale = 0.625f;

    private static readonly SpinningPart[] s_sheets =
    {
        new("entity/crafting_blueprint_small", Direction.UP), new("entity/crafting_blueprint_medium", Direction.UP),
        new("entity/crafting_blueprint_large", Direction.UP)
    };

    private readonly ItemRenderer _items;

    private BlueprintRenderer(EntityRenderDispatcher dispatcher, ItemRenderer items) : base(dispatcher)
    {
        _items = items;
    }

    internal static void Register()
    {
        EntityRendererRegistry.Instance.Register(CreateBlueprints.EntityType,
            (dispatcher, context) => new BlueprintRenderer(dispatcher, context.GetItemRenderer()));
    }

    internal static void Request(ModelLoadingContext context)
    {
        foreach (SpinningPart sheet in s_sheets)
            sheet.Request(context);
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        var blueprint = (BlueprintEntity)entity;
        BlueprintPlacement placement = blueprint.Placement;
        float shift = placement.Size == 2 ? 0.5f : 0.0f;
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.Rotatef(-placement.Yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.EnableRescaleNormal();
        GlStateManager.PushMatrix();
        GlStateManager.Rotatef(RightAngle + placement.Pitch, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(shift, Sink, -shift);
        s_sheets[placement.Size - 1].DrawHere(Direction.UP);
        GlStateManager.PopMatrix();
        GlStateManager.Rotatef(placement.Pitch, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, 0.0f, Raise);
        DrawItems(blueprint, placement.Size);
        GlStateManager.DisableRescaleNormal();
        GlStateManager.PopMatrix();
    }

    private void DrawItems(BlueprintEntity blueprint, int size)
    {
        int start = size == 3 ? -1 : 0;
        for (int index = 0; index < size * size; index++)
        {
            BlueprintSection section = blueprint.GetSection(index);
            GlStateManager.PushMatrix();
            GlStateManager.Translatef(start + index % size, start + index / size, 0.0f);
            GlStateManager.Scalef(ItemScale, ItemScale, ItemDepth);
            DrawItem(section.Display);
            GlStateManager.Translatef(SecondaryShift, -SecondaryShift, 1.0f);
            GlStateManager.Scalef(SecondaryScale, SecondaryScale, 1.0f);
            DrawItem(section.SecondaryDisplay);
            GlStateManager.PopMatrix();
        }
    }

    private void DrawItem(ItemInstance item)
    {
        if (!item.IsEmpty())
            _items.RenderStatic(item, null, TransformType.GUI, 1.0f, false, null);
    }
}
