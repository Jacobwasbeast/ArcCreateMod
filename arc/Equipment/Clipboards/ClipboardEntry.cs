using System;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards;

internal sealed class ClipboardEntry
{
    internal const int LongestText = 256;

    private const char AddressMark = '#';
    private const string CheckedTag = "Checked";
    private const string TextTag = "Text";
    private const string IconTag = "Icon";
    private const string AmountTag = "ItemAmount";

    internal ClipboardEntry(string text, bool isChecked = false)
    {
        Text = text;
        IsChecked = isChecked;
    }

    private ClipboardEntry(CompoundTag tag)
    {
        string text = tag.GetString(TextTag);
        Text = text.Length > LongestText ? text[..LongestText] : text;
        IsChecked = tag.GetBoolean(CheckedTag);
        if (!tag.Contains(IconTag))
            return;
        Icon = new ItemInstance(tag.GetCompound(IconTag));
        Amount = tag.GetInt(AmountTag);
    }

    internal string Text { get; set; }
    internal bool IsChecked { get; set; }
    internal ItemInstance Icon { get; init; } = ItemInstance.Empty;
    internal int Amount { get; init; }
    internal bool IsBlank => string.IsNullOrWhiteSpace(Text);

    internal bool IsAddress => Text.StartsWith(AddressMark) && !string.IsNullOrWhiteSpace(Text[1..]);

    internal string Shown => IsAddress ? Text.AsSpan(1).TrimStart().ToString() : Text;

    internal static string MarkAddress(string address) => AddressMark + address;

    internal static ClipboardEntry Load(CompoundTag tag) => new(tag);

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutBoolean(CheckedTag, IsChecked);
        tag.PutString(TextTag, Text);
        if (Icon.IsEmpty())
            return tag;
        tag.Put(IconTag, Icon.Save(new CompoundTag()));
        tag.PutInt(AmountTag, Amount);
        return tag;
    }
}
