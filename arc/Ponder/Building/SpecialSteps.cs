using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Elements;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Ponder.Building;

internal sealed class SpecialSteps
{
    private const int ShowTicks = 10;
    private const int HideTicks = 15;

    private readonly SceneBuilder _scene;

    internal SpecialSteps(SceneBuilder scene)
    {
        _scene = scene;
    }

    internal ParrotElement CreateBirb(Vector3d at, ParrotPose pose, int ticks = ShowTicks)
    {
        var parrot = new ParrotElement(at, pose);
        _scene.Add(new ShowModelStep(parrot, ticks));
        return parrot;
    }

    internal ParrotElement HangBirb(Vector3d at, ParrotPose pose)
    {
        var parrot = new HangingParrotElement(at, pose, Named.Item("wrench"));
        _scene.Add(new ShowModelStep(parrot, 0));
        return parrot;
    }

    internal ParrotElement BirbOnTurntable(BlockPos pos)
    {
        return CreateBirb(Points.CenterOf(pos), ParrotPose.SpinOn(pos));
    }

    internal ParrotElement BirbOnSpinnyShaft(BlockPos pos)
    {
        return CreateBirb(Points.TopOf(pos), ParrotPose.SpinOn(pos));
    }

    internal void ChangeBirbPose(ParrotElement parrot, ParrotPose pose) => _scene.Run(_ => parrot.Pose = pose);

    internal void MoveParrot(ParrotElement parrot, Vector3d offset, int ticks) => Move(parrot, offset, ticks);

    internal void RotateParrot(ParrotElement parrot, double x, double y, double z, int ticks)
    {
        Turn(parrot, new Vector3d(x, y, z), ticks);
    }

    internal CartElement CreateCart(Vector3d at, float yaw, MinecartType type)
    {
        var cart = new CartElement(at, yaw, type);
        _scene.Add(new ShowModelStep(cart, ShowTicks));
        return cart;
    }

    internal void MoveCart(CartElement cart, Vector3d offset, int ticks) => Move(cart, offset, ticks);

    internal void RotateCart(CartElement cart, float yaw, int ticks) => Turn(cart, new Vector3d(0.0, yaw, 0.0), ticks);

    internal void HideElement(ModelElement element, Direction towards)
    {
        _scene.Add(new HideElementStep(element, HideTicks, towards));
    }

    internal void MovePointOfInterest(Vector3d at) => _scene.Run(stage => stage.LookAt(at));

    internal void MovePointOfInterest(BlockPos pos) => MovePointOfInterest(Points.CenterOf(pos));

    private void Move(ModelElement element, Vector3d offset, int ticks)
    {
        _scene.Add(new ChangeStep(offset, ticks, () => element.Place.Value, element.MoveTo));
    }

    private void Turn(ModelElement element, Vector3d turn, int ticks)
    {
        _scene.Add(new ChangeStep(turn, ticks, () => element.Turn.Value, element.TurnTo));
    }
}
