using System;
using Arc.Api.Client.Event.Player;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcCreate.Fluids;
using ArcCreate.Inputs;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Sounds;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Input;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Platform;

namespace ArcCreate.Trains.Driving;

internal sealed class DriveSession
{
    internal const int Notches = 18;
    private const float SpeedEase = 0.5f;
    private const float ThrottleEase = 0.75f;
    private const float SpeedLift = 0.05f;
    private const float LeastChange = 0.001f;
    private const int PromptTicks = 30;
    private const int PromptRoom = 17;
    private const float PromptEase = 0.5f;

    private static readonly DriveSession[] s_sessions = { new(0), new(1), new(2), new(3) };

    private readonly int _pad;
    private readonly EasedLevel _speed = new(SpeedEase);
    private readonly EasedLevel _throttle = new(ThrottleEase);
    private readonly EasedLevel _promptWidth = new(PromptEase);
    private int _body;
    private int _untilPress;
    private int _untilThrottle;
    private int _promptTicks;
    private int _untilWhistle;
    private bool _isWhistling;
    private float? _chosenThrottle;

    private DriveSession(int pad)
    {
        _pad = pad;
        _speed.Aim(0.0f);
        _throttle.Aim(1.0f);
        _promptWidth.Aim(0.0f);
    }

    internal bool IsDriving { get; private set; }
    internal CarriageEntity Body { get; private set; }
    internal BlockPos Controls { get; private set; }
    internal int Buttons { get; private set; }
    internal DriveStatus Status { get; private set; }
    internal bool HasWhistle => Body?.Carriage is { } carriage && TrainWhistle.Find(carriage.Train) != null;

    internal static void Register()
    {
        MovementInputCallback.Event.Register((player, input) => Of(player).Tick(player, input));
        ClientPreAttackCallback.Event.Register((player, clicked) =>
            Of(player) is { IsDriving: true, HasWhistle: true });
    }

    internal static DriveSession Of(LocalPlayer player) => s_sessions[player.UserIndex];

    internal static DriveSession Of(int pad) => s_sessions[pad];

    internal static DriveSession Find(CarriageEntity body, BlockPos controls)
    {
        foreach (DriveSession session in s_sessions)
            if (session.IsDriving && session.Body == body && session.Controls.Equals(controls))
                return session;
        return null;
    }

    internal float GetSpeed(float partialTicks) => _speed.Get(partialTicks);

    internal float GetThrottle(float partialTicks) => _throttle.Get(partialTicks);

    internal float GetPromptWidth(float partialTicks) => _promptWidth.Get(partialTicks);

    internal void Start(int body, BlockPos controls)
    {
        Stop();
        IsDriving = true;
        _body = body;
        Controls = controls;
        Status = new DriveStatus(0.0f, 1.0f, DrivePrompt.None, string.Empty, 0.0f);
    }

    internal void Stop()
    {
        IsDriving = false;
        Body = null;
        Buttons = 0;
        _chosenThrottle = null;
        _untilPress = 0;
        _promptTicks = 0;
        _isWhistling = false;
    }

    internal void Receive(DriveStatus status)
    {
        if (status.Prompt != DrivePrompt.None)
            _promptTicks = PromptTicks;
        else if (_promptTicks > 0 && Status.Prompt is DrivePrompt.Arrived or DrivePrompt.Departing)
            status = status with { Prompt = Status.Prompt, Station = Status.Station };
        Status = status;
    }

    private void Tick(LocalPlayer player, Input input)
    {
        if (!IsDriving)
            return;
        Body = player.Level.GetEntity(_body) as CarriageEntity;
        if (Body is not { Removed: false } || !player.IsAlive() || player.IsSpectator() ||
            ConsoleUIController.Instance.GetMenuDisplayed(_pad))
        {
            Send(player, DrivePackets.Leave, PacketByteBufs.Create());
            Stop();
            return;
        }

        if (_promptTicks > 0 && --_promptTicks == 0)
            Status = Status with { Prompt = DrivePrompt.None };
        Press(player);
        ChangeThrottle(player);
        BlowWhistle(player);
        float shown = Math.Clamp(Status.Speed + SpeedLift, 0.0f, 1.0f);
        _speed.Aim((int)(shown * Notches) / (float)Notches);
        _speed.Tick();
        _throttle.Aim(_chosenThrottle ?? Status.Throttle);
        _throttle.Tick();
        _promptWidth.Aim(Status.Prompt == DrivePrompt.None ? 0.0f : DrivePrompts.Measure(Status) + PromptRoom);
        _promptWidth.Tick();
        MoveButtons.Take(input);
    }

    internal void Scroll(int notches) =>
        Choose((_chosenThrottle ?? Status.Throttle) + notches / (float)Notches);

    internal void Choose(float throttle) => _chosenThrottle = Math.Clamp(throttle, 1.0f / Notches, 1.0f);

    private void Press(LocalPlayer player)
    {
        int buttons = MoveButtons.Read(_pad);
        if (buttons == Buttons && _untilPress-- > 0)
            return;
        Buttons = buttons;
        _untilPress = DrivePackets.Interval;
        Send(player, DrivePackets.Press, PacketByteBufs.Create().WriteByte(buttons));
    }

    private void ChangeThrottle(LocalPlayer player)
    {
        if (_chosenThrottle is not { } throttle)
            return;
        if (Math.Abs(throttle - Status.Throttle) < LeastChange)
        {
            _chosenThrottle = null;
            _untilThrottle = 0;
            return;
        }

        if (_untilThrottle-- > 0)
            return;
        _untilThrottle = DrivePackets.Interval;
        Send(player, DrivePackets.Throttle, PacketByteBufs.Create().WriteFloat(throttle));
    }

    private void BlowWhistle(LocalPlayer player)
    {
        bool isHeld = HasWhistle && IsWhistleHeld();
        if (isHeld == _isWhistling && (!isHeld || _untilWhistle-- > 0))
            return;
        _isWhistling = isHeld;
        _untilWhistle = WhistlePackets.Interval;
        Send(player, WhistlePackets.Request, PacketByteBufs.Create().WriteBoolean(isHeld));
    }

    private bool IsWhistleHeld()
    {
        C4JInput input = C4JInput.Instance;
        return input.ButtonDown(_pad, (byte)ControllerActionId.Action) ||
               input.UsesKeyboard(_pad) && input.ButtonDown(_pad, (byte)ControllerActionId.Sprint);
    }

    private static void Send(LocalPlayer player, Arc.Api.Util.Identifier channel, PacketByteBuf buffer)
    {
        ClientPlayNetworking.Send(player.PacketListener, channel, buffer);
    }
}
