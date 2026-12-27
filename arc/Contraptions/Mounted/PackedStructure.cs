using System;
using ArcCreate.Contraptions.Riding;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Network.Connection;

namespace ArcCreate.Contraptions.Mounted;

internal static class PackedStructure
{
    private const string PartsTag = "Structure";
    private const string SizeTag = "StructureSize";
    private const string FacingTag = "InitialOrientation";
    private const int Largest = 24000;
    private const int LargestUnpacked = 1 << 22;

    internal static bool Pack(CartContraptionEntity entity, ItemInstance item)
    {
        CompoundTag structure = ContraptionData.Save(entity.Contraption, false);
        structure.Remove(ContraptionSeats.RidersTag);
        byte[] data = NbtIo.Compress(structure);
        if (data.Length > LargestUnpacked)
            return false;
        Compression compression = Compression.GetCompression();
        uint size = 0;
        compression.Compress(null, ref size, data);
        var packed = new byte[size];
        if (compression.Compress(packed, ref size, data) != 0 || size > Largest)
            return false;
        Array.Resize(ref packed, (int)size);
        var tag = new CompoundTag();
        tag.PutByteArray(PartsTag, packed);
        tag.PutInt(SizeTag, data.Length);
        tag.PutByte(FacingTag, (byte)entity.Facing.Data2D);
        item.SetTag(tag);
        return true;
    }

    internal static CartContraption Unpack(ItemInstance item, out Direction facing)
    {
        facing = Direction.North;
        if (item.Tag is not { } tag || !tag.Contains(PartsTag))
            return null;
        int size = tag.GetInt(SizeTag);
        if (size is <= 0 or > LargestUnpacked)
            return null;
        facing = Direction.From2DDataValue(tag.GetByte(FacingTag));
        var data = new byte[size];
        uint unpacked = (uint)size;
        if (Compression.GetCompression().Decompress(data, ref unpacked, tag.GetByteArray(PartsTag)) != 0)
            return null;
        return ContraptionData.Load(NbtIo.Decompress(data), false) as CartContraption;
    }
}
