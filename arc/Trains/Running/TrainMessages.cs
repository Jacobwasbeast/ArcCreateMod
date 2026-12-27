using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ConsolesForever.Server;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Running;

internal static class TrainMessages
{
    internal static Identifier Channel { get; } = new(CreateMod.Id, "train_messages");

    internal static void Send(Train train, List<TrainMessage> messages)
    {
        if (FindOwner(train) is not { } owner)
            return;
        PacketByteBuf buffer = PacketByteBufs.Create();
        buffer.WriteString(train.Name);
        buffer.WriteVarInt(messages.Count);
        foreach (TrainMessage message in messages)
            Write(buffer, message);
        ServerPlayNetworking.Send(owner, Channel, buffer);
        messages.Clear();
    }

    internal static void Write(PacketByteBuf buffer, TrainMessage message)
    {
        buffer.WriteString(message.Key).WriteBoolean(message.IsGood).WriteVarInt(message.Arguments.Length);
        foreach (string argument in message.Arguments)
            buffer.WriteString(argument);
    }

    internal static TrainMessage Read(PacketByteBuf buffer)
    {
        string key = buffer.ReadString();
        bool isGood = buffer.ReadBoolean();
        var arguments = new string[buffer.ReadVarInt()];
        for (int i = 0; i < arguments.Length; i++)
            arguments[i] = buffer.ReadString();
        return new TrainMessage(key, isGood, arguments);
    }

    private static ServerPlayer FindOwner(Train train)
    {
        if (train.Owner == null)
            return null;
        foreach (ServerPlayer player in PlayerLookup.All(MinecraftServer.Instance))
            if (player.GetUUID() == train.Owner)
                return player;
        return null;
    }
}
