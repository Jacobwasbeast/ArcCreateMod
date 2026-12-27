using System.Collections.Generic;
using System;
using ArcCreate.Decoration.Displays;

namespace ArcCreate.Schematics.Files;

internal sealed class NaturalOrder : IComparer<string>
{
    internal static NaturalOrder Instance { get; } = new();

    public int Compare(string first, string second)
    {
        int a = 0;
        int b = 0;
        while (a < first.Length && b < second.Length)
        {
            int order;
            if (IsDigit(first[a]) && IsDigit(second[b]))
                order = CompareNumbers(first, ref a, second, ref b);
            else
                order = Capitals.Of(first[a++]).CompareTo(Capitals.Of(second[b++]));
            if (order != 0)
                return order;
        }

        int rest = (first.Length - a).CompareTo(second.Length - b);
        return rest != 0 ? rest : string.CompareOrdinal(first, second);
    }

    private static int CompareNumbers(string first, ref int a, string second, ref int b)
    {
        int startA = SkipZeros(first, a);
        int startB = SkipZeros(second, b);
        a = SkipDigits(first, startA);
        b = SkipDigits(second, startB);
        int length = (a - startA).CompareTo(b - startB);
        return length != 0
            ? length
            : string.CompareOrdinal(first, startA, second, startB, Math.Max(a - startA, b - startB));
    }

    private static int SkipZeros(string text, int index)
    {
        while (index < text.Length && text[index] == '0')
            index++;
        return index;
    }

    private static int SkipDigits(string text, int index)
    {
        while (index < text.Length && IsDigit(text[index]))
            index++;
        return index;
    }

    private static bool IsDigit(char letter) => letter is >= '0' and <= '9';
}
