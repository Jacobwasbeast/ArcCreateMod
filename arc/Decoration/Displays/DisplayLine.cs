using System;
using ConsolesForever.Items;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Displays;

internal sealed class DisplayLine
{
    private const string Cycle = " ABCDEFGHIJKLMNOPQRSTUVXYZ";
    private const int LongestSpin = 45;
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

    private readonly int _index;
    private readonly char[] _letters;
    private readonly bool[] _spinning;
    private int _ticks;

    internal DisplayLine(int index, int length)
    {
        _index = index;
        _letters = new char[length];
        Array.Fill(_letters, Blank);
        _spinning = new bool[length];
    }

    internal int Length => _letters.Length;
    internal string Text { get; private set; } = "";
    internal DyeColor Color { get; set; }

    internal void Show(string text, bool isSpinning)
    {
        if (Text == text)
            return;
        Text = text;
        _ticks = 0;
        for (int i = 0; i < _letters.Length; i++)
        {
            char letter = i < text.Length ? char.ToUpperInvariant(text[i]) : Blank;
            _spinning[i] |= isSpinning && _letters[i] != letter;
            _letters[i] = letter;
        }
    }

    internal int Tick(bool isInstant, Random random)
    {
        if (_ticks > LongestSpin || ++_ticks < 2)
            return 0;
        int chance = Math.Clamp(FirstEase - _ticks, 1, FirstEase) * LongestSpin / SpinChance;
        int count = 0;
        for (int i = 0; i < _spinning.Length; i++)
        {
            bool isGoing = !isInstant && random.NextInt(chance) != 0;
            _spinning[i] &= isGoing && _ticks <= LongestSpin;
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

    internal char GetLetter(int at, double time, bool isPaused)
    {
        if (!_spinning[at])
            return _letters[at];
        float pace = _ticks > FastFrom && _ticks < FastTo ? FastFlap : SlowFlap;
        double cycle = time / pace + at * LetterShift + _index * LineShift;
        double part = cycle % 1.0;
        if (!isPaused && part > 0.5)
            return part > 0.75 ? FallenFlap : FoldedFlap;
        return Cycle[(int)((long)cycle % Cycle.Length)];
    }
}
