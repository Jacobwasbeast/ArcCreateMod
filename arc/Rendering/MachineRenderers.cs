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
        BlockEntityRenderData.Register(CreateMachines.CrafterType, crafter => crafter.Inputs.LeaderPos);
    }
}
