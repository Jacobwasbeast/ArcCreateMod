using System;
using ArcCreate.Gauges;
using ArcCreate.Settings.Server;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Materials.Legends;

internal sealed class ChromaticCompoundItem : Item, IDroppedItem
{
    private const string LightTag = "CollectingLight";
    private const int StackSize = 16;
    private const int VoidDepth = -10;
    private const int ExtraGlintRoll = 20;
    private const int Reach = 3;
    private const int Opaque = 15;
    private const int DimBar = 0x413C69;
    private const int BrightBar = 0xFFFFFF;
    private const float EatChance = 0.5f;
    private const float EyeHeight = 0.5f;
    private const double GlintSpeed = 0.2;
    private const double RadianceRise = 0.25;
    private const double SteelRise = 3.0 / 50.0;
    private const double RisePerBlock = 1.0 / 50.0;

    internal ChromaticCompoundItem()
    {
        SetMaxStackSize(StackSize);
    }

    public override bool IsBarVisible(ItemInstance item) => GetLight(item) > 0;

    public override int GetBarWidth(ItemInstance item) => (int)MathF.Round(GetFill(item) * MaxBarWidth);

    public override int GetBarColour(ItemInstance item) => ColourMix.Mix(DimBar, BrightBar, GetFill(item));

    public override Rarity GetRarity(ItemInstance itemInstance) => Rarity.Uncommon;

    public void TickDropped(ItemEntity entity)
    {
        if (entity.Level.IsClientSide)
            Glint(entity);
        else if (entity.Y < 0.0 && entity.Y - entity.Yd < VoidDepth && RecipeSettings.MakesShadowSteel.IsOn)
            Become(entity, CreateMaterials.ShadowSteel, SteelRise + entity.FallDistance * RisePerBlock);
        else if (RecipeSettings.MakesRadiance.IsOn)
            SeekLight(entity);
    }

    private static int GetLight(ItemInstance stack) => stack.Tag?.GetInt(LightTag) ?? 0;

    private static float GetFill(ItemInstance stack)
    {
        return Math.Min(GetLight(stack) / (float)RecipeSettings.LightForRadiance.Value, 1.0f);
    }

    private static void Become(ItemEntity entity, Item item, double rise)
    {
        entity.SetItem(new ItemInstance(item, entity.GetItem().GetCount(), 0));
        entity.Yd = rise;
        entity.HasImpulse = true;
        LegendItem.ShowBirth(entity.Level, entity);
    }

    private static void SeekLight(ItemEntity entity)
    {
        Level level = entity.Level;
        if (GetLight(entity.GetItem()) >= RecipeSettings.LightForRadiance.Value || IsInBeam(entity))
        {
            Become(entity, CreateMaterials.RefinedRadiance, entity.Yd + RadianceRise);
            return;
        }

        Random random = level.Random;
        if (random.NextFloat() > EatChance)
            return;
        var pos = new BlockPos(entity.X + Spread(random), entity.Y + Spread(random), entity.Z + Spread(random));
        if (!IsEdible(entity, pos))
            return;
        Feed(entity);
        level.DestroyBlock(pos, false);
    }

    private static double Spread(Random random) => (random.NextFloat() * 2.0 - 1.0) * Reach;

    private static bool IsEdible(ItemEntity entity, BlockPos pos)
    {
        Level level = entity.Level;
        BlockState state = level.GetBlockState(pos);
        Block block = state.GetBlock();
        return block.GetLightEmission(state) > 0 && block != Blocks.Beacon &&
               block.GetDestroySpeed(state, level, pos) >= 0.0f &&
               Sight.Reaches(level, Vec3.NewTemp(entity.X, entity.Y + EyeHeight, entity.Z), pos);
    }

    private static void Feed(ItemEntity entity)
    {
        ItemInstance stack = entity.GetItem().Copy();
        ItemInstance fed = stack.Split(1);
        CompoundTag tag = fed.Tag ?? new CompoundTag();
        tag.PutInt(LightTag, GetLight(fed) + 1);
        fed.SetTag(tag);
        if (stack.IsEmpty())
        {
            entity.SetItem(fed);
            entity.Age = 0;
            return;
        }

        entity.SetItem(stack);
        entity.Age = 0;
        var glowing = new ItemEntity(entity.Level, entity.X, entity.Y, entity.Z, fed)
        {
            Xd = entity.Xd,
            Yd = entity.Yd,
            Zd = entity.Zd
        };
        glowing.SetDefaultPickUpDelay();
        entity.Level.AddEntity(glowing);
    }

    private static bool IsInBeam(ItemEntity entity)
    {
        Level level = entity.Level;
        var pos = new BlockPos(entity);
        int top = Math.Min(pos.Y, level.GetHeightmapHeight(pos.X, pos.Z));
        for (int y = top; y >= 0; y--)
        {
            var below = new BlockPos(pos.X, y, pos.Z);
            BlockState state = level.GetBlockState(below);
            Block block = state.GetBlock();
            if (block == Blocks.Beacon)
                return level.GetBlockEntity(below) is BeaconBlockEntity { BeamSections.Count: > 0 };
            if (block.LightBlock >= Opaque && block != Blocks.Bedrock)
                return false;
        }

        return false;
    }

    private static void Glint(ItemEntity entity)
    {
        Random random = entity.Level.Random;
        if (random.NextInt(RecipeSettings.LightForRadiance.Value + ExtraGlintRoll) >= GetLight(entity.GetItem()))
            return;
        double x = Spread(random);
        double y = Spread(random);
        double z = Spread(random);
        double along = -GlintSpeed / Math.Max(Math.Sqrt(x * x + y * y + z * z), GlintSpeed);
        entity.Level.AddParticle(ParticleType.ParticleEndRod, entity.X + x, entity.Y + y, entity.Z + z, x * along,
            y * along, z * along, Array.Empty<int>());
    }
}
