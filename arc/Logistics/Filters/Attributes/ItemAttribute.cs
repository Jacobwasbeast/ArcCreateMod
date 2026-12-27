using System;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Logistics.Filters.Attributes;

internal sealed class ItemAttribute
{
    internal const string TextPrefix = "create.item_attributes.";
    private const string OppositeSuffix = ".inverted";
    private const string LabelPlace = "%1$s";

    private readonly Predicate<ItemInstance> _test;

    internal ItemAttribute(AttributeKind kind, string value)
    {
        Kind = kind;
        Value = value;
        _test = kind.MakeTest(value);
    }

    internal AttributeKind Kind { get; }
    internal string Value { get; }

    internal bool AppliesTo(ItemInstance stack) => _test(stack);

    internal bool IsSameAs(ItemAttribute other) => Kind == other.Kind && Value == other.Value;

    internal string Describe(bool isOpposite)
    {
        string text = L10N.GetString(TextPrefix + Kind.GetNameKey(Value) + (isOpposite ? OppositeSuffix : ""));
        return text.Replace(LabelPlace, Kind.GetLabel(Value));
    }
}
