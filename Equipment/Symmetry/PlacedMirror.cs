using System;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Symmetry;

internal readonly record struct PlacedMirror(MirrorKind Kind, int Orientation, BlockPos Pos, bool IsEnabled)
{
    private const string MirrorTag = "Symmetry";
    private const string KindTag = "Type";
    private const string OrientationTag = "Orientation";
    private const string PosTag = "Pos";
    private const string EnabledTag = "Enable";

    internal MirrorAlignment Alignment => Kind.Alignments[Orientation];

    internal static PlacedMirror? Of(ItemInstance wand)
    {
        if (wand.Tag == null || !wand.Tag.Contains(MirrorTag))
            return null;
        CompoundTag tag = wand.Tag.GetCompound(MirrorTag);
        if (MirrorKind.Find(tag.GetString(KindTag)) is not { } kind)
            return null;
        return new PlacedMirror(kind, Clamp(kind, tag.GetInt(OrientationTag)),
            NbtUtils.ReadBlockPos(tag.GetCompound(PosTag)), tag.GetBoolean(EnabledTag));
    }

    internal static int Clamp(MirrorKind kind, int orientation)
    {
        return Math.Clamp(orientation, 0, kind.Alignments.Length - 1);
    }

    internal void Save(ItemInstance wand)
    {
        var tag = new CompoundTag();
        tag.PutString(KindTag, Kind.Id);
        tag.PutInt(OrientationTag, Orientation);
        tag.Put(PosTag, NbtUtils.WriteBlockPos(Pos));
        tag.PutBoolean(EnabledTag, IsEnabled);
        if (wand.Tag == null)
            wand.SetTag(new CompoundTag());
        wand.Tag.Put(MirrorTag, tag);
    }
}
