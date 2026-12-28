using ArcCreate.Trains.Graph;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Portals;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Server;
using ConsolesForever.Server.Levels;

namespace ArcCreate.Trains.Portals;

internal static class NetherPortalExits
{
    private const int Overworld = 0;
    private const int Nether = -1;

    internal static PortalExit? Find(Level level, BlockPos portal, Direction facing)
    {
        int from = Railway.GetDimension(level);
        if (from != Overworld && from != Nether ||
            MinecraftServer.Instance.GetLevel(from == Nether ? Overworld : Nether) is not { } other)
            return null;
        BlockPos found = FindPartner(level, other, portal, from == Nether);
        BlockState state = other.GetBlockState(found);
        if (state.GetBlock() != Blocks.NetherPortal)
            return null;
        Direction ahead = facing.Axis == state.GetValue(PortalBlock.Axis) ? facing.GetClockWise() : facing;
        BlockPos exit = found.Relative(ahead);
        Railway.Load(other, exit);
        return new PortalExit(other, exit, ahead.GetOpposite());
    }

    private static BlockPos FindPartner(Level level, ServerLevel other, BlockPos portal, bool isLeavingNether)
    {
        double scale = other.GetLevelData().GetHellScale();
        double x = portal.X + 0.5;
        double z = portal.Z + 0.5;
        var probe = new ItemEntity(level, x, portal.Y, z);
        probe.HandleInsidePortal(portal);
        double farX = isLeavingNether ? x * scale : x / scale;
        double farZ = isLeavingNether ? z * scale : z / scale;
        other.ClampWithinLevelBounds(ref farX, ref farZ, 0.0);
        probe.MoveTo(farX, portal.Y, farZ, 0.0f, 0.0f);
        probe.SetLevel(other);
        var chunks = (ServerChunkCache)other.GetChunkSource();
        bool wasCreating = chunks.CreateOnRequest;
        chunks.CreateOnRequest = true;
        other.GetPortalForcer().Force(probe, 0.0f, portal.X, portal.Z);
        chunks.CreateOnRequest = wasCreating;
        var found = new BlockPos(probe);
        Railway.Load(other, found);
        return found;
    }
}
