using System;
using Arc.Api.Client.Models;
using ArcCreate.Decoration.Bells;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class BellRenderer : BlockEntityRenderer
{
    private const float DegreesPerRadian = 180.0f / MathF.PI;
    private const float RightAngle = 90.0f;

    private static readonly SpinningPart s_peculiar = new("block/peculiar_bell", Direction.South);
    private static readonly SpinningPart s_haunted = new("block/haunted_bell", Direction.South);

    private readonly SpinningPart _bell;

    private BellRenderer(SpinningPart bell)
    {
        _bell = bell;
    }

    internal static void Load(ModelLoadingContext context)
    {
        s_peculiar.Request(context);
        s_haunted.Request(context);
    }

    internal static BellRenderer MakePeculiar() => new(s_peculiar);

    internal static BellRenderer MakeHaunted() => new(s_haunted);

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var bell = (TollingBellBlockEntity)blockEntity;
        BlockState state = bell.Level.GetBlockState(bell.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not TollingBellBlock)
            return;
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        if (bell.IsRinging)
        {
            Direction around = bell.RingDirection.GetCounterClockWise();
            GlStateManager.Rotatef(bell.GetSwing(a) * DegreesPerRadian, around.StepX, around.StepY, around.StepZ);
        }

        GlStateManager.Rotatef((TollingBellBlock.IsOnWall(state) ? RightAngle : 0.0f) -
                               TollingBellBlock.FacingOf(state).ToYRot(), 0.0f, 1.0f, 0.0f);
        _bell.Draw(-0.5f, -0.5f, -0.5f, Direction.South, DirectionAxis.Y, 0.0f);
        GlStateManager.PopMatrix();
    }
}
