using Arc.Api.Configuration;
using Arc.Api.Networking;

namespace ArcCreate.Settings.Server;

internal interface IServerSetting
{
    bool Load(ModSettings file);

    void Write(PacketByteBuf buffer);

    void Read(PacketByteBuf buffer);
}
