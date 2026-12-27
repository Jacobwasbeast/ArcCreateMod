using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using ArcCreate.Schematics.Stations;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Schematics.Table;

public sealed class SchematicTableMenu : StationMenu
{
    internal SchematicTableMenu(Inventory inventory, SchematicTableBlockEntity table) : base(inventory, table)
    {
        Table = table;
    }

    internal SchematicTableBlockEntity Table { get; }

    public override ScreenHandlerTypeBase GetHandlerType() => CreateSchematics.TableMenuType;

    internal static SchematicTableMenu Open(Inventory inventory, PacketByteBuf buffer)
    {
        return new SchematicTableMenu(inventory,
            inventory.Player.Level.GetBlockEntity(buffer.ReadBlockPos()) as SchematicTableBlockEntity ??
            new SchematicTableBlockEntity());
    }
}
