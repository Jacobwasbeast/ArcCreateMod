using ArcCreate.Advancements;
using ArcCreate.Notices;
using ArcCreate.Settings;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Running;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Schedules;

internal static class Conductors
{
    private const string GivePrompt = "tooltip.arccreate.give_schedule";
    private const string TakePrompt = "tooltip.arccreate.take_schedule";
    private const string Messages = "create.schedule.";
    private const float DenyPitch = 0.5f;
    private const float PickupVolume = 0.2f;
    private const float SoundRange = 16.0f;

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, Entity entity,
        HitResult hit)
    {
        return entity is not Player && FindSides(entity) is { } sides &&
               Use(player, hand, (CarriageEntity)entity.GetVehicle(), sides)
            ? InteractionResult.Success
            : InteractionResult.Pass;
    }

    internal static bool Use(Player player, InteractionHand hand, CarriageEntity body, DriverSides sides)
    {
        if (hand != InteractionHand.MainHand || !SettingRights.MayChange(player) ||
            GetPrompt(player, body, sides) == null)
            return false;
        if (!player.Level.IsClientSide)
            Serve(player, body.Carriage.Train, sides);
        return true;
    }

    internal static string GetPrompt(Player player, Entity entity)
    {
        return entity is not Player && FindSides(entity) is { } sides
            ? GetPrompt(player, (CarriageEntity)entity.GetVehicle(), sides)
            : null;
    }

    internal static string GetPrompt(Player player, CarriageEntity body, DriverSides sides)
    {
        if (body.Carriage == null)
            return null;
        if (sides.IsAny && body.IsScheduled)
            return TakePrompt;
        return player.GetMainHandItem().GetItem() is ScheduleItem ? GivePrompt : null;
    }

    internal static DriverSides? FindSides(Entity entity)
    {
        return entity is LivingEntity && entity.GetVehicle() is CarriageEntity
        {
            Contraption: CarriageContraption contraption
        } && contraption.Seats.FindSeat(entity) is { } seat
            ? contraption.GetDriverSides(seat)
            : null;
    }

    private static void Serve(Player player, Train train, DriverSides sides)
    {
        ScheduleRunner runner = train.Runner;
        ItemInstance held = player.GetMainHandItem();
        if (!sides.IsAny)
        {
            Refuse(player, "non_controlling_seat");
        }
        else if (runner.Schedule is { })
        {
            if (runner.IsPaused && !runner.IsFinished)
            {
                runner.Resume();
                Confirm(player, "continued");
            }
            else if (!held.IsEmpty())
            {
                Refuse(player, "remove_with_empty_hand");
            }
            else
            {
                Take(player, runner);
            }
        }
        else if (ScheduleItem.Read(held) is { Steps.Count: > 0 } schedule)
        {
            runner.Follow(schedule, false);
            TrainAdvancements.Conductor.AwardTo(player);
            Confirm(player, "applied_to_train");
            if (!player.Abilities.Instabuild)
                held.Shrink(1);
        }
        else
        {
            Refuse(player, "no_stops");
        }
    }

    private static void Take(Player player, ScheduleRunner runner)
    {
        PlayerNotice.Tell(player, Messages +
            (runner.IsAutomatic ? "auto_removed_from_train" : "removed_from_train"));
        Play(player, SoundEvents.ItemPickup, PickupVolume, 1.0f + player.Level.Random.NextFloat());
        ItemInstance item = runner.GiveBack();
        if (!item.IsEmpty())
            player.Inventory.PlaceItemBackInInventory(player.Level, item);
    }

    private static void Confirm(Player player, string key)
    {
        PlayerNotice.Tell(player, Messages + key);
        Play(player, SoundEvents.NoteBell, 1.0f, 1.0f);
    }

    private static void Refuse(Player player, string key)
    {
        PlayerNotice.Tell(player, Messages + key);
        Play(player, SoundEvents.NoteBass, 1.0f, DenyPitch);
    }

    private static void Play(Player player, SoundEvent sound, float volume, float pitch)
    {
        player.Level.PlaySound(null, player.GetCommandSenderBlockPosition(), sound, SoundSource.Players, volume, pitch,
            SoundRange);
    }
}
