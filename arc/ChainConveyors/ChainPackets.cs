using System;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.ChainConveyors.Packages;
using ArcCreate.Packages;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.ChainConveyors;

internal static class ChainPackets
{
    private const int Leeway = 16;
    private const float SoundRange = 16.0f;

    internal static Identifier Link { get; } = new(CreateMod.Id, "chain_link");
    internal static Identifier Ride { get; } = new(CreateMod.Id, "chain_ride");
    internal static Identifier Hang { get; } = new(CreateMod.Id, "chain_hang");
    internal static Identifier Take { get; } = new(CreateMod.Id, "chain_take");
    internal static Identifier Break { get; } = new(CreateMod.Id, "chain_break");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Link, (server, player, handler, buffer, sender) =>
            Change(player, buffer.ReadBlockPos(), buffer.ReadBlockPos(), buffer.ReadBoolean()));
        ServerPlayNetworking.RegisterGlobalReceiver(Ride, (server, player, handler, buffer, sender) =>
        {
            BlockPos pos = buffer.ReadBlockPos();
            bool holds = buffer.ReadBoolean();
            if (FindNear(player, pos, 2 * KineticSettings.LongestChain.Value) != null)
                ChainRiders.Hold(player, holds);
        });
        ListenForBoxes(Hang, HangBox);
        ListenForBoxes(Take, TakeBox);
    }

    internal static PacketByteBuf WriteLink(BlockPos first, BlockPos second, bool connect)
    {
        return PacketByteBufs.Create().WriteBlockPos(first).WriteBlockPos(second).WriteBoolean(connect);
    }

    internal static PacketByteBuf WriteRide(BlockPos pos, bool holds)
    {
        return PacketByteBufs.Create().WriteBlockPos(pos).WriteBoolean(holds);
    }

    internal static PacketByteBuf WriteBox(BlockPos conveyor, BlockPos? link, float position)
    {
        return PacketByteBufs.Create().WriteBlockPos(conveyor).WriteBlockPos(link ?? BlockPos.Zero)
            .WriteFloat(position);
    }

    internal static void SendBreak(Level level, BlockPos conveyor, ChainLink link)
    {
        foreach (ServerPlayer player in PlayerLookup.Tracking((ServerLevel)level, conveyor))
            ServerPlayNetworking.Send(player, Break,
                PacketByteBufs.Create().WriteBlockPos(conveyor).WriteBlockPos(link.Offset));
    }

    private static void Change(ServerPlayer player, BlockPos first, BlockPos second, bool connect)
    {
        if (!SettingRights.MayChange(player) ||
            FindNear(player, first, KineticSettings.LongestChain.Value + Leeway) is not { } conveyor)
            return;
        BlockPos offset = second - first;
        if (connect)
        {
            if (ChainRules.FindProblem(player.Level, player, first, second) != null)
                return;
            ChainSupply.Take(player, ChainLink.GetCost(offset));
            conveyor.LinkTo((ChainConveyorBlockEntity)player.Level.GetBlockEntity(second));
        }
        else if (conveyor.IsLinkedTo(offset))
        {
            ChainSupply.Return(player, ChainLink.GetCost(offset));
            conveyor.Unlink(offset);
            player.Level.PlaySound(null, new BlockPos(player), SoundType.Chain.BreakSound, SoundSource.Blocks, 1.0f,
                1.0f, SoundRange);
        }
    }

    private static void ListenForBoxes(Identifier channel, Action<ServerPlayer, ChainBoxes, BlockPos?, float> handle)
    {
        ServerPlayNetworking.RegisterGlobalReceiver(channel, (server, player, handler, buffer, sender) =>
        {
            BlockPos pos = buffer.ReadBlockPos();
            BlockPos link = buffer.ReadBlockPos();
            float position = buffer.ReadFloat();
            if (float.IsFinite(position) && SettingRights.MayChange(player) &&
                FindNear(player, pos, KineticSettings.LongestChain.Value + Leeway) is { } conveyor)
                handle(player, conveyor.Boxes, link == BlockPos.Zero ? null : link, position);
        });
    }

    private static void HangBox(ServerPlayer player, ChainBoxes boxes, BlockPos? link, float position)
    {
        ItemInstance held = player.GetMainHandItem();
        if (!PackageItem.IsPackage(held) || !boxes.HasRoomFor(link))
            return;
        ItemInstance box = held.Copy();
        box.SetCount(1);
        if (boxes.Add(new ChainBox(boxes.Clamp(position, link), box), link) && !player.Abilities.Instabuild)
            held.Shrink(1);
    }

    private static void TakeBox(ServerPlayer player, ChainBoxes boxes, BlockPos? link, float position)
    {
        ItemInstance box = boxes.Take(link, position);
        if (box.IsEmpty())
            return;
        if (player.GetMainHandItem().IsEmpty())
            player.SetItemInHand(InteractionHand.MainHand, box);
        else
            player.Inventory.PlaceItemBackInInventory(player.Level, box);
    }

    private static ChainConveyorBlockEntity FindNear(ServerPlayer player, BlockPos pos, double reach)
    {
        return pos.DistSqr(player.X, player.Y, player.Z) <= reach * reach && player.Level.HasChunkAt(pos)
            ? player.Level.GetBlockEntity(pos) as ChainConveyorBlockEntity
            : null;
    }
}
