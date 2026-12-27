using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Rendering.Contraptions.Actors;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Rendering.Contraptions;

internal class ContraptionRenderer : EntityRenderer
{
    private const int GreaterTest = 4;
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const float LeastAlpha = 0.1f;

    internal ContraptionRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override bool HasSecondPass() => true;

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        Draw((ContraptionEntity)entity, x, y, z, partialTick, false);
    }

    public override void RenderSecondPass(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        Draw((ContraptionEntity)entity, x, y, z, partialTick, true);
    }

    private void Draw(ContraptionEntity entity, double x, double y, double z, float partialTick,
        bool translucent)
    {
        if (entity.Contraption == null)
            return;
        ContraptionLevel level = ContraptionLevel.Of(entity.Level);
        level.Show(entity.Contraption);
        ContraptionPicture picture = FindPicture(level, entity);
        level.ShownEntities = picture.Entities;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        Turn(entity, partialTick);
        Lighting.TurnOn();
        GlStateManager.EnableCull();
        GlStateManager.AlphaFunc(GreaterTest, LeastAlpha);
        if (translucent)
        {
            GlStateManager.EnableBlend();
            GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
            GlStateManager.DepthMask(false);
        }

        BindTexture(Textures.BlocksLocation);
        foreach (RecordedCell cell in picture.Cells)
        {
            if (cell.IsTranslucent != translucent)
                continue;
            UseLight(entity, cell.Centre, cell.Glow, partialTick);
            GlStateManager.CallList(cell.List);
        }

        if (translucent)
        {
            GlStateManager.DepthMask(true);
            GlStateManager.DisableBlend();
        }

        if (!translucent)
            DrawActors(entity, picture, partialTick);
        foreach (BlockEntity shown in picture.Entities.Values)
        {
            BlockPos pos = shown.GetBlockPos();
            UseLight(entity, Vector3d.CentreOf(pos), 0, partialTick);
            GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
            BlockEntityRenderDispatcher.Instance.Render(shown, pos.X, pos.Y, pos.Z, partialTick, translucent, 1.0f,
                true);
        }

        GlStateManager.PopMatrix();
    }

    private static void DrawActors(ContraptionEntity entity, ContraptionPicture picture, float partialTick)
    {
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        foreach (PaintedActor actor in picture.Actors)
        {
            UseLight(entity, Vector3d.CentreOf(actor.Context.Block.Pos), 0, partialTick);
            actor.Painter.Draw(actor.Context, partialTick);
        }
    }

    private static ContraptionPicture FindPicture(ContraptionLevel level, ContraptionEntity entity)
    {
        var current = entity.Picture as ContraptionPicture;
        if (current != null && current.Version == entity.Contraption.Version)
            return current;
        entity.Picture?.Dispose();
        var picture = new ContraptionPicture(level, entity.Contraption, current);
        entity.Picture = picture;
        return picture;
    }

    protected virtual void Turn(ContraptionEntity entity, float partialTick)
    {
        if (entity is not ControlledContraptionEntity { Axis: { } axis } controlled)
            return;
        GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
        GlStateManager.Rotatef(controlled.GetAngle(partialTick), axis == DirectionAxis.X ? 1.0f : 0.0f,
            axis == DirectionAxis.Y ? 1.0f : 0.0f, axis == DirectionAxis.Z ? 1.0f : 0.0f);
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
    }

    private static void UseLight(ContraptionEntity entity, Vector3d local, int glow, float partialTick)
    {
        BlockPos pos = entity.ToWorld(local, partialTick).ToBlockPos();
        BlockLight.Use(entity.Level, pos, glow);
    }
}
