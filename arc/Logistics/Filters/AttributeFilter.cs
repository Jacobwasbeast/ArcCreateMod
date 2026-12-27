using System.Collections.Generic;
using ArcCreate.Logistics.Filters.Attributes;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Filters;

internal sealed class AttributeFilter
{
    internal const string ChoicesTag = "MatchedAttributes";
    private const string ModeTag = "WhitelistMode";
    private const string KindTag = "Type";
    private const string ValueTag = "Value";
    private const string OppositeTag = "Inverted";

    internal AttributeFilter(ItemInstance filter)
    {
        if (filter.Tag is not { } tag)
            return;
        Mode = (AttributeMode)tag.GetInt(ModeTag);
        ListTag choices = tag.GetList(ChoicesTag, Tag.TagCompound);
        for (int i = 0; i < choices.Size(); i++)
        {
            CompoundTag choice = choices.GetCompound(i);
            if (AttributeKinds.Read(choice.GetString(KindTag), choice.GetString(ValueTag)) is { } attribute)
                Choices.Add(new AttributeChoice(attribute, choice.GetBoolean(OppositeTag)));
        }
    }

    internal AttributeMode Mode { get; set; }
    internal List<AttributeChoice> Choices { get; } = new();

    internal bool Has(ItemAttribute attribute)
    {
        foreach (AttributeChoice choice in Choices)
            if (choice.Attribute.IsSameAs(attribute))
                return true;
        return false;
    }

    internal void Save(ItemInstance filter)
    {
        CompoundTag tag = filter.Tag ?? new CompoundTag();
        var choices = new ListTag();
        foreach (AttributeChoice choice in Choices)
        {
            var saved = new CompoundTag();
            saved.PutString(KindTag, choice.Attribute.Kind.Id);
            saved.PutString(ValueTag, choice.Attribute.Value);
            saved.PutBoolean(OppositeTag, choice.IsOpposite);
            choices.Add(saved);
        }

        tag.PutInt(ModeTag, (int)Mode);
        tag.Put(ChoicesTag, choices);
        filter.SetTag(tag);
    }
}
