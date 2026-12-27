using System.Globalization;
using Arc.Api.Networking;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Toolboxes;

internal sealed class Toolbelt
{
    internal const int Slots = 9;

    private const string PosTag = "Pos";
    private const string SlotTag = "Slot";

    private readonly ToolbeltLink[] _links = new ToolbeltLink[Slots];

    internal bool IsEmpty
    {
        get
        {
            foreach (ToolbeltLink link in _links)
                if (link != null)
                    return false;
            return true;
        }
    }

    internal ToolbeltLink this[int hotbarSlot]
    {
        get => hotbarSlot >= 0 && hotbarSlot < Slots ? _links[hotbarSlot] : null;
        set => _links[hotbarSlot] = value;
    }

    internal static Toolbelt Load(CompoundTag tag)
    {
        var belt = new Toolbelt();
        for (int i = 0; i < Slots; i++)
        {
            string key = GetKey(i);
            if (!tag.Contains(key))
                continue;
            CompoundTag link = tag.GetCompound(key);
            belt._links[i] = new ToolbeltLink(NbtUtils.ReadBlockPos(link.GetCompound(PosTag)), link.GetInt(SlotTag));
        }

        return belt;
    }

    internal static Toolbelt Read(PacketByteBuf buffer)
    {
        var belt = new Toolbelt();
        for (int i = 0; i < Slots; i++)
        {
            int compartment = buffer.ReadVarInt() - 1;
            if (compartment >= 0)
                belt._links[i] = new ToolbeltLink(buffer.ReadBlockPos(), compartment);
        }

        return belt;
    }

    internal void Save(CompoundTag tag)
    {
        for (int i = 0; i < Slots; i++)
        {
            if (_links[i] is not { } link)
                continue;
            var saved = new CompoundTag();
            saved.Put(PosTag, NbtUtils.WriteBlockPos(link.Pos));
            saved.PutInt(SlotTag, link.Compartment);
            tag.Put(GetKey(i), saved);
        }
    }

    internal void Write(PacketByteBuf buffer)
    {
        foreach (ToolbeltLink link in _links)
        {
            buffer.WriteVarInt(link == null ? 0 : link.Compartment + 1);
            if (link != null)
                buffer.WriteBlockPos(link.Pos);
        }
    }

    private static string GetKey(int slot) => slot.ToString(CultureInfo.InvariantCulture);
}
