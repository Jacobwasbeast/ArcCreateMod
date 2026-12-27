using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Notices;
using ArcCreate.Packages.Orders;
using ArcCreate.Settings;
using ArcCreate.Stock.Networks;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcCreate.Stock.Gauges;

internal static class GaugePackets
{
    private const double AnswerRange = 64.0;
    private const double WireReach = 40.0;
    private const string MovedKey = GaugeRules.KeyPrefix + "relocated";

    internal static Identifier Menu { get; } = new(CreateMod.Id, "gauge_menu");
    internal static Identifier Answers { get; } = new(CreateMod.Id, "gauge_answers");
    private static Identifier Item { get; } = new(CreateMod.Id, "gauge_item");
    private static Identifier Settings { get; } = new(CreateMod.Id, "gauge_settings");
    private static Identifier Action { get; } = new(CreateMod.Id, "gauge_action");
    private static Identifier Wire { get; } = new(CreateMod.Id, "gauge_wire");

    internal static void Register()
    {
        Listen(Item, SetItem);
        Listen(Settings, (player, panel, buffer) => Configure(panel, buffer));
        Listen(Action, (player, panel, buffer) => Perform(panel, buffer));
        ServerPlayNetworking.RegisterGlobalReceiver(Wire,
            (server, player, handler, buffer, sender) => Connect(player, buffer));
    }

    internal static void Open(Player player, GaugePanel panel)
    {
        if (player is ServerPlayer { Connection: not null } receiver)
            ServerPlayNetworking.Send(receiver, Menu, panel.Place.Write(PacketByteBufs.Create()));
    }

    internal static void Answer(GaugePanel panel, List<(GaugePlace From, bool IsSent)> answers)
    {
        foreach (ServerPlayer player in PlayerLookup.Around((ServerLevel)panel.Level, panel.Gauge.Pos, AnswerRange))
        {
            PacketByteBuf buffer = panel.Place.Write(PacketByteBufs.Create()).WriteVarInt(answers.Count);
            foreach ((GaugePlace from, bool isSent) in answers)
                from.Write(buffer).WriteBoolean(isSent);
            ServerPlayNetworking.Send(player, Answers, buffer);
        }
    }

    internal static (Identifier, PacketByteBuf) WriteItem(GaugePlace place, int slot)
    {
        return (Item, place.Write(PacketByteBufs.Create()).WriteVarInt(slot));
    }

    internal static (Identifier, PacketByteBuf) WriteSettings(GaugePlace place, GaugeSettings settings,
        IReadOnlyList<GaugeWire> inputs, Func<GaugeWire, int> getAmount)
    {
        PacketByteBuf buffer = place.Write(PacketByteBufs.Create());
        settings.Write(buffer);
        buffer.WriteVarInt(inputs.Count);
        foreach (GaugeWire input in inputs)
            input.From.Write(buffer).WriteVarInt(getAmount(input));
        return (Settings, buffer);
    }

    internal static (Identifier, PacketByteBuf) WriteAction(GaugePlace place, GaugeAction action,
        GaugePlace input = default)
    {
        return (Action, input.Write(place.Write(PacketByteBufs.Create()).WriteByte((int)action)));
    }

    internal static (Identifier, PacketByteBuf) WriteWire(GaugePlace panel, GaugePlace other, bool isMoving)
    {
        return (Wire, other.Write(panel.Write(PacketByteBufs.Create())).WriteBoolean(isMoving));
    }

    private static void Listen(Identifier channel, Action<ServerPlayer, GaugePanel, PacketByteBuf> handle)
    {
        ServerPlayNetworking.RegisterGlobalReceiver(channel, (server, player, handler, buffer, sender) =>
        {
            GaugePlace place = GaugePlace.Read(buffer);
            if (SettingRights.MayChange(player, place.Pos) &&
                GaugePanel.Find(player.Level, place) is { } panel && StockNetworks.MayUse(panel.Network, player))
                handle(player, panel, buffer);
        });
    }

    private static void SetItem(ServerPlayer player, GaugePanel panel, PacketByteBuf buffer)
    {
        int slot = buffer.ReadVarInt();
        if (slot >= 0 && slot < Inventory.InventorySize && panel.Item.IsEmpty())
            GaugeUse.SetItem(panel, player, player.Inventory.GetItem((uint)slot));
    }

    private static void Configure(GaugePanel panel, PacketByteBuf buffer)
    {
        GaugeSettings settings = GaugeSettings.Read(buffer);
        int count = Math.Min(buffer.ReadVarInt(), GaugeSettings.MostInputs);
        for (int i = 0; i < count; i++)
        {
            GaugePlace from = GaugePlace.Read(buffer);
            int amount = buffer.ReadVarInt();
            if (GaugeWire.Find(panel.Inputs, from) is { } input)
                input.Amount = Math.Clamp(amount, 0,
                    GaugePanel.Find(panel.Level, from)?.Item.GetMaxStackSize() ?? input.Amount);
        }

        if (!IsMadeOfInputs(panel, settings.Pattern))
            settings.Pattern = Array.Empty<CountedItem>();
        panel.Configure(settings);
    }

    private static bool IsMadeOfInputs(GaugePanel panel, IReadOnlyList<CountedItem> pattern)
    {
        foreach (CountedItem item in pattern)
        {
            item.Count = 1;
            if (!item.Stack.IsEmpty() && !panel.Inputs.Exists(input =>
                    GaugePanel.Find(panel.Level, input.From) is { } source && item.Is(source.Item)))
                return false;
        }

        return true;
    }

    private static void Perform(GaugePanel panel, PacketByteBuf buffer)
    {
        var action = (GaugeAction)buffer.ReadByte();
        GaugePlace input = GaugePlace.Read(buffer);
        switch (action)
        {
            case GaugeAction.RemoveInput:
                GaugeConnections.Disconnect(panel, input);
                break;
            case GaugeAction.RemoveLinks:
                GaugeConnections.DisconnectLinks(panel);
                break;
            case GaugeAction.ForgetPromises:
                panel.ForgetPromises();
                break;
            case GaugeAction.Reset:
                panel.Reset();
                break;
        }
    }

    private static void Connect(ServerPlayer player, PacketByteBuf buffer)
    {
        GaugePlace place = GaugePlace.Read(buffer);
        GaugePlace other = GaugePlace.Read(buffer);
        bool isMoving = buffer.ReadBoolean();
        Level level = player.Level;
        if (!SettingRights.MayChange(player) || !IsInReach(player, place.Pos) || !IsInReach(player, other.Pos) ||
            GaugePanel.Find(level, place) is not { } panel || !StockNetworks.MayUse(panel.Network, player))
            return;
        if (isMoving)
        {
            if (!GaugeRules.CanMove(panel, other.Pos) || !GaugeConnections.Move(panel, other))
                return;
            PlayerNotice.Tell(player, MovedKey);
            StockSounds.Play(level, other.Pos, SoundType.Metal.BreakSound);
        }
        else if (GaugeLinks.Find(level, other.Pos) is { } link)
        {
            if (GaugeRules.FindLinkProblem(panel, other.Pos) == null)
                GaugeConnections.Connect(panel, link, other);
        }
        else if (GaugePanel.Find(level, other) is { } source && GaugeRules.FindProblem(panel, source) == null)
        {
            GaugeConnections.Connect(panel, source);
        }
    }

    private static bool IsInReach(Player player, BlockPos pos)
    {
        return player.Level.HasChunkAt(pos) &&
               pos.DistSqr(player.X, player.Y, player.Z) <= WireReach * WireReach;
    }
}
