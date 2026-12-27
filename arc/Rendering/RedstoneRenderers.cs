using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcCreate.Redstone;
using ArcCreate.Redstone.Controllers;
using ArcCreate.Redstone.Detectors;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Redstone.Links;

namespace ArcCreate.Rendering;

internal static class RedstoneRenderers
{
    internal static void Register()
    {
        ModelLoadingRegistry.Register(AnalogLeverRenderer.Load);
        ModelLoadingRegistry.Register(PulseRenderer.Load);
        ModelLoadingRegistry.Register(LecternControllerRenderer.Load);
        ControllerItemRenderer.Register();
        ModelLoadingRegistry.Register(LinkBulb.Load);
        ControllerOutline.Register();
        HighlightOutline.Register();
        DisplayTargetOutline.Register();
        BlockEntityRendererRegistry renderers = BlockEntityRendererRegistry.Instance;
        renderers.Register(CreateRedstone.AnalogLeverType, dispatcher => new AnalogLeverRenderer());
        renderers.Register(CreateRedstone.PulseRepeaterType, dispatcher => new PulseRenderer());
        renderers.Register(CreateRedstone.PulseExtenderType, dispatcher => new PulseRenderer());
        renderers.Register(CreateRedstone.PulseTimerType, dispatcher => new PulseRenderer());
        renderers.Register(CreateLinks.LinkType, dispatcher => new RedstoneLinkRenderer());
        renderers.Register(CreateDetectors.ObserverType, dispatcher => new DetectorRenderer());
        renderers.Register(CreateDetectors.ThresholdType, dispatcher => new DetectorRenderer());
        renderers.Register(CreateDisplayLinks.LinkType, dispatcher => new DisplayLinkRenderer());
        renderers.Register(CreateControllers.LecternType, dispatcher => new LecternControllerRenderer());
    }
}
