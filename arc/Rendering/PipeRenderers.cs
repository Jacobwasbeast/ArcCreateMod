using Arc.Api.Client.Rendering;
using ArcCreate.Fluids.Hoses;
using ArcCreate.Fluids.Pipes;
using ArcCreate.Fluids.Potions;
using ArcCreate.Rendering.Connected;

namespace ArcCreate.Rendering;

internal static class PipeRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        renderers.Register(CreatePipes.GlassType, dispatcher => new GlassPipeRenderer());
        renderers.Register(CreatePipes.SmartType, dispatcher => new SmartPipeRenderer());
        renderers.Register(CreateHoses.PulleyType, dispatcher => new HosePulleyRenderer());
        FluidVariantRendering.Register(PotionFluid.Block, new PotionFluidRenderHandler());
        BlockEntityRenderData.Register(CreatePipes.GlassType, pipe => pipe.Bracket.State);
        JoinedTextures.Register(
            new CasingJoining(CasingSheets.Copper, (state, face) => !CreatePipes.Encased.IsOpenAt(state, face)),
            CreatePipes.Encased);
    }
}
