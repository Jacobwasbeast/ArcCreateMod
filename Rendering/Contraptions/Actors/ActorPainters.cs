using ArcCreate.Contraptions;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal static class ActorPainters
{
    internal static void Register()
    {
        ActorPainter.Register(CreateContraptions.MechanicalBearing, new BearingPainter());
        ActorPainter.Register(CreateActors.Controls, new FloorPainter());
        ActorPainter.Register(CreateMachines.Drill, new DrillPainter());
        ActorPainter.Register(CreateMachines.Saw, new SawPainter());
        ActorPainter.Register(CreateMachines.Deployer, new DeployerPainter());
        ActorPainter.Register(CreateMod.BurnerBlock, new BurnerPainter());
        ActorPainter.Register(CreateActors.Harvester, new HarvesterPainter());
        ActorPainter.Register(CreateActors.Roller, new RollerPainter());
        ActorPainter.Register(CreateActors.ItemInterface, new InterfacePainter(PortableParts.Items));
        ActorPainter.Register(CreateActors.FluidInterface, new InterfacePainter(PortableParts.Fluids));
    }
}
