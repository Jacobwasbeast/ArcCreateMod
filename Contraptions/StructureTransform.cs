using System;
using Arc.Api.Networking;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions;

public sealed class StructureTransform
{
    private const int QuarterDegrees = 90;
    private const int QuartersPerTurn = 4;

    public StructureTransform(BlockPos offset, DirectionAxis axis, float degrees)
        : this(offset, axis, axis == null ? 0 : -(int)MathF.Round(degrees / QuarterDegrees))
    {
    }

    private StructureTransform(BlockPos offset, DirectionAxis axis, int quarters)
    {
        Offset = offset;
        Axis = axis;
        Quarters = (quarters % QuartersPerTurn + QuartersPerTurn) % QuartersPerTurn;
    }

    public BlockPos Offset { get; }
    public DirectionAxis Axis { get; }
    public int Quarters { get; }
    public bool IsTilted => Quarters != 0 && Axis != DirectionAxis.Y;
    private int Degrees => (QuartersPerTurn - Quarters) * QuarterDegrees;

    public Vector3d Apply(Vector3d local)
    {
        Vector3d turned = Quarters == 0 ? local : local.RotateAroundCentre(Degrees, Axis);
        return turned + Vector3d.CornerOf(Offset);
    }

    public BlockPos Apply(BlockPos local) => Apply(Vector3d.CentreOf(local)).ToBlockPos();

    public BlockPos ApplyOffset(BlockPos offset) => Apply(offset) - Apply(BlockPos.Zero);

    public BlockPos Unapply(BlockPos global)
    {
        Vector3d local = Vector3d.CentreOf(global) - Vector3d.CornerOf(Offset);
        return (Quarters == 0 ? local : local.RotateAroundCentre(-Degrees, Axis)).ToBlockPos();
    }

    public BlockState Apply(BlockState state) => BlockMovement.Of(state).Turn(state, this);

    public Direction Turn(Direction direction)
    {
        for (int i = 0; i < Quarters; i++)
            direction = AxisMath.Turn(direction, Axis);
        return direction;
    }

    internal void Write(PacketByteBuf buf)
    {
        buf.WriteBlockPos(Offset);
        buf.WriteByte(Axis == null ? -1 : (int)Axis.Id);
        buf.WriteByte(Quarters);
    }

    internal static StructureTransform Read(PacketByteBuf buf)
    {
        BlockPos offset = buf.ReadBlockPos();
        int axis = buf.ReadByte();
        return new StructureTransform(offset, axis < 0 ? null : DirectionAxis.Values[axis], buf.ReadByte());
    }
}
