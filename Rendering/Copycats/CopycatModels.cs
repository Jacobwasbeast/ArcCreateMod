using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Decoration.Copycats;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Copycats;

internal static class CopycatModels
{
    private static readonly Identifier s_plain = new(CreateMod.Id, "block/copycat_base/block");

    internal static void Register()
    {
        ModelLoadingRegistry.Register(Load);
        BlockEntityRenderData.Register(CreateCopycats.CopycatType, copycat => copycat.Material);
        ColorProviderRegistry.Block.Register(GetTint, CreateCopycats.Step, CreateCopycats.ClearStep,
            CreateCopycats.Panel, CreateCopycats.ClearPanel);
    }

    private static void Load(ModelLoadingContext context)
    {
        var plain = new ModelVariant(s_plain);
        Block[] copycats =
        {
            CreateCopycats.Step, CreateCopycats.ClearStep, CreateCopycats.Panel, CreateCopycats.ClearPanel
        };
        foreach (Block copycat in copycats)
            context.RegisterVariantProvider(copycat, state => plain);
        var crops = CropSets.Make();
        bool isReady = false;
        context.ModifyAfterBake((variant, atlas, model) =>
        {
            if (!variant.Id.Equals(s_plain))
                return model;
            if (!isReady)
            {
                isReady = true;
                MaterialModels.Load(atlas);
            }

            return new CopycatModel(model, crops);
        });
    }

    private static int GetTint(BlockState state, LevelSource view, BlockPos? pos, int tintIndex)
    {
        if (pos is not { } place)
            return -1;
        BlockState material = CopycatLooks.GetMaterial(view, place);
        return Minecraft.GetInstance().BlockColors.GetColor(material, view, place, tintIndex);
    }
}
