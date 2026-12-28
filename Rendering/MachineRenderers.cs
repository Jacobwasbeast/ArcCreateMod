using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;

namespace ArcCreate.Rendering;

internal static class MachineRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        renderers.Register(CreateMachines.DrillType, dispatcher => new DrillRenderer());
        renderers.Register(CreateMachines.SawType, dispatcher => new SawRenderer());
        renderers.Register(CreateMachines.DeployerType, dispatcher => new DeployerRenderer());
        renderers.Register(CreateMachines.CrafterType, dispatcher => new CrafterRenderer());
        renderers.Register(CreateMachines.ArmType, dispatcher => new ArmRenderer());
        renderers.Register(CreateActors.HarvesterType, dispatcher => new HarvesterRenderer());
        renderers.Register(CreateActors.RollerType, dispatcher => new RollerRenderer());
        renderers.Register(CreateActors.ItemInterfaceType, dispatcher => new InterfaceRenderer(PortableParts.Items));
        renderers.Register(CreateActors.FluidInterfaceType, dispatcher => new InterfaceRenderer(PortableParts.Fluids));
        renderers.Register(CreateActors.ControlsType, dispatcher => new ControlsRenderer());
        ModelLoadingRegistry.Register(ControlsRenderer.Load);
        BlockEntityRenderData.Register(CreateMachines.CrafterType, crafter => crafter.Inputs.LeaderPos);
    }
}
