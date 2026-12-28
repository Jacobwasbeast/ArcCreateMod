using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Machines;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Burners;

public sealed class EmptyBurnerItem : BlockItem
{
    private const string Description = "item.create.empty_blaze_burner";
    private const string EntityIdTag = "id";
    private const float SoundRange = 16.0f;

    private static readonly Tag<Identifier> s_captured = TagRegistry.EntityType(
        new Identifier(CreateMod.Id, "blaze_burner_capturable"));

    public EmptyBurnerItem(BurnerBlock block) : base(block)
    {
    }

    public override string GetDescriptionId(int auxValue) => Description;

    public override string GetDescriptionId(ItemInstance itemInstance) => Description;

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (level.GetBlockEntity(pos) is not MobSpawnerBlockEntity spawner || !Spawns(spawner.Spawner))
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (!simulate)
            Fill(player, level, hand, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5);
        return InteractionResult.Success;
    }

    public override bool InteractEnemy(ItemInstance itemInstance, Player player, LivingEntity target,
        InteractionHand hand)
    {
        if (!s_captured.Contains(Identifier.Of(EntityIO.GetKey(target))))
            return false;
        Fill(player, target.Level, hand, target.X, target.Y, target.Z);
        if (!target.Level.IsClientSide)
            target.Remove();
        return true;
    }

    private static bool Spawns(BaseMobSpawner spawner)
    {
        if (spawner.SpawnPotentials.Count == 0)
            return IsCaptured(spawner.NextSpawnData);
        foreach (SpawnData data in spawner.SpawnPotentials)
            if (IsCaptured(data))
                return true;
        return false;
    }

    private static bool IsCaptured(SpawnData data)
    {
        string name = data.Tag.GetString(EntityIdTag);
        return name.Length > 0 && s_captured.Contains(new Identifier(name));
    }

    private static void Fill(Player player, Level level, InteractionHand hand, double x, double y, double z)
    {
        if (level.IsClientSide)
        {
            BurnerFlames.Capture(level, x, y, z);
            return;
        }

        level.PlaySound(null, x, y, z, SoundEvents.BlazeHurt, SoundSource.Hostile, 0.25f, 0.75f, SoundRange);
        level.PlaySound(null, x, y, z, SoundEvents.FireExtinguish, SoundSource.Hostile, 0.5f, 0.75f, SoundRange);
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.Abilities.Instabuild)
            held.Shrink(1);
        var filled = new ItemInstance(CreateMod.Burner);
        if (held.IsEmpty())
            player.SetItemInHand(hand, filled);
        else
            MachineItems.Give(player, level, filled);
    }
}
