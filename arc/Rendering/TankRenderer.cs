using ArcCreate.Fluids;
using ArcCreate.Fluids.Tanks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering;

internal sealed class TankRenderer : BlockEntityRenderer
{
    private const float Cap = 1.0f / 4.0f;
    private const float Wall = 1.0f / 16.0f + 1.0f / 128.0f;
    private const float Puddle = 1.0f / 16.0f;
    private const float Visible = 1.0f / 512.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var tank = (TankBlockEntity)blockEntity;
        FluidCell cell = tank.Cell;
        if (breakProgress >= 0 || !tank.IsController || cell.IsEmpty)
            return;
        float room = tank.Height - 2.0f * Cap - Puddle;
        float depth = tank.Shown.Get(a) * room;
        if (depth < Visible)
            return;
        BindTexture(Textures.BlocksLocation);
        FluidBox.Begin();
        FluidBox.Draw(cell.Resource, tank.Level, tank.Pos, ((float)x, (float)y, (float)z), (Wall, Cap, Wall),
            (tank.Width - Wall, Cap + Puddle + depth, tank.Width - Wall));
        FluidBox.End();
    }
}
