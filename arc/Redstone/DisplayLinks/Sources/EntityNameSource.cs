using ArcCreate.Decoration.Seats;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class EntityNameSource : LineSource
{
    internal EntityNameSource() : base("entity_name")
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        return SeatBlock.FindSitting(context.Level, context.SourcePos)?.GetDisplayName();
    }
}
