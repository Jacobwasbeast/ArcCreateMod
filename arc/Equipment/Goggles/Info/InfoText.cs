using System;
using System.Collections.Generic;
using ConsolesForever.Util.Text;

namespace ArcCreate.Equipment.Goggles.Info;

internal sealed class InfoText
{
    private const char Highlight = '_';

    private readonly List<InfoLine> _spare = new();
    private bool _isApart;
    private int _sectionStart;

    internal List<InfoLine> Lines { get; } = new();

    internal bool IsSectionEmpty => Lines.Count == _sectionStart;

    internal static string Plain(string text) => text.Replace(Highlight.ToString(), "", StringComparison.Ordinal);

    internal void Clear()
    {
        _spare.AddRange(Lines);
        Lines.Clear();
        _isApart = false;
        _sectionStart = 0;
    }

    internal void Separate()
    {
        _sectionStart = Lines.Count;
        _isApart = _sectionStart > 0;
    }

    internal InfoLine Add(int indent = 0)
    {
        if (_isApart)
        {
            _isApart = false;
            Take(0, false);
        }

        return Take(indent, false);
    }

    internal void AddHint(string key)
    {
        Add().Tell(key + ".title", InfoColour.Gold);
        AddParagraph(L10N.GetString(key));
    }

    internal void AddParagraph(string text)
    {
        InfoLine line = Take(0, true);
        bool isHighlighted = false;
        foreach (string part in text.Split(Highlight))
        {
            if (part.Length > 0)
                line.Say(part, isHighlighted ? InfoColour.White : InfoColour.Grey);
            isHighlighted = !isHighlighted;
        }
    }

    internal InfoLine Take(int indent, bool wraps)
    {
        InfoLine line;
        if (_spare.Count == 0)
        {
            line = new InfoLine();
        }
        else
        {
            line = _spare[^1];
            _spare.RemoveAt(_spare.Count - 1);
        }

        line.Reset(indent, wraps);
        Lines.Add(line);
        return line;
    }
}
