using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Relays.Encased;

public sealed class EncasedShaftBlock : AxisKineticBlock, IEncased, IStrippable
{
    private readonly ShaftBlock _shaft;

    public EncasedShaftBlock(ShaftBlock shaft) : base(Material.Stone)
    {
        _shaft = shaft;
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == state.GetValue(Axis);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.RelayType.Instantiate();

    public BlockState GetEncased(Level level, BlockPos pos, BlockState bare)
    {
        return DefaultBlockState.SetValue(Axis, bare.GetValue(Axis));
    }

    public bool Strip(Level level, BlockPos pos, BlockState state, Player player, float hitX, float hitY,
        float hitZ)
    {
        Encasings.Strip(level, pos, state, _shaft.GetState(state.GetValue(Axis)));
        return true;
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Item.ByBlock(_shaft);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state) => new(_shaft);
}
