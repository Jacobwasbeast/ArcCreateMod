using Arc.Api.Client.Models;
using ArcCreate.Equipment.Backtanks;
using ArcCreate.Kinetics;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Equipment;

internal sealed class BacktankParts
{
    private const float CogHeight = 6.5f / 16.0f - 0.5f;
    private const float CogDepth = 11.0f / 16.0f - 0.5f;

    private static readonly BacktankParts s_copper = new("copper_backtank");
    private static readonly BacktankParts s_netherite = new("netherite_backtank");

    private readonly SpinningPart _cogs;

    private BacktankParts(string name)
    {
        Body = new SpinningPart("block/" + name + "/block", Direction.North);
        Shaft = new SpinningPart("block/" + name + "/block_shaft_input", Direction.UP);
        _cogs = new SpinningPart("block/" + name + "/block_cogs", Direction.North);
    }

    internal SpinningPart Body { get; }
    internal SpinningPart Shaft { get; }

    internal static BacktankParts Of(BacktankBlock block)
    {
        return block == CreateBacktanks.Netherite.Block ? s_netherite : s_copper;
    }

    internal static void Request(ModelLoadingContext context)
    {
        s_copper.RequestParts(context);
        s_netherite.RequestParts(context);
    }

    internal void DrawCogs(Direction facing, float degrees)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Rotatef(RotationClock.FullTurn / 2.0f - facing.ToYRot(), 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(0.0f, CogHeight, CogDepth);
        GlStateManager.Rotatef(degrees, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, -CogHeight, -CogDepth);
        _cogs.DrawHere(Direction.North);
        GlStateManager.PopMatrix();
    }

    private void RequestParts(ModelLoadingContext context)
    {
        Body.Request(context);
        Shaft.Request(context);
        _cogs.Request(context);
    }
}
