using Arc.Api.BlockEntities;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Event.Player;
using Arc.Api.ObjectBuilder;
using Arc.Api.ScreenHandler;
using Arc.Api.Tool;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Redstone.Controllers;

internal static class CreateControllers
{
    private const float LecternHardness = 2.5f;

    internal static Item Controller { get; private set; }
    internal static LecternControllerBlock Lectern { get; private set; }
    internal static BlockEntityType<LecternControllerBlockEntity> LecternType { get; private set; }
    internal static ScreenHandlerType<ControllerMenu> MenuType { get; private set; }

    internal static void Register()
    {
        Controller = CreateRegistry.AddItem("linked_controller", new LinkedControllerItem());
        Lectern = new LecternControllerBlock();
        CreateRegistry.AddBlock("lectern_controller", Lectern,
            ArcBlockSettings.Of(Material.Wood, MaterialColor.Wood).Strength(LecternHardness, LecternHardness)
                .Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes).NonOpaque());
        LecternType = CreateRegistry.AddType("lectern_controller", () => new LecternControllerBlockEntity(), Lectern);
        MenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier(CreateMod.Id, "linked_controller"),
            (syncId, inventory, buffer) => new ControllerMenu(inventory, buffer.ReadItemStack()));
        ControllerPackets.Register();
        UseBlockCallback.Event.Register(LecternControllerBlock.UseController);
        ServerTickEvents.EndWorldTick.Register(ControllerSignals.Tick);
        ServerBlockEntityEvents.BlockEntityUnload.Register((entity, world) =>
        {
            if (entity is LecternControllerBlockEntity lectern)
                lectern.Unload();
        });
        ServerWorldEvents.Unload.Register((server, world) => ControllerSignals.Forget(world));
        ServerLifecycleEvents.ServerStopped.Register(server =>
        {
            ControllerSignals.Clear();
            LecternUsers.Clear();
        });
    }
}
