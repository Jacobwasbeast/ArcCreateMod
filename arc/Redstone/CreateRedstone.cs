using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Redstone.Contacts;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcCreate.Redstone;

internal static class CreateRedstone
{
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;

    internal static void Register()
    {
        RegisterContact();
    }

    private static void RegisterContact()
    {
        var contact = new ContactBlock();
        CreateRegistry.AddBlock("redstone_contact", contact,
            ArcBlockSettings.Of(Material.Stone, MaterialColor.ColorGrey).Strength(Hardness, Resistance)
                .Sounds(SoundType.Stone).BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes));
        CreateRegistry.AddItem("redstone_contact", new BlockItem(contact));
        BlockMovement.Register(contact, new ContactMovement());
        ActorBehaviour.Register(contact, new ContactActor(contact));
    }
}
