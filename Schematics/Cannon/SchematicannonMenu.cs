using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using ArcCreate.Schematics.Stations;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Schematics.Cannon;

public sealed class SchematicannonMenu : StationMenu
{
    internal SchematicannonMenu(Inventory inventory, SchematicannonBlockEntity cannon) : base(inventory, cannon)
    {
        Cannon = cannon;
    }

    internal SchematicannonBlockEntity Cannon { get; }

    public override ScreenHandlerTypeBase GetHandlerType() => CreateSchematics.CannonMenuType;

    public override bool ClickMenuButton(Player player, int id)
    {
        return player.Level.IsClientSide || Cannon.Press((CannonButton)id);
    }

    internal static SchematicannonMenu Open(Inventory inventory, PacketByteBuf buffer)
    {
        return new SchematicannonMenu(inventory,
            inventory.Player.Level.GetBlockEntity(buffer.ReadBlockPos()) as SchematicannonBlockEntity ??
            new SchematicannonBlockEntity());
    }
}
