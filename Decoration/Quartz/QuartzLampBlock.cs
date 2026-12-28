using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Quartz;

public sealed class QuartzLampBlock : PropertyBlock, IWrenchable
{
    private const int FullSignal = 15;
    private const int Reach = 16;
    private const int PulseDelay = 1;

    public QuartzLampBlock() : base(Material.Glass, Powered, Powering, Activate)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Powered, false).SetValue(Powering, false)
            .SetValue(Activate, false));
    }

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    private static AbstractProperty<bool> Powering { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powering");

    private static AbstractProperty<bool> Activate { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("activate");

    public override int GetLightEmission(BlockState state) => state.GetValue(Powering) ? FullSignal : 0;

    public override bool IsSignalSource(BlockState state) => true;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Powered, level.HasNeighborSignal(pos));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        bool wasPowered = state.GetValue(Powered);
        if (wasPowered == level.HasNeighborSignal(pos))
            return;
        if (wasPowered)
        {
            level.SetBlock(pos, state.SetValue(Powered, false), UpdateClients, false);
            return;
        }

        foreach (BlockPos lamp in FindCluster(level, pos))
        {
            level.SetBlock(lamp, level.GetBlockState(lamp).SetValue(Powering, false), UpdateClients, false);
            level.AddToTickNextTick(lamp, this, PulseDelay);
        }

        level.SetBlock(pos, state.SetValue(Powered, true).SetValue(Powering, true).SetValue(Activate, true),
            UpdateClients, false);
        level.UpdateNeighborsAt(pos, this, false);
        level.AddToTickNextTick(pos, this, PulseDelay);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        bool activates = state.GetValue(Activate);
        if (activates || state.GetValue(Powering))
            level.SetBlock(pos, state.SetValue(Activate, false).SetValue(Powering, activates), UpdateClients, false);
        level.UpdateNeighborsAt(pos, this, false);
    }

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        if (direction == null)
            return 0;
        Block receiver = levelSource.GetBlockState(pos.Relative(direction.GetOpposite())).GetBlock();
        if (receiver == this)
            return 0;
        if (receiver == Blocks.Comparator || receiver == Blocks.PoweredComparator)
            return MeasureColumn(levelSource, pos, direction);
        return state.GetValue(Powering) ? FullSignal : 0;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        level.SetBlock(pos, state.SetValue(Powering, !state.GetValue(Powering)), UpdateAll, false);
        foreach (BlockPos lamp in FindCluster(level, pos))
            level.UpdateNeighborsAt(lamp, this, false);
        return true;
    }

    private int MeasureColumn(LevelSource levelSource, BlockPos pos, Direction direction)
    {
        for (int power = FullSignal; power > 0; power--)
        {
            BlockState state = levelSource.GetBlockState(pos);
            if (state.GetBlock() != this)
                return 0;
            if (state.GetValue(Powering))
                return power;
            pos = pos.Relative(direction);
        }

        return 0;
    }

    private List<BlockPos> FindCluster(Level level, BlockPos start)
    {
        var lamps = new List<BlockPos>();
        var frontier = new Queue<BlockPos>();
        var visited = new HashSet<BlockPos> { start };
        frontier.Enqueue(start);
        while (frontier.Count > 0)
        {
            BlockPos pos = frontier.Dequeue();
            foreach (Direction direction in Direction.Values)
            {
                BlockPos beside = pos.Relative(direction);
                if (AxisMath.Distance(beside.Subtract(start)) > Reach || !visited.Add(beside) ||
                    level.GetBlockState(beside).GetBlock() != this)
                    continue;
                lamps.Add(beside);
                frontier.Enqueue(beside);
            }
        }

        return lamps;
    }
}
