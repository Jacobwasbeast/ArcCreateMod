using System;
using Arc.Api.Transfer;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Fluids.Pipes;

internal sealed class ShownStream
{
    internal const string ListName = "Streams";

    private const string SideTag = "Side";
    private const string FluidTag = "Fluid";
    private const string InboundTag = "Inbound";
    private const string ProgressTag = "Progress";
    private const string PaceTag = "Pace";
    private const string SpillsTag = "Spills";
    private const float Radius = 17.0f / 64.0f * 0.75f;
    private const float Start = 0.5f;
    private const float StartSpread = 0.25f;
    private const float OutwardPace = 0.25f;
    private const float InwardPace = 1.0f / 16.0f;
    private const float Drop = 1.0f / 16.0f;

    private readonly FluidDrops _drops;
    private readonly bool _spills;
    private readonly float _pace;
    private float _progress;
    private float _lastProgress;

    internal ShownStream(CompoundTag tag)
    {
        Side = Direction.From3DDataValue(tag.GetInt(SideTag));
        IsInbound = tag.GetBoolean(InboundTag);
        Fluid = FluidTags.Load(tag.GetCompound(FluidTag));
        _drops = new FluidDrops(Fluid);
        _spills = tag.GetBoolean(SpillsTag);
        _pace = tag.GetFloat(PaceTag);
        _progress = _lastProgress = tag.GetFloat(ProgressTag);
    }

    internal Direction Side { get; }
    internal bool IsInbound { get; }
    internal FluidVariant Fluid { get; }
    internal bool IsComplete => _progress >= 1.0f;

    internal float GetProgress(float partialTicks) => _lastProgress + (_progress - _lastProgress) * partialTicks;

    internal static CompoundTag Save(PipeConnection connection)
    {
        var tag = new CompoundTag();
        tag.PutInt(SideTag, connection.Side.Data3D);
        tag.PutBoolean(InboundTag, connection.Stream.IsInbound);
        tag.Put(FluidTag, FluidTags.Save(connection.Stream.Fluid));
        tag.PutFloat(ProgressTag, connection.Stream.Progress);
        tag.PutFloat(PaceTag, connection.Stream.Pace);
        tag.PutBoolean(SpillsTag, connection.IsSpilling);
        return tag;
    }

    internal void Tick(Level level, BlockPos pos)
    {
        _lastProgress = _progress;
        _progress = Math.Min(_progress + _pace, 1.0f);
        if (_spills)
            Drip(level, pos);
    }

    private void Drip(Level level, BlockPos pos)
    {
        Random random = level.Random;
        float along = Start + random.NextFloat() * StartSpread;
        float x = Side.StepX == 0 ? Scatter(random) : Side.StepX * along;
        float y = Side.StepY == 0 ? Scatter(random) : Side.StepY * along;
        float z = Side.StepZ == 0 ? Scatter(random) : Side.StepZ * along;
        float paceX = x * OutwardPace;
        float paceY = y * OutwardPace;
        float paceZ = z * OutwardPace;
        if (IsInbound)
        {
            x += paceX;
            y += paceY;
            z += paceZ;
            paceX = (Side.StepX * Start - x) * InwardPace;
            paceY = (Side.StepY * Start - y) * InwardPace;
            paceZ = (Side.StepZ * Start - z) * InwardPace;
        }

        _drops.Add(level, new Vec3(pos.X + 0.5 + x, pos.Y + 0.5 + y - Drop, pos.Z + 0.5 + z), paceX, paceY, paceZ);
    }

    private static float Scatter(Random random) => (random.NextFloat() - 0.5f) * 2.0f * Radius;
}
