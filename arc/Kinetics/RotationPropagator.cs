using System.Collections.Generic;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

internal static class RotationPropagator
{
    private const int MaxFlicker = 128;
    private const float CycleTolerance = 1.0f / 65536.0f;
    private const float SameSpeed = 1.0e-4f;

    internal static void Connect(KineticBlockEntity start)
    {
        var steps = new Stack<PropagationStep>();
        steps.Push(new PropagationStep(start));
        while (steps.Count > 0)
        {
            PropagationStep step = steps.Peek();
            KineticBlockEntity neighbour = step.Entity.IsRemoved() ? null : step.Next();
            if (neighbour == null)
                steps.Pop();
            else
                Meet(step.Entity, neighbour, steps);
        }
    }

    internal static void Disconnect(KineticBlockEntity removed, BlockState state)
    {
        if (removed.TheoreticalSpeed == 0.0f)
            return;
        foreach (KineticBlockEntity neighbour in FindAround(removed, state))
        {
            if (neighbour.Source == removed.Pos)
                LoseSource(neighbour);
        }
    }

    internal static List<KineticBlockEntity> FindConnected(KineticBlockEntity entity)
    {
        List<KineticBlockEntity> found = FindAround(entity, entity.GetState());
        found.RemoveAll(other => !entity.Regulates(other) && !other.Regulates(entity) &&
                                 GearRatios.Between(entity, other) == 0.0f &&
                                 GearRatios.Between(other, entity) == 0.0f);
        return found;
    }

    private static float Convey(KineticBlockEntity from, KineticBlockEntity to)
    {
        if (to.Regulates(from))
            return to.GetRegulatedSpeed(from, false);
        return from.Regulates(to)
            ? from.GetRegulatedSpeed(to, true)
            : from.TheoreticalSpeed * GearRatios.Between(from, to);
    }

    private static void Meet(KineticBlockEntity current, KineticBlockEntity neighbour, Stack<PropagationStep> steps)
    {
        float given = Convey(current, neighbour);
        float received = Convey(neighbour, current);
        float neighbourSpeed = neighbour.TheoreticalSpeed;
        if (given == 0.0f && received == 0.0f)
            return;
        bool opposed = given * neighbourSpeed < 0.0f;
        bool tooFast = System.Math.Abs(given) > KineticSettings.FastestSpeed.Value ||
                       System.Math.Abs(received) > KineticSettings.FastestSpeed.Value;
        if (opposed || tooFast || current.Flicker > MaxFlicker)
        {
            current.Level.DestroyBlock(current.Pos, true);
            return;
        }

        if (System.Math.Abs(received) > System.Math.Abs(current.TheoreticalSpeed))
        {
            current.Drive(neighbour, received);
            steps.Pop();
            steps.Push(new PropagationStep(current));
            return;
        }

        if (System.Math.Abs(given) >= System.Math.Abs(neighbourSpeed))
        {
            if (current.Network == null || current.Network == neighbour.Network)
            {
                float allowed = System.Math.Abs(neighbourSpeed) * (1.0f + CycleTolerance);
                if (System.Math.Abs(given) > allowed)
                    current.Level.DestroyBlock(current.Pos, true);
                return;
            }

            if (current.Source == neighbour.Pos)
                current.RemoveSource();
        }
        else if (System.Math.Abs(neighbourSpeed - given) <= SameSpeed)
        {
            return;
        }

        neighbour.Drive(current, given);
        steps.Push(new PropagationStep(neighbour));
    }

    private static void LoseSource(KineticBlockEntity start)
    {
        BlockPos? missing = start.Source;
        var candidates = new List<KineticBlockEntity>();
        var frontier = new Queue<KineticBlockEntity>();
        frontier.Enqueue(start);
        while (frontier.Count > 0)
        {
            KineticBlockEntity current = frontier.Dequeue();
            List<KineticBlockEntity> neighbours = FindConnected(current);
            current.RemoveSource();
            foreach (KineticBlockEntity neighbour in neighbours)
            {
                if (neighbour.Pos == missing || !neighbour.Source.HasValue)
                    continue;
                if (neighbour.Source != current.Pos)
                {
                    candidates.Add(neighbour);
                    continue;
                }

                if (neighbour.IsGenerating)
                    candidates.Add(neighbour);
                frontier.Enqueue(neighbour);
            }
        }

        foreach (KineticBlockEntity candidate in candidates)
        {
            if (!candidate.Source.HasValue && !candidate.IsGenerating)
                continue;
            Connect(candidate);
            return;
        }
    }

    private static List<KineticBlockEntity> FindAround(KineticBlockEntity entity, BlockState state)
    {
        var found = new List<KineticBlockEntity>();
        Level level = entity.Level;
        if (!level.HasChunkAt(entity.Pos))
            return found;
        foreach (Direction side in Direction.Values)
            AddAt(entity.Pos.Relative(side));
        var far = new List<BlockPos>();
        entity.AddFarNeighbours(far);
        foreach (BlockPos pos in far)
            AddAt(pos);
        if (state.GetBlock() is not KineticBlock block || block.Cog == CogSize.None)
            return found;
        DirectionAxis axis = block.GetRotationAxis(state);
        for (int x = -1; x <= 1; x++)
        for (int y = -1; y <= 1; y++)
        for (int z = -1; z <= 1; z++)
        {
            var offset = new BlockPos(x, y, z);
            if (AxisMath.Distance(offset) == 2 && (block.Cog == CogSize.Large || AxisMath.Along(axis, offset) == 0))
                AddAt(entity.Pos + offset);
        }

        return found;

        void AddAt(BlockPos pos)
        {
            if (!level.HasChunkAt(pos) || level.GetBlockState(pos).GetBlock() is not KineticBlock)
                return;
            BlockEntity other = level.GetBlockEntity(pos);
            if (other is KineticBlockEntity kinetic && !kinetic.IsRemoved())
                found.Add(kinetic);
        }
    }
}
