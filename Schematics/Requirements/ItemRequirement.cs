using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Schematics.Requirements;

internal sealed class ItemRequirement
{
    private readonly StackRequirement[] _stacks;

    internal ItemRequirement(params StackRequirement[] stacks)
    {
        _stacks = stacks;
    }

    internal static ItemRequirement None { get; } = new();
    internal static ItemRequirement Invalid { get; } = new();

    internal IReadOnlyList<StackRequirement> Stacks => _stacks;
    internal bool IsEmpty => _stacks.Length == 0 && !IsInvalid;
    internal bool IsInvalid => this == Invalid;

    internal static ItemRequirement Of(Block block, int count = 1) => Of(Item.ByBlock(block), count);

    internal static ItemRequirement Of(Item item, int count = 1) => Of(new ItemInstance(item, count));

    internal static ItemRequirement Of(ItemInstance stack)
    {
        return stack == null || stack.IsEmpty() ? Invalid : new ItemRequirement(StackRequirement.Of(stack));
    }

    internal static ItemRequirement Exactly(ItemInstance stack, string ignoredTag = null)
    {
        return stack == null || stack.IsEmpty()
            ? None
            : new ItemRequirement(StackRequirement.Exactly(stack, ignoredTag));
    }

    internal ItemRequirement And(ItemRequirement other)
    {
        if (IsInvalid || other.IsInvalid)
            return Invalid;
        if (IsEmpty)
            return other;
        if (other.IsEmpty)
            return this;
        var stacks = new StackRequirement[_stacks.Length + other._stacks.Length];
        Array.Copy(_stacks, stacks, _stacks.Length);
        Array.Copy(other._stacks, 0, stacks, _stacks.Length, other._stacks.Length);
        return new ItemRequirement(stacks);
    }
}
