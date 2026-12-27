using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcCreate.Fluids.Pipes;

internal sealed class ShownStream
{
    internal const string ListName = "Streams";

    private const string SideTag = "Side";
    private const string FluidTag = "Fluid";
    private const string InboundTag = "Inbound";
    private const float Radius = 17.0f / 64.0f * 0.75f;
    private const float Start = 0.5f;
    private const float StartSpread = 0.25f;
    private const float OutwardPace = 0.25f;
    private const float InwardPace = 1.0f / 16.0f;
    private const float Drop = 1.0f / 16.0f;

    private readonly Direction _side;
    private readonly bool _isInbound;
    private readonly int[] _fluid;

    internal ShownStream(CompoundTag tag)
    {
        _side = Direction.From3DDataValue(tag.GetInt(SideTag));
        _isInbound = tag.GetBoolean(InboundTag);
        _fluid = new[] { (int)Block.GetStateId(FluidTags.Load(tag.GetCompound(FluidTag)).Fluid.DefaultBlockState) };
    }

    internal static CompoundTag Save(PipeConnection connection)
    {
        var tag = new CompoundTag();
        tag.PutInt(SideTag, connection.Side.Data3D);
        tag.PutBoolean(InboundTag, connection.Stream.IsInbound);
        tag.Put(FluidTag, FluidTags.Save(connection.Stream.Fluid));
        return tag;
    }

    internal void Tick(Level level, BlockPos pos)
    {
        Random random = level.Random;
        float along = Start + random.NextFloat() * StartSpread;
        float x = _side.StepX == 0 ? Scatter(random) : _side.StepX * along;
        float y = _side.StepY == 0 ? Scatter(random) : _side.StepY * along;
        float z = _side.StepZ == 0 ? Scatter(random) : _side.StepZ * along;
        float paceX = x * OutwardPace;
        float paceY = y * OutwardPace;
        float paceZ = z * OutwardPace;
        if (_isInbound)
        {
            x += paceX;
            y += paceY;
            z += paceZ;
            paceX = (_side.StepX * Start - x) * InwardPace;
            paceY = (_side.StepY * Start - y) * InwardPace;
            paceZ = (_side.StepZ * Start - z) * InwardPace;
        }

        level.AddParticle(CreateMod.FluidDrop, pos.X + 0.5 + x, pos.Y + 0.5 + y - Drop, pos.Z + 0.5 + z, paceX, paceY,
            paceZ, _fluid);
    }

    private static float Scatter(Random random) => (random.NextFloat() - 0.5f) * 2.0f * Radius;
}
