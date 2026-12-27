using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Nbt;

namespace ArcCreate.Carts;

internal sealed class CartHold
{
    private const string StalledTag = "Stalled";
    private const string WaitingTag = "Waiting";
    private const string MotionXTag = "MotionX";
    private const string MotionYTag = "MotionY";
    private const string MotionZTag = "MotionZ";
    private const string YawTag = "Yaw";
    private const string PitchTag = "Pitch";

    private readonly double _motionX;
    private readonly double _motionY;
    private readonly double _motionZ;
    private readonly float _yaw;
    private readonly float _pitch;

    internal CartHold(Minecart cart)
    {
        _motionX = cart.Xd;
        _motionY = cart.Yd;
        _motionZ = cart.Zd;
        _yaw = cart.YRot;
        _pitch = cart.XRot;
    }

    private CartHold(CompoundTag tag)
    {
        IsStalled = tag.GetBoolean(StalledTag);
        IsWaiting = tag.GetBoolean(WaitingTag);
        _motionX = tag.GetDouble(MotionXTag);
        _motionY = tag.GetDouble(MotionYTag);
        _motionZ = tag.GetDouble(MotionZTag);
        _yaw = tag.GetFloat(YawTag);
        _pitch = tag.GetFloat(PitchTag);
    }

    internal bool IsStalled { get; set; }
    internal bool IsWaiting { get; set; }

    internal static CartHold Load(CompoundTag tag) => new(tag);

    internal void Save(CompoundTag tag)
    {
        tag.PutBoolean(StalledTag, IsStalled);
        tag.PutBoolean(WaitingTag, IsWaiting);
        tag.PutDouble(MotionXTag, _motionX);
        tag.PutDouble(MotionYTag, _motionY);
        tag.PutDouble(MotionZTag, _motionZ);
        tag.PutFloat(YawTag, _yaw);
        tag.PutFloat(PitchTag, _pitch);
    }

    internal void Keep(Minecart cart)
    {
        cart.Xd = 0.0;
        cart.Yd = 0.0;
        cart.Zd = 0.0;
        cart.YRot = _yaw;
        cart.XRot = _pitch;
    }

    internal void Release(Minecart cart)
    {
        cart.Xd = _motionX;
        cart.Yd = _motionY;
        cart.Zd = _motionZ;
    }
}
