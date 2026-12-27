using System;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Displays;

internal sealed class DisplayLine
{
    private const string KeyTag = "Key";
    private const string SectionsTag = "Sections";

    private readonly int _length;
    private string _layout;

    internal DisplayLine(int length)
    {
        _length = length;
        Arrange(null);
    }

    internal BoardSection[] Sections { get; private set; }
    internal DyeColor Color { get; set; }
    internal bool IsManual { get; private set; }

    internal void ShowLabel(string text)
    {
        IsManual = text.Length > 0;
        Clear();
        Sections[0].Show(text, false);
    }

    internal bool Clear() => Show(null, "");

    internal bool Show(BoardLayout layout, params string[] texts)
    {
        bool isChanged = Arrange(layout);
        for (int i = 0; i < Math.Min(texts.Length, Sections.Length); i++)
            isChanged |= Sections[i].Show(texts[i], false);
        return isChanged;
    }

    internal int Tick(bool isInstant, Random random)
    {
        int count = 0;
        foreach (BoardSection section in Sections)
            count += section.Tick(isInstant, random);
        return count;
    }

    internal void Load(CompoundTag tag, bool isManual, bool isSpinning)
    {
        IsManual = isManual;
        ListTag sections = tag.GetList(SectionsTag, Tag.TagCompound);
        string layout = tag.GetString(KeyTag);
        if (sections.Size() == 0)
            return;
        if (layout != _layout || sections.Size() != Sections.Length)
        {
            _layout = layout;
            Sections = new BoardSection[sections.Size()];
            for (int i = 0; i < Sections.Length; i++)
                Sections[i] = BoardSection.Load(sections.GetCompound(i));
        }

        for (int i = 0; i < Sections.Length; i++)
            Sections[i].LoadText(sections.GetCompound(i), isSpinning);
    }

    internal CompoundTag Save()
    {
        var sections = new ListTag();
        foreach (BoardSection section in Sections)
            sections.Add(section.Save());
        var tag = new CompoundTag();
        tag.PutString(KeyTag, _layout);
        tag.Put(SectionsTag, sections);
        return tag;
    }

    private bool Arrange(BoardLayout layout)
    {
        if ((layout?.Key ?? BoardLayout.PlainKey) == _layout)
            return false;
        layout ??= BoardLayout.Plain(_length);
        _layout = layout.Key;
        Sections = Array.ConvertAll(layout.Styles, style => new BoardSection(style));
        return true;
    }
}
