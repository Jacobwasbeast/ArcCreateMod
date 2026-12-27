using Arc.Api.Configuration;
using Arc.Api.Networking;

namespace ArcCreate.Settings.Server;

internal sealed class ServerSwitch : IServerSetting
{
    private readonly string _name;
    private readonly bool _usual;

    internal ServerSwitch(string name, bool usual)
    {
        _name = name;
        _usual = usual;
        IsOn = usual;
    }

    internal bool IsOn { get; private set; }

    public bool Load(ModSettings file)
    {
        IsOn = file.GetBoolean(_name, _usual);
        if (file.GetString(_name, null) != null)
            return false;
        file.Set(_name, _usual);
        return true;
    }

    public void Write(PacketByteBuf buffer) => buffer.WriteBoolean(IsOn);

    public void Read(PacketByteBuf buffer) => IsOn = buffer.ReadBoolean();
}
