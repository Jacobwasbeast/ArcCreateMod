using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Filters.Menus;

public sealed class ListFilterMenu : FilterMenu
{
    internal const int DenyButton = 1;
    internal const int DataButton = 2;

    private readonly ListFilter _settings;

    internal ListFilterMenu(Inventory inventory, ItemInstance filter) : this(inventory, filter, new ListFilter(filter))
    {
    }

    private ListFilterMenu(Inventory inventory, ItemInstance filter, ListFilter settings) : base(inventory, filter,
        new SimpleContainer("", ListFilter.Size) { Items = settings.Items })
    {
        _settings = settings;
    }

    internal bool Denies => _settings.Denies;
    internal bool RespectsData => _settings.RespectsData;

    public override ScreenHandlerTypeBase GetHandlerType() => CreateFilters.ListMenuType;

    public override bool ClickMenuButton(Player player, int id)
    {
        switch (id)
        {
            case DenyButton:
                _settings.Denies = !_settings.Denies;
                return true;
            case DataButton:
                _settings.RespectsData = !_settings.RespectsData;
                return true;
            default:
                return base.ClickMenuButton(player, id);
        }
    }

    private protected override void AddGhost(ItemInstance stack)
    {
        for (int slot = 0; slot < GhostCount; slot++)
        {
            ItemInstance shown = Slots[slot].GetItem();
            if (shown.SameItem(stack) && ItemInstance.TagMatches(shown, stack))
                return;
            if (!shown.IsEmpty())
                continue;
            GetGhost(slot).Show(stack);
            return;
        }
    }

    private protected override void Clear()
    {
        for (int slot = 0; slot < GhostCount; slot++)
            GetGhost(slot).Show(ItemInstance.Empty);
    }

    private protected override void Save(ItemInstance filter) => _settings.Save(filter);
}
