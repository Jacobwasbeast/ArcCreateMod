using Arc.Api.ScreenHandler;
using ArcCreate.Logistics.Filters.Menus;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Equipment.Blueprints;

public sealed class BlueprintMenu : GhostMenu
{
    private readonly Level _level;
    private readonly BlueprintSection _section;
    private readonly BlueprintEntity _blueprint;
    private readonly int _index;

    internal BlueprintMenu(Inventory inventory, BlueprintSection section, BlueprintEntity blueprint, int index) : base(
        inventory, new SimpleContainer("", BlueprintSection.SlotCount) { Items = section.Items })
    {
        _level = inventory.Player.Level;
        _section = section;
        _blueprint = blueprint;
        _index = index;
    }

    internal bool IsInferred => _section.IsInferred;

    public override ScreenHandlerTypeBase GetHandlerType() => CreateBlueprints.MenuType;

    public override bool StillValid(Player player) => _blueprint.IsUsableBy(player);

    private protected override void AddGhost(ItemInstance stack)
    {
        for (int slot = 0; slot < GhostCount; slot++)
        {
            if (Slots[slot].HasItem())
                continue;
            ShowGhost(slot, stack);
            return;
        }
    }

    private protected override void ShowGhost(int index, ItemInstance stack)
    {
        base.ShowGhost(index, stack);
        if (index < BlueprintSection.GridSize)
            Infer();
        else if (index == BlueprintSection.DisplaySlot && !stack.IsEmpty())
            _section.IsInferred = false;
    }

    private protected override void Clear()
    {
        for (int slot = 0; slot < GhostCount; slot++)
            GetGhost(slot).Show(ItemInstance.Empty);
    }

    private protected override void Save() => _blueprint.SetSection(_index, _section);

    private void Infer()
    {
        CraftingContainer table = BlueprintTable.Make();
        for (int slot = 0; slot < BlueprintSection.GridSize; slot++)
            table.SetItem((uint)slot, Slots[slot].GetItem().Copy());
        Recipe recipe = BlueprintTable.FindRecipe(table, _level);
        if (recipe == null && !_section.IsInferred)
            return;
        GetGhost(BlueprintSection.DisplaySlot).Set(recipe?.Assemble(table) ?? ItemInstance.Empty);
        _section.IsInferred = recipe != null;
    }
}
