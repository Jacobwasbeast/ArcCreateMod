using System.Collections.Generic;
using ArcCreate.Notices;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Schedules.Instructions;

internal sealed class TitleInstruction : Instruction
{
    private const int LongestTitle = 50;

    private static readonly string[] s_hints =
    {
        InstructionKeys + "name_edit_box_1", InstructionKeys + "name_edit_box_2"
    };

    private readonly TextSetting _title;

    internal TitleInstruction() : this(new TextSetting("Text", InstructionKeys + "name_edit_box", LongestTitle))
    {
    }

    private TitleInstruction(TextSetting title) : base("rename", title)
    {
        _title = title;
    }

    internal string Title => _title.Text;
    internal override ItemInstance Icon => new(Items.NameTag);
    internal override string Summary => Phrase.Of(InstructionKeys + "rename.summary") + " " + _title.Text;
    internal override IReadOnlyList<string> Hints => s_hints;

    internal override Route Start(Train train)
    {
        train.Runner.Title = _title.Text;
        train.Runner.Continue();
        return null;
    }
}
