using Arc.Api.BlockEntities;
using Arc.Api.Event.Player;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ArcCreate.Arms;
using ArcCreate.Contraptions.Movement;
using ArcCreate.Crafters;
using ArcCreate.Deployers;
using ArcCreate.Drills;
using ArcCreate.Kinetics;
using ArcCreate.Saws;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using static ArcCreate.CreateRegistry;

namespace ArcCreate;

internal static class CreateMachines
{
    private const float Hardness = 1.5f;
    private const float Resistance = 6.0f;
    private const float DrillImpact = 4.0f;
    private const float SawImpact = 4.0f;
    private const float DeployerImpact = 4.0f;
    private const float CrafterImpact = 2.0f;
    private const float ArmImpact = 2.0f;
    private const float GoldHardness = 3.0f;

    internal static BlockEntityType<DrillBlockEntity> DrillType { get; private set; }
    internal static BlockEntityType<SawBlockEntity> SawType { get; private set; }
    internal static BlockEntityType<DeployerBlockEntity> DeployerType { get; private set; }
    internal static BlockEntityType<CrafterBlockEntity> CrafterType { get; private set; }
    internal static BlockEntityType<ArmBlockEntity> ArmType { get; private set; }

    internal static void Register()
    {
        DrillBlock drill = AddMachine("mechanical_drill", SoundType.Stone,
            new DrillBlock { StressImpact = DrillImpact });
        AddItem("mechanical_drill", new AlignedItem(drill));
        SawBlock saw = AddMachine("mechanical_saw", SoundType.Stone, new SawBlock { StressImpact = SawImpact });
        AddItem("mechanical_saw", new AlignedItem(saw));
        DeployerBlock deployer = AddMachine("deployer", SoundType.Stone,
            new DeployerBlock { StressImpact = DeployerImpact });
        BlockMovement.Register(drill, new FrontedMovement());
        BlockMovement.Register(saw, new FrontedMovement());
        AddItem("deployer", new DeployerItem(deployer));
        CrafterBlock crafter = AddMachine("mechanical_crafter", SoundType.Metal,
            new CrafterBlock { StressImpact = CrafterImpact }, GoldHardness);
        AddItem("mechanical_crafter", new KineticItem(crafter));
        ArmBlock arm = AddMachine("mechanical_arm", SoundType.Metal, new ArmBlock { StressImpact = ArmImpact },
            GoldHardness);
        AddItem("mechanical_arm", new ArmItem(arm));
        DrillType = AddType("drill", () => new DrillBlockEntity(), drill);
        SawType = AddType("saw", () => new SawBlockEntity(), saw);
        DeployerType = AddType("deployer", () => new DeployerBlockEntity(), deployer);
        CrafterType = AddType("mechanical_crafter", () => new CrafterBlockEntity(), crafter);
        ArmType = AddType("mechanical_arm", () => new ArmBlockEntity(), arm);
        CrafterRecipes.Register();
        ArmPackets.Register();
        UseBlockCallback.Event.Register((player, level, hand, hit) =>
            level.IsClientSide ? InteractionResult.Pass : ArmItem.KeepBlock(player, level, hand, hit));
    }

    private static T AddMachine<T>(string name, SoundType sounds, T block, float hardness = Hardness) where T : Block
    {
        return AddBlock(name, block, ArcBlockSettings.Of(block.Material).Strength(hardness, Resistance).Sounds(sounds)
            .NonOpaque().BreakByTool(ArcToolTags.Pickaxes).BreakByTool(ArcToolTags.Axes).BreakByHand(false));
    }
}
