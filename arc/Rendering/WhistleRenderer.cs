using System;
using Arc.Api.Client.Models;
using ArcCreate.Kinetics;
using ArcCreate.Steam.Whistles;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class WhistleRenderer : BlockEntityRenderer
{
    private const float Lift = 4.0f / 16.0f;
    private const float Wiggle = 1.0f / 16.0f;
    private const float TicksPerWiggle = 8.0f;
    private const int FastestWiggle = 4;

    private static readonly SpinningPart[] s_mouths =
        Array.ConvertAll(new[] { "small", "medium", "large" },
            size => new SpinningPart("block/steam_whistle/" + size + "_mouth", Direction.South));

    internal static void Request(ModelLoadingContext context)
    {
        foreach (SpinningPart mouth in s_mouths)
            mouth.Request(context);
    }

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var whistle = (WhistleBlockEntity)blockEntity;
        BlockState state = whistle.Level.GetBlockState(whistle.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not WhistleBlock)
            return;
        WhistleSize size = state.GetValue(WhistleBlock.Size);
        float opening = whistle.GetOpening(a);
        if (whistle.IsBlowing && whistle.Opening > WhistleBlockEntity.OpenEnough)
            opening -= (float)Math.Sin(RotationClock.GetTime(a) / TicksPerWiggle * Math.Tau *
                                       (FastestWiggle - size.Index)) * Wiggle;
        BindTexture(Textures.BlocksLocation);
        s_mouths[size.Index].Draw((float)x, (float)y + opening * Lift, (float)z, WhistleBlock.GetFacing(state),
            DirectionAxis.Y, 0.0f);
    }
}
