using System;

namespace ArcCreate.Packages;

internal static class AddressPattern
{
    private const char Any = '*';
    private const char One = '?';
    private const char Escape = '\\';
    private const char RangeStart = '[';
    private const char RangeEnd = ']';
    private const char ChoiceStart = '{';
    private const char ChoiceEnd = '}';
    private const char ChoiceSplit = ',';
    private const char Not = '!';
    private const char Between = '-';

    internal static bool Matches(ReadOnlySpan<char> pattern, ReadOnlySpan<char> text)
    {
        while (pattern.Length > 0)
        {
            switch (pattern[0])
            {
                case Any:
                    return MatchesRest(pattern[1..], text);
                case ChoiceStart when pattern.IndexOf(ChoiceEnd) is var end and > 0:
                    return MatchesChoice(pattern[1..end], pattern[(end + 1)..], text);
                case RangeStart when pattern.IndexOf(RangeEnd) is var end and > 1:
                    if (text.Length == 0 || !IsInRange(pattern[1..end], text[0]))
                        return false;
                    pattern = pattern[end..];
                    break;
                case One when text.Length > 0:
                    break;
                case Escape when pattern.Length > 1:
                    pattern = pattern[1..];
                    if (text.Length == 0 || pattern[0] != text[0])
                        return false;
                    break;
                default:
                    if (text.Length == 0 || pattern[0] != text[0])
                        return false;
                    break;
            }

            pattern = pattern[1..];
            text = text[1..];
        }

        return text.Length == 0;
    }

    private static bool MatchesRest(ReadOnlySpan<char> rest, ReadOnlySpan<char> text)
    {
        for (int skipped = 0; skipped <= text.Length; skipped++)
            if (Matches(rest, text[skipped..]))
                return true;
        return false;
    }

    private static bool MatchesChoice(ReadOnlySpan<char> choices, ReadOnlySpan<char> rest, ReadOnlySpan<char> text)
    {
        while (true)
        {
            int split = choices.IndexOf(ChoiceSplit);
            ReadOnlySpan<char> choice = split < 0 ? choices : choices[..split];
            for (int length = 0; length <= text.Length; length++)
                if (Matches(choice, text[..length]) && Matches(rest, text[length..]))
                    return true;
            if (split < 0)
                return false;
            choices = choices[(split + 1)..];
        }
    }

    private static bool IsInRange(ReadOnlySpan<char> range, char letter)
    {
        bool isInverted = range[0] == Not;
        if (isInverted)
            range = range[1..];
        for (int i = 0; i < range.Length; i++)
        {
            bool spans = i + 2 < range.Length && range[i + 1] == Between;
            if (spans ? letter >= range[i] && letter <= range[i + 2] : letter == range[i])
                return !isInverted;
            if (spans)
                i += 2;
        }

        return isInverted;
    }
}
