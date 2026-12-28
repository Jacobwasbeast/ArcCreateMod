using System;
using System.Collections.Generic;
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

    internal void Load(CompoundTag tag, bool isManual, bool isSpinning, Dictionary<string, BoardStyle[]> layouts)
    {
        IsManual = isManual;
        ListTag sections = tag.GetList(SectionsTag, Tag.TagCompound);
        string layout = tag.GetString(KeyTag);
        if (sections.Size() == 0)
            return;
        if (BoardSection.HasStyle(sections.GetCompound(0)))
            layouts[layout] = LoadStyles(sections);
        if (!layouts.TryGetValue(layout, out BoardStyle[] styles) || styles.Length != sections.Size())
            return;
        if (layout != _layout || styles.Length != Sections.Length)
        {
            _layout = layout;
            Sections = Array.ConvertAll(styles, style => new BoardSection(style));
        }

        for (int i = 0; i < Sections.Length; i++)
            Sections[i].LoadText(sections.GetCompound(i), isSpinning);
    }

    internal CompoundTag Save(HashSet<string> layouts)
    {
        var sections = new ListTag();
        bool isFirst = layouts.Add(_layout);
        foreach (BoardSection section in Sections)
            sections.Add(section.Save(isFirst));
        var tag = new CompoundTag();
        tag.PutString(KeyTag, _layout);
        tag.Put(SectionsTag, sections);
        return tag;
    }

    private static BoardStyle[] LoadStyles(ListTag sections)
    {
        var styles = new BoardStyle[sections.Size()];
        for (int i = 0; i < styles.Length; i++)
            styles[i] = BoardSection.LoadStyle(sections.GetCompound(i));
        return styles;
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
