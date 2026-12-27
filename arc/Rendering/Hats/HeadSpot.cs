using ConsolesForever.Client.Models;
using ConsolesForever.Client.Models.Ambient;
using ConsolesForever.Client.Models.Animals;
using ConsolesForever.Client.Models.Animals.Water;
using ConsolesForever.Client.Models.Bosses;
using ConsolesForever.Client.Models.Golems;
using ConsolesForever.Client.Models.Illagers;
using ConsolesForever.Client.Models.Monsters;
using ConsolesForever.Client.Models.Villagers;
using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering.Hats;

internal readonly record struct HeadSpot(ModelPart Neck, ModelPart Head, float YoungScale, float YoungY, float YoungZ)
{
    private const float Pixel = 0.0625f;
    private const float HumanScale = 0.75f;
    private const float HumanY = 16.0f;
    private const float BigHeadScale = 1.5f / 2.7f;
    private const float HoglinScale = 1.5f / 1.9f;
    private const float FoalScale = 1.5f / 2.7272f;

    private HeadSpot(ModelPart neck, ModelPart head) : this(neck, head, 1.0f, 0.0f, 0.0f)
    {
    }

    private HeadSpot(ModelPart head, float youngScale, float youngY, float youngZ) : this(null, head, youngScale,
        youngY, youngZ)
    {
    }

    internal static HeadSpot? Find(Model model)
    {
        return model switch
        {
            LlamaModel => null,
            HumanoidModel human => new HeadSpot(human.Head, HumanScale, HumanY, 0.0f),
            QuadrupedModel beast => new HeadSpot(beast.Head, 1.0f, beast.YHeadOffs, beast.ZHeadOffs),
            VillagerModel villager => new HeadSpot(null, villager.Head),
            IllagerModel illager => new HeadSpot(null, illager.Head),
            CreeperModel creeper => new HeadSpot(null, creeper.Head),
            ChickenModel chicken => new HeadSpot(chicken.Head, 1.0f, 5.0f, 2.0f),
            WolfModel wolf => new HeadSpot(wolf.Head, 1.0f, 5.0f, 2.0f),
            OcelotModel cat => new HeadSpot(cat.Head, 0.75f, 10.0f, 4.0f),
            FoxModel fox => new HeadSpot(fox.Head, 0.75f, 8.0f, 3.35f),
            PandaModel panda => new HeadSpot(panda.Head, BigHeadScale, 23.0f, 4.8f),
            HoglinModel hoglin => new HeadSpot(hoglin.Head, HoglinScale, 8.0f, 6.0f),
            AbstractHorseModel horse => new HeadSpot(horse.Neck, FoalScale, 16.2f, 1.36f),
            BeeModel bee => new HeadSpot(bee.Bone, bee.Body),
            SpiderModel spider => new HeadSpot(null, spider.SpiderParts[0]),
            BlazeModel blaze => new HeadSpot(null, blaze.Head),
            BatModel bat => new HeadSpot(null, bat.Head),
            ParrotModel parrot => new HeadSpot(null, parrot.Head),
            PhantomModel phantom => new HeadSpot(phantom.PhantomParts[0], phantom.PhantomParts[5]),
            RavagerModel ravager => new HeadSpot(ravager.Neck, ravager.Head),
            VillagerGolemModel golem => new HeadSpot(null, golem.Head),
            SnowManModel golem => new HeadSpot(null, golem.Head),
            WitherBossModel wither => new HeadSpot(null, wither.Heads[0]),
            GhastModel ghast => new HeadSpot(null, ghast.Body),
            GuardianModel guardian => new HeadSpot(null, guardian.Head),
            EndermiteModel mite => new HeadSpot(null, mite.BodyParts[0]),
            SilverfishModel fish => new HeadSpot(null, fish.BodyParts[1]),
            SlimeModel slime => new HeadSpot(null, slime.Body),
            LavaSlimeModel slime => new HeadSpot(null, slime.BodyCubes[^1]),
            StriderModel strider => new HeadSpot(null, strider.Body),
            SquidModel squid => new HeadSpot(null, squid.Body),
            DolphinModel dolphin => new HeadSpot(dolphin.Body, dolphin.Head, 0.5f, 24.0f, 0.0f),
            FishModel fish => fish.Part4 == null
                ? new HeadSpot(null, fish.Part0)
                : new HeadSpot(fish.Part0, fish.Part4),
            _ => null
        };
    }

    internal void MoveThere(bool isYoung)
    {
        if (isYoung)
        {
            GlStateManager.Scalef(YoungScale, YoungScale, YoungScale);
            GlStateManager.Translatef(0.0f, YoungY * Pixel, YoungZ * Pixel);
        }

        Neck?.TranslateTo(Pixel);
        Head.TranslateTo(Pixel);
    }
}
