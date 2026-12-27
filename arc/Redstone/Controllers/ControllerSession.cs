using System;
using Arc.Api.Client.Networking;
using ArcCreate.Fluids;
using ArcCreate.Redstone.Links;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Client.Input;
using ConsolesForever.Platform;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Redstone.Controllers;

internal sealed class ControllerSession
{
    private const int KeepAliveTicks = 5;
    private const float StickPress = 0.5f;
    private const float EquipEase = 0.2f;
    private const float ButtonEase = 0.4f;
    private const float ClickVolume = 0.35f;
    private const float PressPitch = 0.75f;
    private const float ReleasePitch = 0.5f;
    private const float ClickRange = 16.0f;
    private const string BindKey = "arccreate.controller.bind_mode";
    private const string BoundKey = "create.linked_controller.key_bound";

    private static readonly ControllerSession[] s_sessions = { new(0), new(1), new(2), new(3) };

    private readonly int _pad;
    private readonly EasedLevel _equip = new(EquipEase);
    private readonly EasedLevel[] _buttons = new EasedLevel[ControllerButtons.Count];
    private int _pressed;
    private int _keepAlive;
    private bool _isUseHeld;

    private ControllerSession(int pad)
    {
        _pad = pad;
        _equip.Aim(0.0f);
        for (int button = 0; button < _buttons.Length; button++)
        {
            _buttons[button] = new EasedLevel(ButtonEase);
            _buttons[button].Aim(0.0f);
        }
    }

    internal ControllerMode Mode { get; private set; }
    internal BlockPos? Lectern { get; private set; }
    internal BlockPos Link { get; private set; }

    internal static ControllerSession Of(LocalPlayer player) => s_sessions[player.UserIndex];

    internal static void StopAll()
    {
        foreach (ControllerSession session in s_sessions)
            session.Reset();
    }

    internal float GetEquip(float partialTicks) => _equip.Get(partialTicks);

    internal float GetDepression(int button, float partialTicks) => _buttons[button].Get(partialTicks);

    internal bool IsNewUse()
    {
        bool isNew = !_isUseHeld;
        _isUseHeld = true;
        return isNew;
    }

    internal void Start(BlockPos? lectern)
    {
        Reset();
        Mode = ControllerMode.Active;
        Lectern = lectern;
    }

    internal void StartBinding(BlockPos link)
    {
        Reset();
        Mode = ControllerMode.Bind;
        Link = link;
        Show(L10N.GetString(BindKey));
    }

    internal void Stop(LocalPlayer player)
    {
        if (Mode == ControllerMode.Active && _pressed != 0)
            SendPress(player, _pressed, false);
        if (Lectern is { } lectern)
            ClientPlayNetworking.Send(player.PacketListener, ControllerPackets.Leave,
                Arc.Api.Networking.PacketByteBufs.Create().WriteBlockPos(lectern));
        Reset();
    }

    internal void Tick(LocalPlayer player, Input input)
    {
        _isUseHeld &= C4JInput.Instance.ButtonDown(_pad, (byte)ControllerActionId.Use);
        if (Mode != ControllerMode.Idle && !CanContinue(player))
            Stop(player);
        int pressed = Mode == ControllerMode.Idle ? 0 : ReadButtons();
        Animate(pressed);
        if (Mode == ControllerMode.Idle)
            return;
        if (Mode == ControllerMode.Active)
            Send(player, pressed);
        else
            Bind(player, pressed);
        _pressed = pressed;
        input.MovementReady = false;
        input.MoveStrafe = 0.0f;
        input.MoveForward = 0.0f;
        input.Up = input.Down = input.Left = input.Right = false;
        input.Jumping = false;
        input.Sneaking = false;
        input.Swimming = false;
    }

    private bool CanContinue(LocalPlayer player)
    {
        if (player.IsSpectator() || !player.IsAlive() || ConsoleUIController.Instance.GetMenuDisplayed(_pad))
            return false;
        if (Lectern is { } lectern)
            return player.Level.GetBlockEntity(lectern) is LecternControllerBlockEntity used && used.IsUsedBy(player);
        return !LinkedControllerItem.FindHeld(player).IsEmpty() &&
               (Mode != ControllerMode.Bind || player.Level.GetBlockEntity(Link) is RedstoneLinkBlockEntity);
    }

    private void Send(LocalPlayer player, int pressed)
    {
        if (_keepAlive > 0)
            _keepAlive--;
        int released = _pressed & ~pressed;
        int added = pressed & ~_pressed;
        if (released != 0)
        {
            SendPress(player, released, false);
            Click(player, ReleasePitch);
        }

        if (added != 0)
        {
            SendPress(player, added, true);
            Click(player, PressPitch);
            _keepAlive = KeepAliveTicks;
        }

        if (_keepAlive != 0 || pressed == 0)
            return;
        SendPress(player, pressed, true);
        _keepAlive = KeepAliveTicks;
    }

    private void Bind(LocalPlayer player, int pressed)
    {
        int added = pressed & ~_pressed;
        if (added == 0)
            return;

        int button = System.Numerics.BitOperations.TrailingZeroCount(added);
        ClientPlayNetworking.Send(player.PacketListener, ControllerPackets.Bind,
            ControllerPackets.WriteBind(button, Link));
        Show(L10N.GetString(BoundKey).Replace("%1$s", L10N.GetString(ControllerButtons.GetNameKey(button)),
            StringComparison.Ordinal));
        Mode = ControllerMode.Idle;
    }

    private int ReadButtons()
    {
        C4JInput device = C4JInput.Instance;
        float strafe = device.GetJoypadStickLX(_pad, true);
        float forward = device.GetJoypadStickLY(_pad, true);
        return Bit(forward > StickPress, 0) | Bit(forward < -StickPress, 1) | Bit(strafe < -StickPress, 2) |
               Bit(strafe > StickPress, 3) | Bit(device.ButtonDown(_pad, (byte)ControllerActionId.Jump), 4) |
               Bit(device.ButtonDown(_pad, (byte)ControllerActionId.Sneak), 5);
    }

    private void Animate(int pressed)
    {
        _equip.Aim(Mode == ControllerMode.Idle ? 0.0f : 1.0f);
        _equip.Tick();
        for (int button = 0; button < _buttons.Length; button++)
        {
            _buttons[button].Aim(ControllerButtons.IsDown(pressed, button) ? 1.0f : 0.0f);
            _buttons[button].Tick();
        }
    }

    private void Reset()
    {
        Mode = ControllerMode.Idle;
        Lectern = null;
        _pressed = 0;
        _keepAlive = 0;
    }

    private void SendPress(LocalPlayer player, int buttons, bool isPressed)
    {
        ClientPlayNetworking.Send(player.PacketListener, ControllerPackets.Press,
            ControllerPackets.WritePress(buttons, isPressed, Lectern));
    }

    private void Show(string text)
    {
        Minecraft.GetInstance().Gui.AddMessage(text, _pad, false, false, false, true);
    }

    private static void Click(LocalPlayer player, float pitch)
    {
        player.Level.PlayLocalSound(player.X, player.Y, player.Z, SoundEvents.ItemframeAddItem, SoundSource.Blocks,
            ClickVolume, pitch, false, ClickRange);
    }

    private static int Bit(bool isDown, int button) => isDown ? 1 << button : 0;
}
