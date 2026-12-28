using ArcCreate.Packages;
using ArcCreate.Redstone.Detectors;
using ConsolesForever.Items;

namespace ArcCreate.Redstone.DisplayLinks.Sources;

internal sealed class PackageAddressSource : LineSource
{
    internal PackageAddressSource() : base("read_package_address")
    {
    }

    protected override string ReadLine(DisplayContext context, DisplaySpace space)
    {
        ItemInstance box = (context.SourceEntity as SmartObserverBlockEntity)?.FindPackage() ?? ItemInstance.Empty;
        return box.IsEmpty() ? "" : PackageAddress.Read(box);
    }
}
