using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Sounds;

internal static class TrainSounds
{
    internal static SoundEvent Rumble { get; private set; }
    internal static SoundEvent Wheels { get; private set; }
    internal static SoundEvent MuffledWheels { get; private set; }
    internal static SoundEvent Arrival { get; private set; }
    internal static SoundEvent LowArrival { get; private set; }
    internal static SoundEvent Whistle { get; private set; }
    internal static SoundEvent LowWhistle { get; private set; }
    internal static SoundEvent WhistleEnd { get; private set; }
    internal static SoundEvent LowWhistleEnd { get; private set; }

    internal static void Register()
    {
        Rumble = CreateRegistry.AddSound("train");
        Wheels = CreateRegistry.AddSound("train2");
        MuffledWheels = CreateRegistry.AddSound("train3");
        Arrival = CreateRegistry.AddSound("whistle_train");
        LowArrival = CreateRegistry.AddSound("whistle_train_low");
        Whistle = CreateRegistry.AddSound("whistle_train_manual");
        LowWhistle = CreateRegistry.AddSound("whistle_train_manual_low");
        WhistleEnd = CreateRegistry.AddSound("whistle_train_manual_end");
        LowWhistleEnd = CreateRegistry.AddSound("whistle_train_manual_low_end");
        WhistlePackets.Register();
    }
}
