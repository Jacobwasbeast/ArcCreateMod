using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class NixieGlow
{
    private const int Opaque = unchecked((int)0xFF000000);
    private const int ChannelBits = 8;
    private const int ChannelMask = 0xFF;
    private const int Channels = 3;
    private const float DarkestShare = 0.35f;

    private static readonly Dictionary<DyeColor, NixieGlow> s_glows = new()
    {
        [DyeColor.Black] = new NixieGlow(0x45403B, 0x21201F),
        [DyeColor.Red] = new NixieGlow(0xB13937, 0x632737),
        [DyeColor.Green] = new NixieGlow(0x208A46, 0x1D6045),
        [DyeColor.Brown] = new NixieGlow(0xAC855C, 0x68533E),
        [DyeColor.Blue] = new NixieGlow(0x5391E1, 0x504B90),
        [DyeColor.Gray] = new NixieGlow(0x5D666F, 0x313538),
        [DyeColor.Silver] = new NixieGlow(0x95969B, 0x707070),
        [DyeColor.Purple] = new NixieGlow(0x9F54AE, 0x63366C),
        [DyeColor.Cyan] = new NixieGlow(0x3EABB4, 0x3C7872),
        [DyeColor.Pink] = new NixieGlow(0xD5A8CB, 0xB86B95),
        [DyeColor.Lime] = new NixieGlow(0xA3DF55, 0x4FB16F),
        [DyeColor.Yellow] = new NixieGlow(0xE6D756, 0xE9AC29),
        [DyeColor.LightBlue] = new NixieGlow(0x69CED2, 0x508AA5),
        [DyeColor.Orange] = new NixieGlow(0xEE9246, 0xD94927),
        [DyeColor.Magenta] = new NixieGlow(0xF062B0, 0xC04488),
        [DyeColor.White] = new NixieGlow(0xEDEAE5, 0xBBB6B0)
    };

    private readonly int _bright;

    private NixieGlow(int bright, int dark)
    {
        _bright = bright;
        Dark = dark | Opaque;
        Darkest = Mix(dark, 0, DarkestShare);
    }

    internal int Dark { get; }
    internal int Darkest { get; }

    internal static NixieGlow Get(DyeColor color) => s_glows[color];

    internal int Flicker(float share) => Mix(_bright, Dark, share);

    private static int Mix(int first, int second, float share)
    {
        int mixed = Opaque;
        for (int channel = 0; channel < Channels; channel++)
        {
            int shift = channel * ChannelBits;
            float from = first >> shift & ChannelMask;
            float to = second >> shift & ChannelMask;
            mixed |= (int)(from + (to - from) * share) << shift;
        }

        return mixed;
    }
}
