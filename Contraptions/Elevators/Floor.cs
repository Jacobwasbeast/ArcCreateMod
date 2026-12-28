using Arc.Api.Networking;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Elevators;

internal readonly record struct Floor(int Y, string ShortName, string LongName)
{
    internal const int LongestShortName = 4;
    internal const int LongestLongName = 30;
    private const string YTag = "Y";
    private const string ShortTag = "Short";
    private const string LongTag = "Long";

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutInt(YTag, Y);
        tag.PutString(ShortTag, ShortName);
        tag.PutString(LongTag, LongName);
        return tag;
    }

    internal static Floor Load(CompoundTag tag)
    {
        return new Floor(tag.GetInt(YTag), tag.GetString(ShortTag), tag.GetString(LongTag));
    }

    internal void Write(PacketByteBuf buf)
    {
        buf.WriteVarInt(Y);
        buf.WriteString(ShortName);
        buf.WriteString(LongName);
    }

    internal static Floor Read(PacketByteBuf buf) => new(buf.ReadVarInt(), buf.ReadString(), buf.ReadString());
}
