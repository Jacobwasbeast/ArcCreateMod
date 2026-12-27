using ConsolesForever.Items;

namespace ArcCreate.Schematics.Requirements;

internal sealed class StackRequirement
{
    private readonly string _ignoredTag;
    private readonly bool _isStrict;

    private StackRequirement(ItemInstance stack, bool isStrict, string ignoredTag, bool isWorn)
    {
        Stack = stack;
        _isStrict = isStrict;
        _ignoredTag = ignoredTag;
        IsWorn = isWorn;
    }

    internal ItemInstance Stack { get; }
    internal bool IsWorn { get; }

    internal static StackRequirement Of(ItemInstance stack) => new(stack, false, null, false);

    internal static StackRequirement Exactly(ItemInstance stack, string ignoredTag = null)
    {
        return new StackRequirement(Strip(stack, ignoredTag), true, ignoredTag, false);
    }

    internal static StackRequirement WornBy(Item item) => new(new ItemInstance(item), false, null, true);

    internal bool Matches(ItemInstance other)
    {
        if (other.IsEmpty() || other.GetItem() != Stack.GetItem())
            return false;
        if (Stack.IsDamageableItem())
            return !_isStrict || other.AuxValue == Stack.AuxValue && HasSameTag(other);
        return other.AuxValue == Stack.AuxValue && (!_isStrict || HasSameTag(other));
    }

    private bool HasSameTag(ItemInstance other)
    {
        return ItemInstance.TagMatches(Stack, _ignoredTag == null ? other : Strip(other, _ignoredTag));
    }

    private static ItemInstance Strip(ItemInstance stack, string tag)
    {
        ItemInstance copy = stack.Copy();
        if (tag == null || copy.Tag == null)
            return copy;
        copy.Tag.Remove(tag);
        if (copy.Tag.IsEmpty())
            copy.SetTag(null);
        return copy;
    }
}
