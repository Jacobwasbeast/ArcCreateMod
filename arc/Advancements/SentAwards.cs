using Arc.Api.Attachments;
using Arc.Api.Util;
using ConsolesForever.Server.Players;

namespace ArcCreate.Advancements;

internal sealed class SentAwards
{
    private const int BitsPerWord = 64;

    private static AttachmentType<SentAwards> s_type;

    private readonly ulong[] _words = new ulong[(Advancement.Count + BitsPerWord - 1) / BitsPerWord];

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<SentAwards>(new Identifier(CreateMod.Id, "sent_awards"))
            .InitialValue(() => new SentAwards()).CopyOnDeath().Register();
    }

    internal static SentAwards Of(ServerPlayer player) => player.Attachments().GetOrCreate(s_type);

    internal bool Contains(int index) => (_words[index / BitsPerWord] & BitOf(index)) != 0;

    internal void Add(int index) => _words[index / BitsPerWord] |= BitOf(index);

    private static ulong BitOf(int index) => 1UL << (index % BitsPerWord);
}
