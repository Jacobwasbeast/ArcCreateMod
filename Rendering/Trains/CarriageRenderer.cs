using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Rendering.Contraptions;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Running;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Rendering.Trains;

internal sealed class CarriageRenderer : OrientedContraptionRenderer
{
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;

    internal CarriageRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher)
    {
    }

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        var body = (CarriageEntity)entity;
        if (!body.IsShown || body.Contraption == null)
            return;
        base.Render(entity, x, y, z, yaw, partialTick);
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        Draw(body, body.Carriage.LeadingBogey, 0, partialTick);
        if (body.Carriage.HasTwoBogeys)
            Draw(body, body.Carriage.TrailingBogey, body.Carriage.Spacing, partialTick);
        GlStateManager.PopMatrix();
    }

    public override void RenderSecondPass(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        if (((CarriageEntity)entity).IsShown)
            base.RenderSecondPass(entity, x, y, z, yaw, partialTick);
    }

    private static void Draw(CarriageEntity body, TrainBogey bogey, int spacing, float partialTick)
    {
        BlockPos local = BlockPos.Zero.Relative(body.Facing.GetCounterClockWise(), spacing);
        if (body.Contraption.GetView(local) != PortalView.Shown)
            return;
        float turn = body.GetTurn(partialTick);
        float pitch = body.GetPitch(partialTick);
        BlockLight.Use(body.Level, body.ToWorld(Vector3d.CentreOf(local), partialTick).ToBlockPos());
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.PushMatrix();
        GlStateManager.Rotatef(turn + QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(-pitch, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.0f, 0.0f, -spacing);
        GlStateManager.Rotatef(-HalfTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(pitch, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(-turn - QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(bogey.GetYaw(partialTick), 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(bogey.GetPitch(partialTick), 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, 0.5f, 0.0f);
        BogeyPainter.Draw(bogey.IsLarge, bogey.GetWheelAngle(partialTick));
        GlStateManager.PopMatrix();
    }
}
