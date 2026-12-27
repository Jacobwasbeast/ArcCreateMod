using System.Collections.Generic;
using Arc.Api.ScreenHandler;
using ArcCreate.Logistics.Filters.Attributes;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Filters.Menus;

public sealed class AttributeFilterMenu : FilterMenu
{
    internal const int ModeButton = 1;
    private const int Modes = 3;

    private readonly AttributeFilter _settings;

    internal AttributeFilterMenu(Inventory inventory, ItemInstance filter) : base(inventory, filter,
        new SimpleContainer("", 1))
    {
        _settings = new AttributeFilter(filter);
    }

    internal AttributeMode Mode => _settings.Mode;
    internal List<AttributeChoice> Choices => _settings.Choices;
    internal ItemInstance Reference => Slots[0].GetItem();

    public override ScreenHandlerTypeBase GetHandlerType() => CreateFilters.AttributeMenuType;

    public override bool ClickMenuButton(Player player, int id)
    {
        if (id != ModeButton)
            return base.ClickMenuButton(player, id);
        _settings.Mode = (AttributeMode)(((int)_settings.Mode + 1) % Modes);
        return true;
    }

    internal bool CanAdd(ItemAttribute attribute) => !_settings.Has(attribute);

    internal void Add(AttributeChoice choice)
    {
        if (CanAdd(choice.Attribute) && choice.Attribute.AppliesTo(Reference))
            _settings.Choices.Add(choice);
    }

    private protected override void AddGhost(ItemInstance stack) => GetGhost(0).Show(stack);

    private protected override void Clear() => _settings.Choices.Clear();

    private protected override void Save(ItemInstance filter) => _settings.Save(filter);
}
