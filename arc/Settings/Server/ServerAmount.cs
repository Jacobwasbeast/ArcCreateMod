using System;
using System.Globalization;
using Arc.Api.Configuration;
using Arc.Api.Networking;

namespace ArcCreate.Settings.Server;

internal sealed class ServerAmount : IServerSetting
{
    private readonly string _name;
    private readonly float _usual;
    private readonly float _least;
    private readonly float _most;
    private readonly Action<float> _changed;

    internal ServerAmount(string name, float usual, float least, float most, Action<float> changed = null)
    {
        _name = name;
        _usual = usual;
        _least = least;
        _most = most;
        _changed = changed;
        Value = usual;
    }

    internal float Value { get; private set; }

    public bool Load(ModSettings file)
    {
        string text = file.GetString(_name, null);
        Set(text != null &&
            float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float value) &&
            value >= _least && value <= _most
            ? value
            : _usual);
        if (text != null)
            return false;
        file.Set(_name, _usual.ToString(CultureInfo.InvariantCulture));
        return true;
    }

    public void Write(PacketByteBuf buffer) => buffer.WriteFloat(Value);

    public void Read(PacketByteBuf buffer)
    {
        float value = buffer.ReadFloat();
        Set(value >= _least && value <= _most ? value : _usual);
    }

    private void Set(float value)
    {
        Value = value;
        _changed?.Invoke(value);
    }
}
