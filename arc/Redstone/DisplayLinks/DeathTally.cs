using System.Collections.Generic;
using Arc.Api.Attachments;
using Arc.Api.Util;
using ArcCreate.Redstone.DisplayLinks.Sources;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcCreate.Redstone.DisplayLinks;

internal sealed class DeathTally
{
    private const int Overworld = 0;

    private static AttachmentType<DeathTally> s_type;

    private readonly Dictionary<string, int> _deaths = new();

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<DeathTally>(new Identifier(CreateMod.Id, "deaths"))
            .Persistent((tag, tally) => tally.Save(tag), Load).Register();
    }

    internal static void Count(ServerPlayer player)
    {
        DeathTally tally = Of(player.Level);
        string name = player.GetName();
        tally._deaths[name] = tally._deaths.GetValueOrDefault(name) + 1;
    }

    internal static DeathTally Of(Level level)
    {
        Level overworld = ((ServerLevel)level).Server.GetLevel(Overworld);
        DeathTally tally = overworld.Attachments().Get(s_type);
        if (tally == null)
        {
            tally = new DeathTally();
            overworld.Attachments().Set(s_type, tally);
        }

        return tally;
    }

    internal void List(Level level, List<ListEntry> entries)
    {
        foreach (ServerPlayer player in ((ServerLevel)level).Server.Players.Players)
            _deaths.TryAdd(player.GetName(), 0);
        foreach (KeyValuePair<string, int> deaths in _deaths)
            entries.Add(new ListEntry(deaths.Value, deaths.Key));
    }

    private static DeathTally Load(CompoundTag tag)
    {
        var tally = new DeathTally();
        foreach (string name in tag.GetAllKeys())
            tally._deaths[name] = tag.GetInt(name);
        return tally;
    }

    private void Save(CompoundTag tag)
    {
        foreach (KeyValuePair<string, int> deaths in _deaths)
            tag.PutInt(deaths.Key, deaths.Value);
    }
}
