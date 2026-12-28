using Arc.Api.Networking;
using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Menus;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Equipment.Blueprints;

internal sealed class BlueprintOpening : IExtendedScreenHandlerFactory
{
    private const string Title = "item.create.crafting_blueprint";

    private readonly BlueprintEntity _blueprint;
    private readonly int _index;
    private readonly CompoundTag _saved;

    private BlueprintOpening(BlueprintEntity blueprint, int index)
    {
        _blueprint = blueprint;
        _index = index;
        _saved = blueprint.GetSection(index).Save();
    }

    internal static void Open(ServerPlayer player, BlueprintEntity blueprint, int index)
    {
        player.OpenHandledScreen(new BlueprintOpening(blueprint, index));
    }

    public AbstractContainerMenu CreateMenu(int syncId, Inventory inventory, Player player)
    {
        return new BlueprintMenu(inventory, BlueprintSection.Load(_saved), _blueprint, _index);
    }

    public string GetDisplayName() => L10N.GetString(Title);

    public void WriteScreenOpeningData(ServerPlayer player, PacketByteBuf buf) => buf.WriteNbt(_saved);
}
