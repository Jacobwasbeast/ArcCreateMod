using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Materials;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;

namespace ArcCreate.Decoration.Copper;

internal sealed class CopperRoof
{
    private const int StoneLevel = 1;
    private const float Hardness = 3.0f;
    private const float Resistance = 6.0f;

    private static readonly string[] s_prefixes = { "", "exposed_", "weathered_", "oxidized_" };

    private readonly string _name;
    private readonly Block[] _full = new Block[s_prefixes.Length];
    private readonly SlabBlock[] _slabs = new SlabBlock[s_prefixes.Length];
    private readonly StairBlock[] _stairs = new StairBlock[s_prefixes.Length];
    private readonly Block[] _waxedFull = new Block[s_prefixes.Length];
    private readonly SlabBlock[] _waxedSlabs = new SlabBlock[s_prefixes.Length];
    private readonly StairBlock[] _waxedStairs = new StairBlock[s_prefixes.Length];

    internal CopperRoof(string name)
    {
        _name = name;
        Texture = "copper_" + name + "s_top";
        for (int stage = 0; stage < s_prefixes.Length; stage++)
            _full[stage] = BuildingBlocks.Add(GetName(stage) + "s", new WeatheringBlock((CopperStage)stage),
                MakeSettings(stage).TicksRandomly());
        for (int stage = 0; stage < s_prefixes.Length; stage++)
        {
            var half = new WeatheringSlabBlock(_full[stage], (CopperStage)stage);
            _slabs[stage] = BuildingBlocks.AddSlab(GetName(stage) + "_slab", half, new WeatheringSlabBlock(half),
                MakeSettings(stage).TicksRandomly());
        }

        for (int stage = 0; stage < s_prefixes.Length; stage++)
            _stairs[stage] = BuildingBlocks.Add(GetName(stage) + "_stairs",
                new WeatheringStairBlock(_full[stage].DefaultBlockState, (CopperStage)stage),
                MakeSettings(stage).TicksRandomly());
        for (int stage = 0; stage < s_prefixes.Length; stage++)
            _waxedFull[stage] = BuildingBlocks.Add(GetWaxedName(stage) + "s", new Block(Material.Metal),
                MakeSettings(stage));
        for (int stage = 0; stage < s_prefixes.Length; stage++)
            _waxedSlabs[stage] = BuildingBlocks.AddSlab(GetWaxedName(stage) + "_slab", _waxedFull[stage],
                MakeSettings(stage));
        for (int stage = 0; stage < s_prefixes.Length; stage++)
            _waxedStairs[stage] = BuildingBlocks.AddStairs(GetWaxedName(stage) + "_stairs", _waxedFull[stage],
                MakeSettings(stage));
        for (int stage = 0; stage < s_prefixes.Length; stage++)
            Link(GetBlocks(stage), stage);
    }

    internal string Texture { get; }
    internal static int StageCount => s_prefixes.Length;

    internal static string GetPrefix(int stage) => s_prefixes[stage];

    internal Block[] GetBlocks(int stage)
    {
        return new[]
        {
            _full[stage], _slabs[stage], _slabs[stage].Double, _stairs[stage], _waxedFull[stage], _waxedSlabs[stage],
            _waxedSlabs[stage].Double, _waxedStairs[stage]
        };
    }

    private void Link(Block[] blocks, int stage)
    {
        int shapes = blocks.Length / 2;
        Block[] older = stage + 1 < s_prefixes.Length ? GetBlocks(stage + 1) : null;
        for (int shape = 0; shape < shapes; shape++)
        {
            CopperAging.LinkWax(blocks[shape], blocks[shapes + shape]);
            if (older != null)
                CopperAging.LinkStages(blocks[shape], older[shape]);
        }
    }

    private string GetName(int stage) => s_prefixes[stage] + "copper_" + _name;

    private string GetWaxedName(int stage) => "waxed_" + GetName(stage);

    private static ArcBlockSettings MakeSettings(int stage)
    {
        return ArcBlockSettings.Of(Material.Metal, GetColor((CopperStage)stage)).Strength(Hardness, Resistance)
            .Sounds(CreateSoundTypes.Copper).BreakByTool(ArcToolTags.Pickaxes, StoneLevel).BreakByHand(false);
    }

    private static MaterialColor GetColor(CopperStage stage)
    {
        return stage switch
        {
            CopperStage.Exposed => MaterialColor.TerracottaSilver,
            CopperStage.Weathered => MaterialColor.WarpedStem,
            CopperStage.Oxidized => MaterialColor.WarpedNylium,
            _ => MaterialColor.ColorOrange
        };
    }
}
