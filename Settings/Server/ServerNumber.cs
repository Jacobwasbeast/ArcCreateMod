using System;
using Arc.Api.Configuration;
using Arc.Api.Networking;

namespace ArcCreate.Settings.Server;

internal sealed class ServerNumber : IServerSetting
{
    private readonly string _name;
    private readonly int _usual;
    private readonly int _least;
    private readonly int _most;

    internal ServerNumber(string name, int usual, int least, int most)
    {
        _name = name;
        _usual = usual;
        _least = least;
        _most = most;
        Value = usual;
    }

    internal int Value { get; private set; }

    public bool Load(ModSettings file)
    {
        Value = file.GetInt(_name, _usual, _least, _most);
        if (file.GetString(_name, null) != null)
            return false;
        file.Set(_name, _usual);
        return true;
    }

    public void Write(PacketByteBuf buffer) => buffer.WriteInt(Value);

    public void Read(PacketByteBuf buffer) => Value = Math.Clamp(buffer.ReadInt(), _least, _most);
}
