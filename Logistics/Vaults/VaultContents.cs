using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Vaults;

internal sealed class VaultContents : JoinedInventory, IWorldlyContainer
{
    private const int LowestSignal = 1;
    private const int SignalRange = 14;

    private int[] _slots;

    internal VaultContents(List<CountedInventory> parts, bool isComplete)
        : base(VaultBlock.ContainerName, parts, LogisticsSettings.VaultSlots.Value)
    {
        IsCurrent = isComplete;
        Storage = new CountedStorage(parts);
    }

    internal bool IsCurrent { get; private set; }
    internal IStorage<ItemVariant> Storage { get; }

    internal int Signal
    {
        get
        {
            float filled = 0.0f;
            foreach (CountedInventory part in Parts)
                filled += part.FilledStacks;
            return filled == 0.0f ? 0 : (int)(filled / GetContainerSize() * SignalRange) + LowestSignal;
        }
    }

    internal void Retire() => IsCurrent = false;

    public int[] GetSlotsForFace(Direction face)
    {
        if (_slots != null)
            return _slots;
        _slots = new int[GetContainerSize()];
        for (int i = 0; i < _slots.Length; i++)
            _slots[i] = i;
        return _slots;
    }

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => true;

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => true;
}
