using System.Collections.Generic;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ConsolesForever.Client;
using ConsolesForever.Client.Network;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcCreate.Arms;

internal sealed class ArmSelection
{
    private const string Prefix = "create.mechanical_arm.";
    private const string FirstPlace = "%1$s";
    private const string SecondPlace = "%2$s";
    private const int Pads = 4;
    private const int NoSlot = -1;

    private static readonly ArmSelection[] s_all = MakeAll();

    private Level _level;
    private BlockPos? _shownArm;
    private int _slot = NoSlot;

    internal List<ArmPoint> Points { get; } = new();

    internal static ArmSelection Of(int pad) => s_all[pad];

    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(ArmPackets.Request,
            (client, handler, buffer, sender) => Send(client, handler, buffer.ReadBlockPos(), sender));
        ClientPlayNetworking.RegisterGlobalReceiver(ArmPackets.Order,
            (client, handler, buffer, sender) => ShowOrder(client, handler, ArmOrder.Get(buffer.ReadVarInt())));
    }

    internal bool Follow(Player player, HitResult hit)
    {
        if (ArmItem.IsHeldBy(player))
        {
            if (_slot != player.Inventory.Selected || _level != player.Level)
                Clear();
            _slot = player.Inventory.Selected;
            _level = player.Level;
            Points.RemoveAll(point => !point.Refresh());
            return true;
        }

        _slot = NoSlot;
        if (player.GetMainHandItem().GetItem() != CreateMod.Wrench)
            return false;
        if (hit == null || hit.Type != HitResultType.Block ||
            player.Level.GetBlockEntity(hit.AsBlockPos) is not ArmBlockEntity arm)
        {
            Clear();
            return false;
        }

        if (_shownArm is not { } shown || !shown.Equals(hit.AsBlockPos) || Points.Count != arm.Points.Count)
        {
            Clear();
            Points.AddRange(arm.Points.Inputs);
            Points.AddRange(arm.Points.Outputs);
            _shownArm = hit.AsBlockPos;
        }

        return true;
    }

    internal void Click(Player player, BlockPos pos, int pad)
    {
        Follow(player, null);
        ArmPoint point = Find(pos);
        if (point == null)
        {
            point = ArmPointTypes.Find(player.Level, pos).Make(player.Level, pos);
            Points.Add(point);
        }

        point.Switch();
        string name = L10N.GetString(player.Level.GetBlockState(pos).GetBlock().GetDescriptionId(-1));
        Tell(pad, point.IsInput ? "extract_from" : "deposit_to", name);
    }

    internal void Remove(BlockPos pos)
    {
        if (Find(pos) is { } point)
            Points.Remove(point);
    }

    private static void Send(Minecraft client, ClientPacketListener handler, BlockPos arm, IPacketSender sender)
    {
        for (int pad = 0; pad < Pads; pad++)
            if (client.LocalPlayers[pad]?.PacketListener == handler)
                s_all[pad].Send(arm, pad, sender);
    }

    private static void ShowOrder(Minecraft client, ClientPacketListener handler, ArmOrder order)
    {
        for (int pad = 0; pad < Pads; pad++)
            if (client.LocalPlayers[pad]?.PacketListener == handler)
                client.LocalPlayers[pad].DisplayClientMessage(order.Key, true);
    }

    private static void Tell(int pad, string key, string first, string second = "")
    {
        string text = L10N.GetString(Prefix + key).Replace(FirstPlace, first).Replace(SecondPlace, second);
        Minecraft.GetInstance().Gui.AddMessage(text, pad, false, false, false, true);
    }

    private static ArmSelection[] MakeAll()
    {
        var all = new ArmSelection[Pads];
        for (int i = 0; i < all.Length; i++)
            all[i] = new ArmSelection();
        return all;
    }

    private void Send(BlockPos arm, int pad, IPacketSender sender)
    {
        int removed = Points.RemoveAll(point => !ArmPoints.IsInRange(arm, point.Pos));
        int inputs = 0;
        foreach (ArmPoint point in Points)
            if (point.IsInput)
                inputs++;
        if (removed > 0)
            Tell(pad, "points_outside_range", removed.ToString());
        else if (Points.Count > 0)
            Tell(pad, "summary", inputs.ToString(), (Points.Count - inputs).ToString());
        sender.SendPacket(ArmPackets.Points, ArmPackets.Write(arm, ArmPoints.Save(Points, arm)));
        Clear();
    }

    private ArmPoint Find(BlockPos pos)
    {
        foreach (ArmPoint point in Points)
            if (point.Pos.Equals(pos))
                return point;
        return null;
    }

    private void Clear()
    {
        Points.Clear();
        _shownArm = null;
    }
}
