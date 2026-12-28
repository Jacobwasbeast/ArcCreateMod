using System.Collections.Generic;
using Arc.Api.Networking;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Gauges;

internal readonly record struct GaugePlace(BlockPos Pos, int Slot)
{
    private const string PosTag = "Pos";
    private const string SlotTag = "Slot";
    private const int CompoundTagType = 10;

    internal static GaugePlace Load(CompoundTag tag)
    {
        return new GaugePlace(BlockPos.DecompressBlockPos(tag.GetLong(PosTag)), GaugeSlots.Keep(tag.GetInt(SlotTag)));
    }

    internal static GaugePlace Read(PacketByteBuf buffer)
    {
        return new GaugePlace(buffer.ReadBlockPos(), GaugeSlots.Keep(buffer.ReadVarInt()));
    }

    internal static ListTag SaveAll(List<GaugePlace> places)
    {
        var list = new ListTag();
        foreach (GaugePlace place in places)
            list.Add(place.Save(new CompoundTag()));
        return list;
    }

    internal static void LoadAll(CompoundTag tag, string name, List<GaugePlace> places)
    {
        places.Clear();
        ListTag list = tag.GetList(name, CompoundTagType);
        for (int i = 0; i < list.Size(); i++)
            places.Add(Load(list.GetCompound(i)));
    }

    internal CompoundTag Save(CompoundTag tag)
    {
        tag.PutLong(PosTag, Pos.CompressBlockPos());
        tag.PutInt(SlotTag, Slot);
        return tag;
    }

    internal PacketByteBuf Write(PacketByteBuf buffer) => buffer.WriteBlockPos(Pos).WriteVarInt(Slot);
}
