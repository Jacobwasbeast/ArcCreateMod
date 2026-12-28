using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Equipment.Clipboards.Copying;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcCreate.Equipment.Clipboards;

internal static class CreateClipboards
{
    private const string Name = "clipboard";
    private const float Hardness = 2.0f;

    internal static BlockEntityType<ClipboardBlockEntity> ClipboardType { get; private set; }
    internal static Item Clipboard { get; private set; }
    internal static SoundEvent CheckSound { get; private set; }
    internal static SoundEvent EraseSound { get; private set; }

    internal static void Register()
    {
        var block = new ClipboardBlock();
        CreateRegistry.AddBlock(Name, block,
            ArcBlockSettings.Of(Material.Wood).Strength(Hardness, Hardness).Sounds(SoundType.Wood)
                .BreakByTool(ArcToolTags.Axes).BreakByTool(ArcToolTags.Pickaxes).NonOpaque());
        Clipboard = CreateRegistry.AddItem(Name, new ClipboardItem(block));
        ClipboardType = CreateRegistry.AddType(Name, () => new ClipboardBlockEntity(), block);
        CheckSound = CreateRegistry.AddSound("clipboard_check");
        EraseSound = CreateRegistry.AddSound("clipboard_erase");
        CopiedSettings.Register(new NumberCopy());
        CopiedSettings.Register(new FilterCopy());
        CopiedSettings.Register(new FrequencyCopy());
        CopiedSettings.Register(new InversionCopy());
        CopiedSettings.Register(new TunnelModeCopy());
        ClipboardChannel.Register();
        ClipboardUse.Register();
    }
}
