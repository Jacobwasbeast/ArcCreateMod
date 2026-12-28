using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels.Generation.Structures.Templates;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Templates;

internal readonly record struct SchematicPlacement(BlockPos Anchor, Rotation Rotation, Mirror Mirror)
{
    private const int QuartersPerTurn = 4;

    internal static SchematicPlacement At(BlockPos corner, BlockPos size, Rotation rotation, Mirror mirror)
    {
        return new SchematicPlacement(
            StructureTemplate.GetZeroPositionWithTransform(corner, mirror, rotation, size.X, size.Z), rotation, mirror);
    }

    internal int Quarters
    {
        get
        {
            int quarters = 0;
            while (Rotation.Values[quarters] != Rotation)
                quarters++;
            return quarters;
        }
    }

    internal BlockPos ApplyOffset(BlockPos offset) => StructureTemplate.Transform(offset, Mirror, Rotation);

    internal BlockPos Apply(BlockPos local) => ApplyOffset(local) + Anchor;

    internal BlockPos Unapply(BlockPos world)
    {
        BlockPos turned = StructureTemplate.Transform(world - Anchor, Mirror.None,
            Rotation.Values[(QuartersPerTurn - Quarters) % QuartersPerTurn]);
        return StructureTemplate.Transform(turned, Mirror, Rotation.None);
    }

    internal Vec3 Apply(Vec3 local)
    {
        Vec3 turned = StructureTemplate.Transform(local, Mirror, Rotation);
        return new Vec3(turned.X + Anchor.X, turned.Y + Anchor.Y, turned.Z + Anchor.Z);
    }

    internal BlockState Apply(BlockState state)
    {
        if (Mirror != Mirror.None)
            state = SwapHinge(state.GetBlock().Mirror(state, Mirror));
        return Rotation == Rotation.None ? state : state.GetBlock().Rotate(state, Rotation);
    }

    private static BlockState SwapHinge(BlockState state)
    {
        if (state.GetBlock() is not DoorBlock door ||
            !door.StoresAllStates && state.GetValue(DoorBlock.Half) == DoorBlock.Lower)
            return state;
        return state.SetValue(DoorBlock.Hinge,
            state.GetValue(DoorBlock.Hinge) == DoorBlock.Left ? DoorBlock.Right : DoorBlock.Left);
    }

    internal Direction Apply(Direction side)
    {
        BlockPos step = ApplyOffset(BlockPos.Zero.Relative(side));
        foreach (Direction direction in Direction.Values)
            if (BlockPos.Zero.Relative(direction) == step)
                return direction;
        return side;
    }

    internal SchematicPlacement Move(Direction side, int distance)
    {
        return this with { Anchor = Anchor.Relative(side, distance) };
    }

    internal SchematicPlacement Turn(BlockPos size, int quarters)
    {
        BoundingBox bounds = GetBounds(size);
        int shift = (quarters & 1) == 0 ? 0 : (bounds.GetXSpan() - bounds.GetZSpan()) / 2;
        return At(new BlockPos(bounds.X0 + shift, bounds.Y0, bounds.Z0 - shift), size,
            Rotation.Values[Quarters + quarters & QuartersPerTurn - 1], Mirror);
    }

    internal SchematicPlacement Flip(BlockPos size, DirectionAxis axis)
    {
        bool isAcross = axis == DirectionAxis.X == ((Quarters & 1) == 0);
        Mirror added = isAcross ? Mirror.FrontBack : Mirror.LeftRight;
        BoundingBox bounds = GetBounds(size);
        var corner = new BlockPos(bounds.X0, bounds.Y0, bounds.Z0);
        if (Mirror == Mirror.None)
            return At(corner, size, Rotation, added);
        Rotation rotation = Mirror == added
            ? Rotation
            : Rotation.Values[Quarters + QuartersPerTurn / 2 & QuartersPerTurn - 1];
        return At(corner, size, rotation, Mirror.None);
    }

    internal BoundingBox GetBounds(BlockPos size)
    {
        BlockPos from = Apply(BlockPos.Zero);
        BlockPos to = Apply(new BlockPos(size.X - 1, size.Y - 1, size.Z - 1));
        return BoundingBox.CreateProper(from.X, from.Y, from.Z, to.X, to.Y, to.Z);
    }

    internal void TurnStep(CompoundTag tag, string name)
    {
        Vector3d step = CurveData.ReadVector(tag, name);
        Vector3d turned = Turn(step) - Turn(new Vector3d(0.0, 0.0, 0.0));
        tag.Put(name, CurveData.Write(turned));
    }

    internal void TurnPoint(CompoundTag tag, string name)
    {
        tag.Put(name, CurveData.Write(Turn(CurveData.ReadVector(tag, name))));
    }

    internal void TurnPacked(CompoundTag tag, string name)
    {
        tag.PutLong(name, ApplyOffset(BlockPos.DecompressBlockPos(tag.GetLong(name))).CompressBlockPos());
    }

    internal void TurnNamed(CompoundTag offset, string x, string y, string z)
    {
        BlockPos turned = ApplyOffset(new BlockPos(offset.GetInt(x), offset.GetInt(y), offset.GetInt(z)));
        offset.PutInt(x, turned.X);
        offset.PutInt(y, turned.Y);
        offset.PutInt(z, turned.Z);
    }

    private Vector3d Turn(Vector3d point)
    {
        Vec3 turned = StructureTemplate.Transform(new Vec3(point.X, point.Y, point.Z), Mirror, Rotation);
        return new Vector3d(turned.X, turned.Y, turned.Z);
    }
}
