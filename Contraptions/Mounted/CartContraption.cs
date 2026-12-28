using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Mounted;

internal sealed class CartContraption : Contraption
{
    internal const string Id = "mounted";
    private const string TurningTag = "RotationMode";

    internal override string TypeId => Id;

    internal CartTurning Turning { get; private set; }

    internal Minecart FarCart { get; private set; }

    internal static CartContraption Assemble(Level level, BlockPos assembler, CartTurning turning)
    {
        var contraption = new CartContraption { Anchor = assembler, Turning = turning };
        contraption.Search(level, null, new[] { assembler.Above() });
        if (contraption.Blocks.Count == 0)
            return null;
        contraption.FarCart = contraption.FindFarCart(level);
        contraption.AddBlock(level, assembler);
        contraption.WidenBoundsAround(DirectionAxis.Y);
        return contraption;
    }

    internal override bool CanTake(Level level, BlockPos pos, BlockState state)
    {
        return state.GetBlock() is CartAssemblerBlock
            ? FindCartInLine(level, pos) != null
            : base.CanTake(level, pos, state);
    }

    internal override bool KeepsInWorld(Level level, BlockPos pos, BlockState state)
    {
        return state.GetBlock() is CartAssemblerBlock;
    }

    internal override bool MergesIntoWorld(Level level, BlockPos pos, BlockState state)
    {
        return state.GetBlock() is CartAnchorBlock;
    }

    internal override bool Stabilizes(Direction facing, BlockPos local) => true;

    internal override void SaveDetails(CompoundTag tag) => tag.PutByte(TurningTag, (byte)Turning);

    internal override void LoadDetails(CompoundTag tag) => Turning = (CartTurning)tag.GetByte(TurningTag);

    private Minecart FindFarCart(Level level)
    {
        foreach (MovedBlock block in Blocks.Values)
            if (block.State.GetBlock() is CartAnchorBlock && FindCartInLine(level, Anchor + block.Pos) is { } cart)
                return cart;
        return null;
    }

    private Minecart FindCartInLine(Level level, BlockPos pos)
    {
        if (pos.Y != Anchor.Y || pos.X == Anchor.X == (pos.Z == Anchor.Z))
            return null;
        AABB cell = AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0);
        foreach (Entity entity in level.GetEntitiesOfClass(typeof(Minecart), cell))
            return entity is Minecart cart && CartAssemblerBlock.CanAssembleTo(cart) ? cart : null;
        return null;
    }
}
