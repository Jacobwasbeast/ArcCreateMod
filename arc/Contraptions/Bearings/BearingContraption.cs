using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Bearings;

internal sealed class BearingContraption : Contraption
{
    internal const string Id = "bearing";
    private const string SailsTag = "Sails";
    private const string FacingTag = "Facing";

    private static readonly Tag<Block> s_sails = TagRegistry.Block(new Identifier(CreateMod.Id, "windmill_sails"));

    internal Direction Facing { get; private set; }
    internal int Sails { get; private set; }
    internal override string TypeId => Id;

    internal static BearingContraption Assemble(Level level, BlockPos bearing, Direction facing, int fewestSails)
    {
        var contraption = new BearingContraption { Facing = facing, Anchor = bearing.Relative(facing) };
        contraption.Search(level, null);
        if (contraption.Sails < fewestSails)
            throw new AssemblyException("not_enough_sails", contraption.Sails.ToString(), fewestSails.ToString());
        if (contraption.Blocks.Count == 0)
            return null;
        contraption.WidenBoundsAround(facing.Axis);
        return contraption;
    }

    internal override bool IsAnchor(BlockPos pos) => pos == Anchor.Relative(Facing.GetOpposite());

    internal override bool Stabilizes(Direction facing, BlockPos local)
    {
        return facing.Axis == Facing.Axis && (facing != Facing.GetOpposite() || local != BlockPos.Zero);
    }

    protected override void OnBlockAdded(BlockPos local, BlockState state)
    {
        if (s_sails.Contains(state.GetBlock()))
            Sails++;
    }

    internal override void SaveDetails(CompoundTag tag)
    {
        tag.PutInt(SailsTag, Sails);
        tag.PutByte(FacingTag, (byte)Facing.Data3D);
    }

    internal override void LoadDetails(CompoundTag tag)
    {
        Sails = tag.GetInt(SailsTag);
        Facing = Direction.From3DDataValue(tag.GetByte(FacingTag));
    }
}
