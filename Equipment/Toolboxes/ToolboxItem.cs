using ConsolesForever.Items;

namespace ArcCreate.Equipment.Toolboxes;

public sealed class ToolboxItem : BlockItem
{
    private const string ContentTag = "ToolboxInventory";

    public ToolboxItem(ToolboxBlock block) : base(block)
    {
    }

    public override bool CanFitInsideContainerItems() => false;

    internal static ItemInstance Make(ToolboxBlockEntity toolbox, ToolboxBlock block)
    {
        var item = new ItemInstance(block);
        item.SetTag(new());
        item.Tag.Put(ContentTag, toolbox.Inventory.Save());
        if (toolbox.CustomName.Length > 0)
            item.SetHoverName(toolbox.CustomName);
        return item;
    }

    internal static void Unpack(ItemInstance item, ToolboxBlockEntity toolbox)
    {
        if (item.Tag != null && item.Tag.Contains(ContentTag))
            toolbox.Inventory.Load(item.Tag.GetCompound(ContentTag));
        if (item.HasCustomHoverName())
            toolbox.CustomName = item.GetHoverName();
    }
}
