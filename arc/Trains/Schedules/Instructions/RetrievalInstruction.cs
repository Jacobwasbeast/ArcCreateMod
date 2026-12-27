using System.Collections.Generic;
using ArcCreate.Notices;
using ArcCreate.Packages;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules.Settings;
using ArcCreate.Trains.Stations;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Schedules.Instructions;

internal sealed class RetrievalInstruction : MailInstruction
{
    private static readonly string[] s_hints =
    {
        InstructionKeys + "address_filter_edit_box_1", InstructionKeys + "address_filter_edit_box_2",
        InstructionKeys + "address_filter_edit_box_3"
    };

    private readonly TextSetting _address;

    internal RetrievalInstruction()
        : this(new TextSetting("Text", InstructionKeys + "address_filter_edit_box", PackageAddress.Longest))
    {
    }

    private RetrievalInstruction(TextSetting address) : base("package_retrieval", address)
    {
        _address = address;
    }

    internal override ItemInstance Icon => new(PackageStyles.Default);
    internal override string Summary => Phrase.Of(InstructionKeys + "package_retrieval.summary") + " " + _address.Text;
    internal override IReadOnlyList<string> Hints => s_hints;

    protected override bool IsWanted(Train train, StationPoint station) => station.HoldsMail(IsAddressed);

    protected override void SkipStop(Train train)
    {
        train.Runner.Rest();
        train.Runner.Continue();
    }

    private bool IsAddressed(ItemInstance box)
    {
        return string.IsNullOrWhiteSpace(_address.Text) ||
               AddressPattern.Matches(_address.Text, PackageAddress.Read(box));
    }
}
