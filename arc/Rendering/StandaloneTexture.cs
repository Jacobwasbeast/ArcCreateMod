using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class StandaloneTexture
{
    private readonly string _name;

    internal StandaloneTexture(string path) : this(CreateMod.Id + ":", path)
    {
    }

    private StandaloneTexture(string home, string path)
    {
        _name = home + "textures/" + path + ".png";
    }

    internal static StandaloneTexture OfGame(string path) => new("minecraft:", path);

    internal void Bind()
    {
        Textures textures = Minecraft.GetInstance().Textures;
        textures.Bind(textures.LoadTexture(TextureName.Unindexed, _name));
    }
}
