using ArcCreate.Contraptions.Linear;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Pulleys;

internal class PulleyContraption : TranslatingContraption
{
    internal const string Id = "pulley";
    private const string StartTag = "InitialOffset";

    internal int StartLength { get; private set; }
    internal override string TypeId => Id;
    internal override BlockPos Origin => Anchor.Below(StartLength);

    internal static PulleyContraption Assemble(Level level, BlockPos pulley, int length)
    {
        var contraption = new PulleyContraption();
        contraption.Gather(level, pulley, length);
        return contraption;
    }

    protected void Gather(Level level, BlockPos pulley, int length)
    {
        Anchor = pulley.Below();
        StartLength = length;
        Search(level, null);
    }

    internal override bool IsAnchor(BlockPos pos)
    {
        return pos.X == Anchor.X && pos.Z == Anchor.Z && pos.Y > Origin.Y && pos.Y <= Anchor.Y + 1;
    }

    internal override bool PassesInto(BlockPos local, BlockState state, Direction towards)
    {
        return towards == Direction.UP && local == BlockPos.Zero && state.GetBlock() is RopeBlock { IsEnd: true };
    }

    internal override void SaveDetails(CompoundTag tag) => tag.PutInt(StartTag, StartLength);

    internal override void LoadDetails(CompoundTag tag) => StartLength = tag.GetInt(StartTag);
}
