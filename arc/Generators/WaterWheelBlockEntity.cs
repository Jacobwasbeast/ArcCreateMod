using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Generators;

public sealed class WaterWheelBlockEntity : GeneratorBlockEntity
{
    private const string FlowTag = "FlowScore";
    private const float WheelSpeed = 8.0f;
    private const int FlowCheckInterval = 60;
    private int _flow;
    private int _untilFlowCheck;

    public override ulong GetType() => CreateMod.WaterWheelType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new WaterWheelBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override float GeneratedSpeed => System.Math.Sign(_flow) * WheelSpeed;

    internal void MarkFlowChanged() => _untilFlowCheck = 0;

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved() || _untilFlowCheck-- > 0)
            return;
        _untilFlowCheck = FlowCheckInterval;
        int flow = MeasureFlow();
        if (flow == _flow)
            return;
        _flow = flow;
        UpdateGeneratedSpeed();
    }

    private int MeasureFlow()
    {
        if (GetState().GetBlock() is not WaterWheelBlock wheel)
            return 0;
        DirectionAxis axis = wheel.GetRotationAxis(GetState());
        int flow = 0;
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis != axis && Level.HasChunkAt(Pos.Relative(side)))
                flow += FluidPush.Around(Level, Pos.Relative(side), axis, side);
        }

        return flow;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _flow = tag.GetInt(FlowTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(FlowTag, _flow);
        return tag;
    }
}
