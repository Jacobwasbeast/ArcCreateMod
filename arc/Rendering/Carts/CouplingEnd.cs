using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Rendering.Carts;

internal readonly struct CouplingEnd
{
    private const double Height = 0.5;
    private const float Reach = 13.0f / 16.0f;

    private readonly CartPose _pose;
    private readonly Vector3d _position;
    private readonly bool _isBehind;

    internal CouplingEnd(Minecart cart, Vector3d middle, float partialTicks)
    {
        _pose = CartPose.Of(cart, partialTicks);
        _position = _pose.Position + new Vector3d(0.0, Height, 0.0);
        _isBehind = (_pose.Front - middle).LengthSquared > (_pose.Back - middle).LengthSquared;
        Point = new Vector3d(_isBehind ? -Reach : Reach, 0.0, 0.0).Rotate(_pose.Roll, DirectionAxis.X)
            .Rotate(_pose.Pitch, DirectionAxis.Z).Rotate(_pose.Yaw, DirectionAxis.Y) + _position;
    }

    internal Vector3d Point { get; }

    internal void Draw(Vector3d camera, float connectorYaw)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)(_position.X - camera.X), (float)(_position.Y - camera.Y),
            (float)(_position.Z - camera.Z));
        GlStateManager.Rotatef(_pose.Yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(_pose.Pitch, 0.0f, 0.0f, 1.0f);
        GlStateManager.Rotatef(_pose.Roll, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(_isBehind ? -Reach : Reach, 0.0f, 0.0f);
        GlStateManager.Rotatef(_isBehind ? 180.0f : 0.0f, 0.0f, 1.0f, 0.0f);
        CouplingParts.Attachment.DrawCentred();
        GlStateManager.Rotatef(connectorYaw - _pose.Yaw, 0.0f, 1.0f, 0.0f);
        CouplingParts.Ring.DrawCentred();
        GlStateManager.PopMatrix();
    }
}
