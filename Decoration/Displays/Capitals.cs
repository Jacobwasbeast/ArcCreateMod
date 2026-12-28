namespace ArcCreate.Decoration.Displays;

internal static class Capitals
{
    private const int CaseDistance = 32;
    private const int CyrillicDistance = 80;

    private static readonly (char First, char Last, int Distance)[] s_alphabets =
    {
        ('a', 'z', CaseDistance), ('\u00E0', '\u00F6', CaseDistance), ('\u00F8', '\u00FE', CaseDistance),
        ('\u03B1', '\u03C1', CaseDistance), ('\u03C3', '\u03C9', CaseDistance), ('\u0430', '\u044F', CaseDistance),
        ('\u0450', '\u045F', CyrillicDistance)
    };

    private static readonly (char First, char Last)[] s_pairs =
    {
        ('\u0100', '\u012F'), ('\u0132', '\u0137'), ('\u0139', '\u0148'), ('\u014A', '\u0177'), ('\u0179', '\u017E')
    };

    internal static char Of(char letter)
    {
        foreach ((char first, char last, int distance) in s_alphabets)
            if (letter >= first && letter <= last)
                return (char)(letter - distance);
        foreach ((char first, char last) in s_pairs)
            if (letter >= first && letter <= last)
                return (char)(letter - (letter - first) % 2);
        return letter;
    }
}
