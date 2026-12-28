using Arc.Api.Client.Models;
using ArcCreate.Inputs;
using ArcCreate.Redstone.Controllers;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class LecternControllerRenderer : BlockEntityRenderer
{
    private const float Height = 1.45f;
    private const float Forward = 0.28f;
    private const float QuarterTurn = 90.0f;
    private const float Tilt = -22.0f;

    private static readonly SpinningPart s_body = new(ControllerPads.Body, Direction.UP);
    private static readonly SpinningPart s_powered = new(ControllerPads.PoweredBody, Direction.UP);
    private static readonly SpinningPart s_button = new(ControllerPads.Button, Direction.UP);

    internal static void Load(ModelLoadingContext context)
    {
        s_body.Request(context);
        s_powered.Request(context);
        s_button.Request(context);
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var lectern = (LecternControllerBlockEntity)blockEntity;
        BlockState state = lectern.Level.GetBlockState(lectern.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not LecternControllerBlock)
            return;
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + Height, (float)z + 0.5f);
        GlStateManager.Rotatef(-state.GetValue(LecternBlock.Facing()).ToYRot() - QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(Forward, 0.0f, 0.0f);
        GlStateManager.Rotatef(Tilt, 0.0f, 0.0f, 1.0f);
        (lectern.HasUser ? s_powered : s_body).DrawHere(Direction.UP);
        if (lectern.HasUser)
            DrawButtons(lectern, a);
        GlStateManager.PopMatrix();
    }

    private static void DrawButtons(LecternControllerBlockEntity lectern, float partialTicks)
    {
        LocalPlayer player = Minecraft.GetInstance().Player;
        ControllerSession session = lectern.IsUsedBy(player) ? ControllerSession.Of(player) : null;
        for (int button = 0; button < MoveButtons.Count; button++)
        {
            (float x, float z) = ControllerPads.GetPlace(button);
            float depression = session?.GetDepression(button, partialTicks) ?? 0.0f;
            GlStateManager.PushMatrix();
            GlStateManager.Translatef(x, -ControllerPads.Travel * depression, z);
            s_button.DrawHere(Direction.UP);
            GlStateManager.PopMatrix();
        }
    }
}
