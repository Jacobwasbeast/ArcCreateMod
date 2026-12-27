using Arc.Api.Networking;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.Detectors;

internal readonly record struct ThresholdSettings(int OnAbove, int OffBelow, bool IsInverted, bool InStacks)
{
    private const string OnTag = "OnAboveAmount";
    private const string OffTag = "OffBelowAmount";
    private const string InvertedTag = "Inverted";
    private const string StacksTag = "InStacks";

    internal static ThresholdSettings Load(CompoundTag tag)
    {
        return new ThresholdSettings(tag.GetInt(OnTag), tag.GetInt(OffTag), tag.GetBoolean(InvertedTag),
            tag.GetBoolean(StacksTag));
    }

    internal static ThresholdSettings Read(PacketByteBuf buf)
    {
        return new ThresholdSettings(buf.ReadInt(), buf.ReadInt(), buf.ReadBoolean(), buf.ReadBoolean());
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutInt(OnTag, OnAbove);
        tag.PutInt(OffTag, OffBelow);
        tag.PutBoolean(InvertedTag, IsInverted);
        tag.PutBoolean(StacksTag, InStacks);
    }

    internal PacketByteBuf Write(PacketByteBuf buf)
    {
        return buf.WriteInt(OnAbove).WriteInt(OffBelow).WriteBoolean(IsInverted).WriteBoolean(InStacks);
    }
}
