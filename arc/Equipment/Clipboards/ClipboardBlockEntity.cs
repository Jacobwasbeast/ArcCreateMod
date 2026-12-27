using Arc.Api.BlockEntities;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards;

public sealed class ClipboardBlockEntity : BlockEntity, IBlockEntityClientSerializable
{
    private const string ContentTag = "Clipboard";
    private const string NameTag = "CustomName";
    private const string EditorTag = "LastEdit";

    internal ClipboardContent Content { get; private set; }
    internal string CustomName { get; set; } = "";
    internal string LastEditor { get; private set; } = "";
    internal int Revision { get; private set; }

    public override ulong GetType() => CreateClipboards.ClipboardType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ClipboardBlockEntity { Content = Content, CustomName = CustomName };
        Clone(copy);
        return copy;
    }

    internal void Write(ClipboardContent content, Player editor)
    {
        Content = content;
        LastEditor = editor?.GetUUID() ?? "";
        ClipboardBlock.ShowWriting(Level, Pos, content != null);
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    public void FromClientTag(CompoundTag tag)
    {
        Read(tag);
        LastEditor = tag.GetString(EditorTag);
        Revision++;
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        WriteTo(tag);
        tag.PutString(EditorTag, LastEditor);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        WriteTo(tag);
        return base.Save(tag);
    }

    private void Read(CompoundTag tag)
    {
        Content = tag.Contains(ContentTag) ? ClipboardContent.Load(tag.GetCompound(ContentTag)) : null;
        CustomName = tag.GetString(NameTag);
    }

    private void WriteTo(CompoundTag tag)
    {
        if (Content != null)
            tag.Put(ContentTag, Content.Save());
        if (CustomName.Length > 0)
            tag.PutString(NameTag, CustomName);
    }
}
