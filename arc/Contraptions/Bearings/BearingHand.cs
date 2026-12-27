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
    private float _angle;
    private float _angleError;

    internal BearingHand(string angleTag)
    {
        _angleTag = angleTag;
    }

    internal ControlledContraptionEntity Moved { get; private set; }

    internal float GetAngle(float target, float fastest, float partialTicks)
    {
        return Moved == null || Moved.IsStalled ? _angle : _angle + GetStep(target, fastest) * partialTicks;
    }

    internal void Turn(float target, float fastest)
    {
        if (Moved is not { IsStalled: true })
            _angle = (_angle + GetStep(target, fastest)) % FullTurn;
        ApplyAngle();
    }

    internal void Settle() => _angleError /= 2.0f;

    internal void Assemble(Level level, BlockPos bearing, ClockworkContraption contraption)
    {
        StructureMover.Take(level, contraption);
        var entity = new ControlledContraptionEntity(level, bearing, contraption);
        Attach(entity, contraption);
        level.AddEntity(entity);
        _angle = 0.0f;
    }

    internal void Attach(ControlledContraptionEntity entity, ClockworkContraption contraption)
    {
        Moved = entity;
        entity.Axis = contraption.Facing.Axis;
        entity.SetPos(contraption.Anchor.X, contraption.Anchor.Y, contraption.Anchor.Z);
    }

    internal void Disassemble()
    {
        _angle = 0.0f;
        ApplyAngle();
        Moved?.Contraption.StopActors();
        Moved?.Disassemble();
        Moved = null;
    }

    internal void Load(CompoundTag tag) => _angle = tag.GetFloat(_angleTag);

    internal void Save(CompoundTag tag) => tag.PutFloat(_angleTag, _angle);

    internal void Follow(CompoundTag tag, bool isRunning)
    {
        float angle = tag.GetFloat(_angleTag);
        if (isRunning && Moved != null)
        {
            _angleError = Angles.Shortest(_angle, angle);
            return;
        }

        _angle = angle;
        if (!isRunning)
            Moved = null;
    }

    private float GetStep(float target, float fastest)
    {
        float step = 0.0f;
        if (fastest != 0.0f)
            step = System.Math.Clamp(Angles.Shortest(_angle, target), -fastest, fastest);
        return step + _angleError / CatchUp;
    }

    private void ApplyAngle()
    {
        if (Moved != null)
            Moved.Angle = _angle;
    }
}
