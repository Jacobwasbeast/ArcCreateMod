using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Templates;

internal sealed class SchematicEntity
{
    private const string PosTag = "Pos";
    private const string FacingTag = "Facing";
    private const double HangingDepth = 0.46875;
    private const double Nearness = 0.01;

    private static readonly string[] s_ownTags =
    {
        "UUID", "UUIDMost", "UUIDLeast", "Passengers", "Riding", "Leash", "Leashed"
    };

    private readonly Vec3 _position;
    private readonly BlockPos _block;
    private readonly CompoundTag _data;

    internal SchematicEntity(Vec3 position, BlockPos block, CompoundTag data)
    {
        _position = position;
        _block = block;
        _data = data;
        foreach (string tag in s_ownTags)
            _data.Remove(tag);
    }

    internal BlockPos GetBlock(SchematicPlacement placement) => placement.Apply(_block);

    internal Entity Make(Level level, SchematicPlacement placement)
    {
        CompoundTag data = _data.Copy();
        Vec3 at = placement.Apply(_position);
        var pos = new ListTag();
        pos.Add(new DoubleTag(at.X));
        pos.Add(new DoubleTag(at.Y));
        pos.Add(new DoubleTag(at.Z));
        data.Put(PosTag, pos);
        if (data.Contains(FacingTag, Tag.TagByte))
        {
            if (FindFacing() is not { } facing)
                return null;
            data.PutByte(FacingTag, (byte)facing.Data2D);
        }

        Entity entity = EntityIO.NewEntity(data, level);
        if (entity == null)
            return null;
        float yaw = entity.Mirror(placement.Mirror);
        yaw += entity.YRot - entity.Rotate(placement.Rotation);
        entity.MoveTo(at.X, at.Y, at.Z, yaw, entity.XRot);
        return entity;
    }

    internal CompoundTag Write()
    {
        var tag = new CompoundTag();
        var pos = new ListTag();
        pos.Add(new DoubleTag(_position.X));
        pos.Add(new DoubleTag(_position.Y));
        pos.Add(new DoubleTag(_position.Z));
        var block = new ListTag();
        block.Add(new IntTag(_block.X));
        block.Add(new IntTag(_block.Y));
        block.Add(new IntTag(_block.Z));
        tag.Put(SchematicTags.Pos, pos);
        tag.Put(SchematicTags.BlockPos, block);
        tag.Put(SchematicTags.Data, _data);
        return tag;
    }

    private Direction FindFacing()
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            double depth = (_position.X - _block.X - 0.5) * side.StepX + (_position.Z - _block.Z - 0.5) * side.StepZ;
            if (Math.Abs(depth + HangingDepth) < Nearness)
                return side;
        }

        return null;
    }
}
