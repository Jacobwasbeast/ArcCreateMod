using Arc.Api.Networking;

namespace ArcCreate.Trains.Driving;

internal readonly record struct DriveStatus(float Speed, float Throttle, DrivePrompt Prompt, string Station,
    float Progress)
{
    internal void Write(PacketByteBuf buffer)
    {
        buffer.WriteFloat(Speed).WriteFloat(Throttle).WriteByte((int)Prompt).WriteString(Station)
            .WriteFloat(Progress);
    }

    internal static DriveStatus Read(PacketByteBuf buffer)
    {
        return new DriveStatus(buffer.ReadFloat(), buffer.ReadFloat(), (DrivePrompt)buffer.ReadUnsignedByte(),
            buffer.ReadString(), buffer.ReadFloat());
    }
}
