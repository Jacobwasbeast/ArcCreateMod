namespace ArcCreate.Logistics.Filters.Attributes;

internal readonly struct AttributeChoice
{
    internal AttributeChoice(ItemAttribute attribute, bool isOpposite)
    {
        Attribute = attribute;
        IsOpposite = isOpposite;
    }

    internal ItemAttribute Attribute { get; }
    internal bool IsOpposite { get; }

    internal string Describe() => Attribute.Describe(IsOpposite);
}
