using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Attachments;
using Arc.Api.Util;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Redstone.DisplayLinks;

internal sealed class DisplayReservations
{
    private static AttachmentType<DisplayReservations> s_type;

    private readonly Dictionary<int, BlockPos> _lines = new();

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<DisplayReservations>(new Identifier(CreateMod.Id, "display_lines"))
            .Persistent((tag, reservations) => reservations.Save(tag), Load).Register();
    }

    internal static void Reserve(BlockEntity target, int line, BlockPos link)
    {
        if (line == 0)
            return;
        DisplayReservations reservations = target.Attachments().Get(s_type);
        if (reservations == null)
        {
            reservations = new DisplayReservations();
            target.Attachments().Set(s_type, reservations);
        }

        reservations._lines[line] = link;
    }

    internal static bool IsReserved(BlockEntity target, int line, BlockPos link)
    {
        DisplayReservations reservations = target.Attachments().Get(s_type);
        if (reservations == null || !reservations._lines.TryGetValue(line, out BlockPos holder))
            return false;
        if (holder != link && target.Level.GetBlockState(holder).GetBlock() is DisplayLinkBlock)
            return true;
        reservations._lines.Remove(line);
        return false;
    }

    private static DisplayReservations Load(CompoundTag tag)
    {
        var reservations = new DisplayReservations();
        foreach (string line in tag.GetAllKeys())
            reservations._lines[int.Parse(line, CultureInfo.InvariantCulture)] =
                BlockPos.DecompressBlockPos(tag.GetLong(line));
        return reservations;
    }

    private void Save(CompoundTag tag)
    {
        foreach (KeyValuePair<int, BlockPos> line in _lines)
            tag.PutLong(line.Key.ToString(CultureInfo.InvariantCulture), line.Value.CompressBlockPos());
    }
}
