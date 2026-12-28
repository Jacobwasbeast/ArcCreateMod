using System.Collections.Generic;
using ArcCreate.Fans.Treatments;
using ArcCreate.Processing;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;
using ConsolesForever.Items.Materials;
using ConsolesForever.Items.Recipes;

namespace ArcCreate.Logistics.Filters.Attributes;

internal static class AttributeKinds
{
    private const float BadDamage = 0.75f;

    private static readonly AttributeKind[] s_all =
    {
        new TraitKind("placeable", IsPlaceable),
        new TraitKind("consumable", stack => stack.GetItem() is FoodItem),
        new TraitKind("fluid_container", FluidKind.IsContainer),
        new TraitKind("enchanted", stack => stack.IsEnchanted()),
        new TraitKind("max_enchanted", EnchantmentKind.HasHighest),
        new TraitKind("renamed", stack => stack.HasCustomHoverName()),
        new TraitKind("damaged", stack => stack.IsDamaged()),
        new TraitKind("badly_damaged", IsBadlyDamaged),
        new TraitKind("not_stackable", stack => !stack.IsStackable()),
        new TraitKind("equipable", IsEquipable),
        new TraitKind("furnace_fuel", FurnaceBlockEntity.IsFuel),
        new TraitKind("washable", stack => ProcessingRecipes.Splashing.Find(stack) != null),
        new TraitKind("hauntable", stack => ProcessingRecipes.Haunting.Find(stack) != null),
        new TraitKind("crushable", IsCrushable),
        new TraitKind("smeltable", stack => Cooks(FurnaceRecipesType.Smelting, stack)),
        new TraitKind("smokable", stack => Cooks(FurnaceRecipesType.Smoking, stack)),
        new TraitKind("blastable", stack => Cooks(FurnaceRecipesType.Blasting, stack)),
        new TraitKind("compostable", stack => ComposterBlock.GetChance(stack.GetItem()) > 0.0f),
        new TagKind(),
        new ModKind(),
        new EnchantmentKind(),
        new ShulkerLevelKind(),
        new ColourKind(),
        new FluidKind(),
        new TextKind("has_name", stack => stack.HasCustomHoverName() ? stack.GetHoverNameUnfiltered() : ""),
        new TextKind("book_author", GetAuthor),
        new BookCopyKind()
    };

    internal static List<ItemAttribute> FindAll(ItemInstance stack)
    {
        var found = new List<ItemAttribute>();
        if (stack.IsEmpty())
            return found;
        var values = new List<string>();
        foreach (AttributeKind kind in s_all)
        {
            values.Clear();
            kind.FindValues(stack, values);
            foreach (string value in values)
                found.Add(new ItemAttribute(kind, value));
        }

        return found;
    }

    internal static ItemAttribute Read(string id, string value)
    {
        foreach (AttributeKind kind in s_all)
            if (kind.Id == id)
                return new ItemAttribute(kind, value);
        return null;
    }

    private static bool IsPlaceable(ItemInstance stack)
    {
        return stack.GetItem() is BlockItem or BlockPlanterItem or SeedItem or SeedFoodItem or DoorItem or BedItem
            or SignItem or SkullItem or RedStoneDustItem or CocoaBeansItem or SweetBerriesItem;
    }

    private static bool IsBadlyDamaged(ItemInstance stack)
    {
        return stack.IsDamaged() && (float)stack.AuxValue / stack.GetMaxDamage() > BadDamage;
    }

    private static bool IsEquipable(ItemInstance stack)
    {
        EquipmentSlot slot = Mob.GetEquipmentSlotForItem(stack);
        return slot != EquipmentSlot.Mainhand && slot != EquipmentSlot.Offhand;
    }

    private static bool IsCrushable(ItemInstance stack)
    {
        return ProcessingRecipes.Crushing.Find(stack) != null || ProcessingRecipes.Milling.Find(stack) != null;
    }

    private static bool Cooks(FurnaceRecipesType type, ItemInstance stack) => !Cooking.Find(type, stack).IsEmpty();

    private static string GetAuthor(ItemInstance stack)
    {
        return BookCopyKind.IsWritten(stack) ? stack.Tag.GetString(WrittenBookItem.TagAuthor) : "";
    }
}
