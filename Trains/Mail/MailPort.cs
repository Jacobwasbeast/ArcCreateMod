using ArcCreate.Logistics;
using ArcCreate.Packages;
using ArcCreate.Packages.Ports;
using ArcCreate.Trains.Graph;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Mail;

internal sealed class MailPort
{
    private const string PosTag = "Pos";
    private const string AddressTag = "Address";
    private const string StoredTag = "OfflineBuffer";
    private const string ChangedTag = "Primed";

    private readonly CountedInventory _stored = new("", PortInventory.Slots);
    private bool _isStoredNewer;

    internal MailPort(BlockPos pos)
    {
        Pos = pos;
    }

    internal BlockPos Pos { get; }
    internal string Address { get; set; }

    internal static MailPort Load(CompoundTag tag)
    {
        var port = new MailPort(BlockPos.DecompressBlockPos(tag.GetLong(PosTag)))
        {
            Address = tag.Contains(AddressTag) ? tag.GetString(AddressTag) : null,
            _isStoredNewer = tag.GetBoolean(ChangedTag)
        };
        ContainerHelper.LoadAllItems(tag.GetCompound(StoredTag), port._stored.Items);
        return port;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutLong(PosTag, Pos.CompressBlockPos());
        if (Address != null)
            tag.PutString(AddressTag, Address);
        tag.PutBoolean(ChangedTag, _isStoredNewer);
        tag.Put(StoredTag, ContainerHelper.SaveAllItems(new CompoundTag(), _stored.Items));
        return tag;
    }

    internal bool Collects(ItemInstance box) => Address != null && PackageAddress.Matches(box, Address);

    internal bool Sends(ItemInstance box) => PackageItem.IsPackage(box) && !Collects(box);

    internal void Copy(PostboxBlockEntity postbox)
    {
        for (uint slot = 0; slot < PortInventory.Slots; slot++)
            _stored.SetItem(slot, postbox.Contents.GetItem(slot).Copy());
        Railway.Server.MarkChanged();
    }

    internal void Restore(PostboxBlockEntity postbox)
    {
        if (!_isStoredNewer)
            return;
        _isStoredNewer = false;
        var boxes = new ItemInstance[PortInventory.Slots];
        for (uint slot = 0; slot < PortInventory.Slots; slot++)
            boxes[slot] = _stored.GetItem(slot).Copy();
        for (uint slot = 0; slot < PortInventory.Slots; slot++)
            postbox.Contents.SetItem(slot, boxes[slot]);
    }

    internal CountedInventory Open(Level level, out PostboxBlockEntity postbox)
    {
        postbox = level != null && level.HasChunkAt(Pos) ? level.GetBlockEntity(Pos) as PostboxBlockEntity : null;
        if (postbox == null)
            return _stored;
        Restore(postbox);
        return postbox.Contents;
    }

    internal void Notice(PostboxBlockEntity postbox)
    {
        if (postbox == null)
            _isStoredNewer = true;
        else
            postbox.ShowDelivery();
    }
}
