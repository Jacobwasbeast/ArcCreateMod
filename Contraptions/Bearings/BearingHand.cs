using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Bearings;

internal sealed class BearingHand
{
    private const float FullTurn = 360.0f;
    private const float CatchUp = 3.0f;

    private readonly string _angleTag;
    private float _angleError;

    internal BearingHand(string angleTag)
    {
        _angleTag = angleTag;
    }

    internal ControlledContraptionEntity Moved { get; private set; }
    internal float Angle { get; set; }

    internal float GetAngle(float target, float fastest, float partialTicks)
    {
        return Moved == null || Moved.IsStalled ? Angle : Angle + GetStep(target, fastest) * partialTicks;
    }

    internal void Turn(float target, float fastest)
    {
        if (Moved is not { IsStalled: true })
            Angle = (Angle + GetStep(target, fastest)) % FullTurn;
        ApplyAngle();
    }

    internal void Settle() => _angleError /= 2.0f;

    internal void Assemble(Level level, BlockPos bearing, ClockworkContraption contraption)
    {
        StructureMover.Take(level, contraption);
        var entity = new ControlledContraptionEntity(level, bearing, contraption);
        Attach(entity, contraption);
        level.AddEntity(entity);
        Angle = 0.0f;
    }

    internal void Attach(ControlledContraptionEntity entity, ClockworkContraption contraption)
    {
        Moved = entity;
        entity.Axis = contraption.Facing.Axis;
        entity.SetPos(contraption.Anchor.X, contraption.Anchor.Y, contraption.Anchor.Z);
    }

    internal void Disassemble()
    {
        Angle = 0.0f;
        ApplyAngle();
        Moved?.Contraption.StopActors();
        Moved?.Disassemble();
        Moved = null;
    }

    internal void Load(CompoundTag tag) => Angle = tag.GetFloat(_angleTag);

    internal void Save(CompoundTag tag) => tag.PutFloat(_angleTag, Angle);

    internal void Follow(CompoundTag tag, bool isRunning)
    {
        float angle = tag.GetFloat(_angleTag);
        if (isRunning && Moved != null)
        {
            _angleError = Angles.Shortest(Angle, angle);
            return;
        }

        Angle = angle;
        if (!isRunning)
            Moved = null;
    }

    private float GetStep(float target, float fastest)
    {
        float step = 0.0f;
        if (fastest != 0.0f)
            step = System.Math.Clamp(Angles.Shortest(Angle, target), -fastest, fastest);
        return step + _angleError / CatchUp;
    }

    private void ApplyAngle()
    {
        if (Moved != null)
            Moved.Angle = Angle;
    }
}
