using System.Text;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Packages.Packagers;

internal static class SignAddress
{
    internal static string Find(Level level, BlockPos pos)
    {
        string address = "";
        foreach (Direction side in Direction.Values)
            if (level.GetBlockEntity(pos.Relative(side)) is SignBlockEntity sign && Read(sign) is { Length: > 0 } text)
                address = text;
        return address;
    }

    private static string Read(SignBlockEntity sign)
    {
        var text = new StringBuilder();
        foreach (string line in sign.Messages)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            if (text.Length > 0)
                text.Append(' ');
            text.Append(line.Trim());
        }

        return text.ToString();
    }
}
