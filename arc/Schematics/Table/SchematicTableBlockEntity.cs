using Arc.Api.BlockEntities;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Stations;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Table;

public sealed class SchematicTableBlockEntity : StationBlockEntity
{
    internal const int InputSlot = 0;
    internal const int OutputSlot = 1;
    private const int Slots = 2;
    private const string UploadingTag = "Schematic";
    private const string ProgressTag = "Progress";

    public SchematicTableBlockEntity() : base(Slots)
    {
    }

    internal string Uploading { get; private set; } = "";
    internal float Progress { get; private set; }
    internal bool IsUploading => Uploading.Length > 0;

    internal bool CanStart => !IsUploading && !GetItem(InputSlot).IsEmpty() && GetItem(OutputSlot).IsEmpty();

    public override ulong GetType() => CreateSchematics.TableType.GetGameType();

    public override string GetName() => "create.gui.schematicTable.title";

    public override bool CanPlaceItem(int slot, ItemInstance item)
    {
        return slot == InputSlot && !IsUploading && (item.GetItem() == CreateSchematics.Empty ||
                                                     item.GetItem() is QuillItem or SchematicItem);
    }

    internal override bool CanTakeItem(int slot) => slot != InputSlot || !IsUploading;

    internal override AbstractContainerMenu MakeMenu(Inventory inventory) => new SchematicTableMenu(inventory, this);

    internal void Start(string file)
    {
        Uploading = file;
        Progress = 0.0f;
        this.Sync();
    }

    internal void Advance(float progress)
    {
        Progress = progress;
        this.Sync();
    }

    internal void Finish(ItemInstance schematic)
    {
        Uploading = "";
        Progress = 0.0f;
        if (!schematic.IsEmpty())
        {
            RemoveItem(InputSlot, 1);
            SetItem(OutputSlot, schematic);
        }

        this.Sync();
    }

    public override BlockEntity Clone()
    {
        var copy = new SchematicTableBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void FromClientTag(CompoundTag tag)
    {
        Uploading = tag.GetString(UploadingTag);
        Progress = tag.GetFloat(ProgressTag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutString(UploadingTag, Uploading);
        tag.PutFloat(ProgressTag, Progress);
        return tag;
    }
}
