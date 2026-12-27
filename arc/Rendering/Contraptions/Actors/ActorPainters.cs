namespace ArcCreate.Rendering.Contraptions.Actors;

internal static class ActorPainters
{
    internal static void Register()
    {
        ActorPainter.Register(CreateMachines.Drill, new DrillPainter());
        ActorPainter.Register(CreateMachines.Saw, new SawPainter());
        ActorPainter.Register(CreateMachines.Deployer, new DeployerPainter());
        ActorPainter.Register(CreateActors.Harvester, new HarvesterPainter());
        ActorPainter.Register(CreateActors.Roller, new RollerPainter());
    }
}
