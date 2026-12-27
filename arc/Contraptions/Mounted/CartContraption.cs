using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Mounted;

internal sealed class CartContraption : Contraption
{
    internal const string Id = "mounted";
    private const string TurningTag = "RotationMode";

    internal override string TypeId => Id;

    internal CartTurning Turning { get; private set; }

    internal static CartContraption Assemble(Level level, BlockPos assembler, CartTurning turning)
    {
        var contraption = new CartContraption { Anchor = assembler, Turning = turning };
        contraption.Search(level, null, new[] { assembler.Above() });
        if (contraption.Blocks.Count == 0)
            return null;
        contraption.AddBlock(level, assembler);
        contraption.WidenBoundsAround(DirectionAxis.Y);
        return contraption;
    }

    internal override bool KeepsInWorld(Level level, BlockPos pos, BlockState state)
    {
        return state.GetBlock() is CartAssemblerBlock;
    }

    internal override bool MergesIntoWorld(Level level, BlockPos pos, BlockState state)
    {
        return state.GetBlock() is CartAnchorBlock;
    }

    internal override void SaveDetails(CompoundTag tag) => tag.PutByte(TurningTag, (byte)Turning);

    internal override void LoadDetails(CompoundTag tag) => Turning = (CartTurning)tag.GetByte(TurningTag);
}
