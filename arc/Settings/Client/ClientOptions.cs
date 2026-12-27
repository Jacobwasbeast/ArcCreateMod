using System;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Options;
using Arc.Api.GameRules;
using Arc.Api.Util;
using ArcCreate.Fans;
using ArcCreate.Settings.Server;
using ConsolesForever.Client;
using SliderOption = Arc.Api.Client.Options.NumberOption;

namespace ArcCreate.Settings.Client;

internal static class ClientOptions
{
    private const float Percent = 100.0f;

    private static readonly SliderOption s_soundVolume = new(NameOf("ambient_volume"), 10, 0, 100, 5);
    private static readonly SliderOption s_fanParticles = new(NameOf("fan_particles"), 50, 0, 100, 10);
    private static readonly SliderOption s_filterDistance = new(NameOf("filter_distance"), 10, 1, 64);
    private static readonly ToggleOption s_turnsWithSeat = new(NameOf("turn_with_seat"), true);
    private static readonly SliderOption s_trainCamera = new(NameOf("train_camera"), 3, 1, 8);

    internal static float LoudestSound => s_soundVolume.Get(Pad) / Percent;
    internal static int FilterDistance => s_filterDistance.Get(Pad);
    internal static bool TurnsWithSeat => s_turnsWithSeat.Get(Pad);
    internal static int TrainCameraDistance => s_trainCamera.Get(Pad);

    private static int Pad => Math.Max(0, Minecraft.GetInstance().Player?.UserIndex ?? 0);

    internal static void Register()
    {
        ModOptions.Register(s_soundVolume);
        ModOptions.Register(s_fanParticles);
        ModOptions.Register(s_filterDistance);
        ModOptions.Register(s_turnsWithSeat);
        ModOptions.Register(s_trainCamera);
        AirCurrent.FindParticleChance = () => s_fanParticles.Get(Pad) / Percent;
        ClientPlayNetworking.RegisterGlobalReceiver(ServerSettings.Channel,
            (client, handler, buffer, sender) => ServerSettings.Read(buffer));
        Offer(WorldRules.Stress);
        Offer(WorldRules.StoresMinedItems);
        Offer(WorldRules.DropsReplacedBlocks);
        Offer(WorldRules.CartPickup);
        Offer(WorldRules.CartsInContainers);
        Offer(WorldRules.SpawnerMovement);
        Offer(WorldRules.ObsidianMovement);
        Offer(WorldRules.HarvestsYoungCrops);
        Offer(WorldRules.Replants);
        Offer(WorldRules.ForgivesDeployers);
        Offer(WorldRules.SeatsMonsters);
        Offer(WorldRules.PressesStacks);
        Offer(WorldRules.CutsStacks);
        Offer(WorldRules.EndlessFluids);
        Offer(WorldRules.FillsEndlessly);
        Offer(WorldRules.HosesPlaceFluid);
        Offer(WorldRules.PipesPlaceFluid);
        Offer(WorldRules.PrintsAir);
    }

    private static void Offer(GameRuleKey<bool> rule) => ModOptions.RegisterRule(CreateMod.Id, rule);

    private static void Offer(GameRuleKey<string> rule) => ModOptions.RegisterRule(CreateMod.Id, rule);

    private static Identifier NameOf(string name) => new(CreateMod.Id, name);
}
