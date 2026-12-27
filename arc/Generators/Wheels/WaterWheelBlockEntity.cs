using ArcCreate.Advancements;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Generators.Wheels;

public class WaterWheelBlockEntity : GeneratorBlockEntity
{
    private const string FlowTag = "FlowScore";
    private const string WoodTag = "Material";
    private const float WheelSpeed = 8.0f;
    private const int FlowCheckInterval = 60;
    private int _flow;
    private int _untilFlowCheck;

    internal WheelWood Wood { get; private set; } = WheelWood.Spruce;

    public override ulong GetType() => CreateMod.WaterWheelType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new WaterWheelBlockEntity();
        Clone(copy);
        return copy;
    }

    protected virtual int Size => 1;

    protected override float GeneratedSpeed => System.Math.Sign(_flow) * WheelSpeed / Size;

    internal void MarkFlowChanged() => _untilFlowCheck = 0;

    internal bool TryCover(WheelWood wood)
    {
        if (wood == Wood)
            return false;
        if (Level.IsClientSide)
            return true;
        Wood = wood;
        MarkUnsaved();
        RequestSync();
        Level.LevelEvent(LevelEvent.ParticlesDestroyBlock, Pos, Block.GetStateId(wood.Planks.DefaultBlockState));
        return true;
    }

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
        if (GetState().GetBlock() is not KineticBlock wheel)
            return 0;
        DirectionAxis axis = wheel.GetRotationAxis(GetState());
        int flow = 0;
        bool touchesLava = false;
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis == axis)
                continue;
            Direction along = AxisMath.Turn(side, axis);
            for (int shift = 1 - Size; shift < Size; shift++)
            {
                BlockPos offset = BlockPos.Zero.Relative(side, Size).Relative(along, shift);
                if (!Level.HasChunkAt(Pos + offset))
                    continue;
                flow += FluidPush.Around(Level, Pos, axis, offset);
                touchesLava |= Level.GetBlockState(Pos + offset).GetMaterial() == Material.Lava;
            }
        }

        if (flow != 0)
            (touchesLava ? AndesiteAdvancements.LavaWheel : AndesiteAdvancements.WaterWheel).AwardTo(this);
        return flow;
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        LoadWood(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        SaveWood(tag);
        return base.ToClientTag(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _flow = tag.GetInt(FlowTag);
        LoadWood(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(FlowTag, _flow);
        SaveWood(tag);
        return tag;
    }

    private void LoadWood(CompoundTag tag)
    {
        if (tag.Contains(WoodTag))
            Wood = WheelWood.Find(NbtUtils.ReadBlockState(tag.GetCompound(WoodTag)).GetBlock()) ?? WheelWood.Spruce;
    }

    private void SaveWood(CompoundTag tag)
    {
        tag.Put(WoodTag, NbtUtils.WriteBlockState(Wood.Planks.DefaultBlockState));
    }
}
