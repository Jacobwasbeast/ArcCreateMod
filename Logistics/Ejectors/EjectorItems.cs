using ArcCreate.Belts;
using ArcCreate.Logistics.Depots;
using ArcCreate.Logistics.Funnels;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Ejectors;

internal sealed class EjectorItems : DepotItems
{
    private const float NearlyCentred = 0.49f;

    private readonly EjectorBlockEntity _ejector;

    internal EjectorItems(EjectorBlockEntity ejector) : base(ejector)
    {
        _ejector = ejector;
    }

    internal override int StackLimit => _ejector.StackSize == 0 ? FullStack : _ejector.StackSize;
    internal bool IsReady => Count > 0 && Count >= _ejector.StackSize &&
                             (Item == null || Item.Position >= NearlyCentred);
    protected override bool IsOpen => _ejector.Phase == EjectorPhase.Charged;
    protected override bool Merges => true;

    protected override bool FeedsFunnel(Direction facing) => facing != _ejector.Facing.GetOpposite();

    internal void Launch(FlyingItems flying)
    {
        if (Item != null)
            flying.Add(Item.Stack);
        Item = null;
        foreach (BeltItem item in Incoming)
            flying.Add(item.Stack);
        Incoming.Clear();
        Container.TakeResults(flying.Add);
        MarkChanged();
    }

    internal void PassTo(FunnelBlockEntity funnel)
    {
        if (Item != null && Pass(funnel, Item))
            Item = null;
        Incoming.RemoveAll(item => Pass(funnel, item));
        while (Container.GiveResult(funnel.Insert))
        {
        }

        MarkChanged();
    }

    private static bool Pass(FunnelBlockEntity funnel, BeltItem item)
    {
        ItemInstance stack = item.Stack;
        return funnel.Insert(stack) && stack.IsEmpty();
    }
}
