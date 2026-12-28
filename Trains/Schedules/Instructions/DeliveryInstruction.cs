using System.Collections.Generic;
using ArcCreate.Logistics;
using ArcCreate.Notices;
using ArcCreate.Packages;
using ArcCreate.Packages.Ports;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Stations;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Schedules.Instructions;

internal sealed class DeliveryInstruction : MailInstruction
{
    private static readonly string[] s_hints =
    {
        InstructionKeys + "package_delivery.summary_1", InstructionKeys + "package_delivery.summary_2"
    };

    internal DeliveryInstruction() : base("package_delivery")
    {
    }

    internal override ItemInstance Icon => new(CreatePorts.WhitePostbox);
    internal override string Summary => Phrase.Of(InstructionKeys + "package_delivery.summary");
    internal override IReadOnlyList<string> Hints => s_hints;

    protected override bool IsWanted(Train train, StationPoint station)
    {
        foreach (ItemInstance box in FindBoxes(train))
            if (station.Mail.Collects(box))
                return true;
        return false;
    }

    protected override void SkipStop(Train train)
    {
        List<ItemInstance> boxes = FindBoxes(train);
        if (boxes.Count == 0)
        {
            train.Runner.Continue();
            return;
        }

        train.Status.MissPostbox(PackageAddress.Read(boxes[0]));
        train.Runner.Rest();
    }

    private static List<ItemInstance> FindBoxes(Train train)
    {
        var boxes = new List<ItemInstance>();
        foreach (Carriage carriage in train.Carriages)
            foreach (CountedInventory inventory in carriage.Contraption.Storage.Inventories)
                for (uint slot = 0; slot < inventory.Size; slot++)
                    if (PackageItem.IsPackage(inventory.GetItem(slot)))
                        boxes.Add(inventory.GetItem(slot));
        return boxes;
    }
}
