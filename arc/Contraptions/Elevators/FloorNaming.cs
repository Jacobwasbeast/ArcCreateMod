using System.Globalization;

namespace ArcCreate.Contraptions.Elevators;

internal static class FloorNaming
{
    internal static void Fill(ElevatorColumn column)
    {
        int? below = null;
        for (int i = 0; i < column.Heights.Count; i++)
        {
            if (column.FindContact(column.Heights[i]) is not { } contact)
                continue;
            int? number = Parse(contact.ShortName);
            if (number == null && contact.IsNamed)
                continue;
            if (below != null)
                number = below + 1;
            number ??= FindAbove(column, i) - 1 ?? 0;
            ClearClash(column, i, number.Value);
            contact.Rename(number.Value.ToString(CultureInfo.InvariantCulture), contact.LongName);
            below = number;
        }
    }

    private static int? FindAbove(ElevatorColumn column, int index)
    {
        return FindNumbered(column, index) is { } above ? Parse(above.ShortName) : null;
    }

    private static void ClearClash(ElevatorColumn column, int index, int number)
    {
        if (FindNumbered(column, index) is { } above && Parse(above.ShortName) <= number)
            above.ForgetName();
    }

    private static ElevatorContactBlockEntity FindNumbered(ElevatorColumn column, int index)
    {
        for (int i = index + 1; i < column.Heights.Count; i++)
            if (column.FindContact(column.Heights[i]) is { } contact && Parse(contact.ShortName) != null)
                return contact;
        return null;
    }

    private static int? Parse(string name)
    {
        return int.TryParse(name, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int number)
            ? number
            : null;
    }
}
