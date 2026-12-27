using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal abstract class KineticRenderer : BlockEntityRenderer
{
    private static readonly (float Red, float Green, float Blue) s_overstressed = (1.0f, 0.0f, 0.0f);
    private static readonly (float Red, float Green, float Blue) s_relieved = (0.0f, 1.0f, 187.0f / 255.0f);

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var entity = (KineticBlockEntity)blockEntity;
        if (breakProgress >= 0 || !entity.FitsBlock)
            return;
        BlockState state = entity.GetState();
        BindTexture(Textures.BlocksLocation);
        float flash = entity.StressFlash;
        if (flash != 0.0f)
        {
            (float red, float green, float blue) = flash > 0.0f ? s_overstressed : s_relieved;
            float weight = System.Math.Abs(flash);
            GlStateManager.Color4f(Mix(red, weight), Mix(green, weight), Mix(blue, weight), 1.0f);
        }

        Draw(entity, state, (KineticBlock)state.GetBlock(), (float)x, (float)y, (float)z, a);
        if (flash != 0.0f)
            GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }

    protected abstract void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks);

    private static float Mix(float colour, float weight) => 1.0f + (colour - 1.0f) * weight;

    protected static float Turned(float speed, float partialTicks) => RotationClock.GetTurned(speed, partialTicks);

    protected static float GetOffset(DirectionAxis axis, BlockPos pos) => RotationClock.GetOffset(axis, pos);
}
