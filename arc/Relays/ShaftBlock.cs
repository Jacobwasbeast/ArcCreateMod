using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Relays;

public class ShaftBlock : AxisKineticBlock
{
    private const double Near = 5.0 / 16.0;
    private const double Far = 11.0 / 16.0;

    private static readonly AABB[] s_shapes =
    {
        AABB.NewPermanent(0.0, Near, Near, 1.0, Far, Far),
        AABB.NewPermanent(Near, 0.0, Near, Far, 1.0, Far),
        AABB.NewPermanent(Near, Near, 0.0, Far, Far, 1.0)
    };

    public ShaftBlock() : base(Material.Stone)
    {
    }

    internal BlockState GetState(DirectionAxis axis) => DefaultBlockState.SetValue(Axis, axis);

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == state.GetValue(Axis);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.RelayType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shapes[(int)state.GetValue(Axis).Id];
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;
}
