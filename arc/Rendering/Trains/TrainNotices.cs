using System.Globalization;
using System.Text;
using Arc.Api.Networking;
using ArcCreate.Trains.Running;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Rendering.Trains;

internal static class TrainNotices
{
    private const string HeaderKey = "create.train.status";
    private const string HeaderStyle = "\u00a76";
    private const string BulletStyle = "\u00a77 - ";
    private const string GoodStyle = "\u00a7a";
    private const string BadStyle = "\u00a7c";

    internal static void Show(LocalPlayer player, PacketByteBuf buffer)
    {
        string name = buffer.ReadString();
        Say(player, HeaderStyle + Fill(HeaderKey, name));
        for (int count = buffer.ReadVarInt(); count > 0; count--)
        {
            TrainMessage message = TrainMessages.Read(buffer);
            Say(player, BulletStyle + (message.IsGood ? GoodStyle : BadStyle) + Fill(message.Key, message.Arguments));
        }
    }

    private static string Fill(string key, params string[] arguments)
    {
        var text = new StringBuilder(L10N.GetString(key));
        for (int i = 0; i < arguments.Length; i++)
            text.Replace("%" + (i + 1).ToString(CultureInfo.InvariantCulture) + "$s", arguments[i]);
        return text.ToString();
    }

    private static void Say(LocalPlayer player, string text)
    {
        Minecraft.GetInstance().Gui.AddMessage(text, player.UserIndex, false, false, false, true);
    }
}
