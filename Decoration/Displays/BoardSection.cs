using System;
using ConsolesForever.Nbt;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Displays;

internal sealed class BoardSection
{
    private const string TextTag = "Text";
    private const string CycleTag = "Cycle";
    private const string LettersTag = "Letters";
    private const string GapTag = "Gap";
    private const string RightTag = "RightAligned";
    private const string WideTag = "Wide";
    private const string WholeTag = "SingleFlap";
    private const float SpinPerLetter = 1.75f;
    private const int ShortestSpin = 5;
    private const int SpinChance = 4;
    private const int FirstEase = 8;
    private const int CarryChance = 3;
    private const int FastFrom = 5;
    private const int FastTo = 20;
    private const float FastFlap = 1.75f;
    private const float SlowFlap = 2.5f;
    private const float LetterShift = 16.83f;
    private const float LineShift = 0.75f;
    private const char Blank = ' ';
    private const char FoldedFlap = '-';
    private const char FallenFlap = '_';

    private readonly char[] _letters;
    private readonly bool[] _spinning;
    private readonly int _longestSpin;
    private int _ticks;

    internal BoardSection(BoardStyle style)
    {
        Style = style;
        _letters = new char[style.Letters];
        Array.Fill(_letters, Blank);
        _spinning = new bool[style.Letters];
        _longestSpin = (int)(style.Cycle.Length * SpinPerLetter);
    }

    internal BoardStyle Style { get; }
    internal string Text { get; private set; } = "";
    internal int Length => _letters.Length;

    internal static bool HasStyle(CompoundTag tag) => tag.Contains(CycleTag);

    internal static BoardStyle LoadStyle(CompoundTag tag)
    {
        return new BoardStyle(tag.GetString(CycleTag), tag.GetInt(LettersTag))
        {
            HasGap = tag.GetBoolean(GapTag), IsRightAligned = tag.GetBoolean(RightTag),
            IsWide = tag.GetBoolean(WideTag), IsWhole = tag.GetBoolean(WholeTag)
        };
    }

    internal void LoadText(CompoundTag tag, bool isSpinning) => Show(tag.GetString(TextTag), isSpinning);

    internal CompoundTag Save(bool hasStyle)
    {
        var tag = new CompoundTag();
        tag.PutString(TextTag, Text);
        if (!hasStyle)
            return tag;
        tag.PutString(CycleTag, Style.Cycle);
        tag.PutInt(LettersTag, Style.Letters);
        tag.PutBoolean(GapTag, Style.HasGap);
        tag.PutBoolean(RightTag, Style.IsRightAligned);
        tag.PutBoolean(WideTag, Style.IsWide);
        tag.PutBoolean(WholeTag, Style.IsWhole);
        return tag;
    }

    internal bool Show(string text, bool isSpinning)
    {
        if (Text == text)
            return false;
        Text = text;
        _ticks = 0;
        if (Style.IsRightAligned)
            text = text.Trim();
        int shift = Style.IsRightAligned ? Math.Max(_letters.Length - text.Length, 0) : 0;
        bool canSpin = isSpinning && _longestSpin > ShortestSpin;
        for (int i = 0; i < _letters.Length; i++)
        {
            int at = i - shift;
            char letter = at >= 0 && at < text.Length ? text[at] : Blank;
            if (!Style.IsWhole)
                letter = Capitals.Of(letter);
            _spinning[i] |= canSpin && _letters[i] != letter;
            _letters[i] = letter;
        }

        return true;
    }

    internal int Tick(bool isInstant, Random random)
    {
        if (_ticks > _longestSpin || ++_ticks < 2)
            return 0;
        int chance = Math.Clamp(FirstEase - _ticks, 1, FirstEase) * _longestSpin / SpinChance;
        int count = 0;
        for (int i = 0; i < _spinning.Length; i++)
        {
            bool isGoing = !isInstant && chance > 0 && random.NextInt(chance) != 0;
            _spinning[i] &= isGoing && _ticks <= _longestSpin;
            if (i > 0 && random.NextInt(CarryChance) > 0)
                _spinning[i - 1] &= isGoing;
            if (i < _spinning.Length - 1 && random.NextInt(CarryChance) > 0)
                _spinning[i + 1] &= isGoing;
            if (_spinning[i])
                count++;
        }

        return count;
    }

    internal bool IsSpinning(int at) => _spinning[at];

    internal char GetLetter(int at, int line, double time, bool isPaused)
    {
        if (!_spinning[at])
            return _letters[at];
        float pace = _ticks > FastFrom && _ticks < FastTo ? FastFlap : SlowFlap;
        double cycle = time / pace + at * LetterShift + line * LineShift;
        double part = cycle % 1.0;
        if (!isPaused && part > 0.5)
            return part > 0.75 ? FallenFlap : FoldedFlap;
        return Style.Cycle[(int)((long)cycle % Style.Cycle.Length)];
    }
}
