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
    private const double DegreesPerTick = 0.3;
    private const double FullTurn = 360.0;
    private const float ToothOffset = 22.5f;
    private static long s_ticks;

    internal static void Tick() => s_ticks++;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var entity = (KineticBlockEntity)blockEntity;
        BlockState state = entity.GetState();
        if (breakProgress >= 0 || state.GetBlock() is not KineticBlock block)
            return;
        BindTexture(Textures.BlocksLocation);
        Draw(entity, state, block, (float)x, (float)y, (float)z, a);
    }

    protected abstract void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks);

    protected static double GetTime(float partialTicks) => s_ticks + (double)partialTicks;

    protected static float Turned(float speed, float partialTicks)
    {
        return (float)(GetTime(partialTicks) * speed * DegreesPerTick % FullTurn);
    }

    protected static float GetOffset(DirectionAxis axis, BlockPos pos)
    {
        return (AxisMath.AcrossSum(axis, pos) & 1) == 0 ? ToothOffset : 0.0f;
    }
}
