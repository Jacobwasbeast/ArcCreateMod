using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Rendering.Carts;

internal readonly struct CartPose
{
    private const double AxleReach = 0.3;
    private const double HalfLength = 0.5;
    private const double RadiansToDegrees = 180.0 / Math.PI;
    private const double SlopeToDegrees = 73.0;
    private const float SwingDivisor = 10.0f;

    private CartPose(Vector3d position, Vector3d front, Vector3d back, float yaw, float pitch, float roll)
    {
        Position = position;
        Front = front;
        Back = back;
        Yaw = yaw;
        Pitch = pitch;
        Roll = roll;
    }

    internal Vector3d Position { get; }
    internal Vector3d Front { get; }
    internal Vector3d Back { get; }
    internal float Yaw { get; }
    internal float Pitch { get; }
    internal float Roll { get; }

    internal static Vector3d GetPosition(Minecart cart, float partialTicks)
    {
        return new Vector3d(cart.XOld + (cart.X - cart.XOld) * partialTicks,
            cart.YOld + (cart.Y - cart.YOld) * partialTicks, cart.ZOld + (cart.Z - cart.ZOld) * partialTicks);
    }

    internal static CartPose Of(Minecart cart, float partialTicks)
    {
        Vector3d at = GetPosition(cart, partialTicks);
        float yaw = Angles.Between(cart.YRotO, cart.YRot, partialTicks);
        float pitch = Angles.Between(cart.XRotO, cart.XRot, partialTicks);
        float roll = GetRoll(cart, partialTicks);
        if (Convert(cart.GetPos(at.X, at.Y, at.Z)) is not { } track)
        {
            Vector3d reach = new Vector3d(HalfLength, 0.0, 0.0).Rotate(180.0 - yaw, DirectionAxis.Y);
            return new CartPose(at, at + reach, at - reach, 180.0f - yaw, -pitch, roll);
        }

        Vector3d front = Convert(cart.GetPosOffs(at.X, at.Y, at.Z, AxleReach)) ?? track;
        Vector3d back = Convert(cart.GetPosOffs(at.X, at.Y, at.Z, -AxleReach)) ?? track;
        Vector3d along = (back - front).Normalize();
        if (along != Vector3d.Zero)
        {
            yaw = (float)(Math.Atan2(along.Z, along.X) * RadiansToDegrees);
            pitch = (float)(Math.Atan(along.Y) * SlopeToDegrees);
        }

        return new CartPose(new Vector3d(track.X, (front.Y + back.Y) / 2.0, track.Z), front, back, 180.0f - yaw,
            -pitch, roll);
    }

    private static float GetRoll(Minecart cart, float partialTicks)
    {
        float time = cart.GetHurtTime() - partialTicks;
        float strength = Math.Max(cart.GetDamage() - partialTicks, 0.0f);
        return time > 0.0f ? MathF.Sin(time) * time * strength / SwingDivisor * cart.GetHurtDir() : 0.0f;
    }

    private static Vector3d? Convert(Vec3 point) => point == null ? null : new Vector3d(point.X, point.Y, point.Z);
}
