using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using ArcCreate.Packages;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Networks;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Gauges;

internal sealed class GaugeSettings
{
    internal const int MostInputs = 9;
    internal const int HighestTarget = 100;
    internal const int Never = -1;
    internal const int LongestWait = 31;
    private const string AddressTag = "RecipeAddress";
    private const string OutputTag = "RecipeOutput";
    private const string ExpiryTag = "PromiseClearingInterval";
    private const string TargetTag = "FilterAmount";
    private const string UpToTag = "UpTo";
    private const string PatternTag = "Craft";
    private const int TicksPerSecond = 20;
    private const int SecondsPerMinute = 60;
    private const int ShortestSeconds = 30;

    internal string Address { get; set; } = "";
    internal int Output { get; set; } = 1;
    internal int Expiry { get; set; } = Never;
    internal int Target { get; set; }
    internal bool IsByStack { get; set; }
    internal IReadOnlyList<CountedItem> Pattern { get; set; } = Array.Empty<CountedItem>();

    internal int ExpiryTicks => Expiry == Never ? PromiseQueue.Forever
        : TicksPerSecond * (Expiry == 0 ? ShortestSeconds : Expiry * SecondsPerMinute);

    internal static GaugeSettings Load(CompoundTag tag)
    {
        return new GaugeSettings
        {
            Address = tag.GetString(AddressTag), Output = tag.GetInt(OutputTag), Expiry = tag.GetInt(ExpiryTag),
            Target = tag.GetInt(TargetTag), IsByStack = !tag.GetBoolean(UpToTag),
            Pattern = CountedItem.LoadAll(tag, PatternTag)
        };
    }

    internal static GaugeSettings Read(PacketByteBuf buffer)
    {
        return new GaugeSettings
        {
            Address = buffer.ReadString(PackageAddress.Longest), Output = buffer.ReadVarInt(),
            Expiry = Math.Clamp(buffer.ReadInt(), Never, LongestWait),
            Target = Math.Clamp(buffer.ReadVarInt(), 0, HighestTarget), IsByStack = buffer.ReadBoolean(),
            Pattern = CountedItem.ReadAll(buffer, MostInputs)
        };
    }

    internal GaugeSettings Copy() => (GaugeSettings)MemberwiseClone();

    internal void Save(CompoundTag tag)
    {
        tag.PutString(AddressTag, Address);
        tag.PutInt(OutputTag, Output);
        tag.PutInt(ExpiryTag, Expiry);
        tag.PutInt(TargetTag, Target);
        tag.PutBoolean(UpToTag, !IsByStack);
        if (Pattern.Count > 0)
            tag.Put(PatternTag, CountedItem.SaveAll(Pattern));
    }

    internal void Write(PacketByteBuf buffer)
    {
        buffer.WriteString(Address).WriteVarInt(Output).WriteInt(Expiry).WriteVarInt(Target).WriteBoolean(IsByStack);
        CountedItem.WriteAll(buffer, Pattern);
    }
}
