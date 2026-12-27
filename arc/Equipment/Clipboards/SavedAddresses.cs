using System.Collections.Generic;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Equipment.Clipboards;

internal sealed class SavedAddresses
{
    private const double Reach = 32.0;

    private readonly List<string> _all = new();

    internal SavedAddresses(Player player)
    {
        for (uint slot = 0; slot < player.Inventory.GetContainerSize(); slot++)
            if (player.Inventory.GetItem(slot).GetItem() is ClipboardItem)
                Add(ClipboardContent.Of(player.Inventory.GetItem(slot)));
        foreach (BlockEntity entity in player.Level.BlockEntities)
            if (entity is ClipboardBlockEntity { Removed: false } clipboard &&
                clipboard.Pos.DistSqr(player.X, player.Y, player.Z) <= Reach * Reach)
                Add(clipboard.Content);
    }

    internal bool HasAny => _all.Count > 0;

    internal string GetNext(string current) => _all[(_all.IndexOf(current) + 1) % _all.Count];

    private void Add(ClipboardContent content)
    {
        if (content == null)
            return;
        foreach (List<ClipboardEntry> page in content.Pages)
            foreach (ClipboardEntry entry in page)
                if (entry is { IsAddress: true, IsChecked: false } && !_all.Contains(entry.Shown.Trim()))
                    _all.Add(entry.Shown.Trim());
    }
}
