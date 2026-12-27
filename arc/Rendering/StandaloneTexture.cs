using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class StandaloneTexture
{
    private readonly string _name;

    internal StandaloneTexture(string path)
    {
        _name = CreateMod.Id + ":textures/block/" + path + ".png";
    }

    internal void Bind()
    {
        Textures textures = Minecraft.GetInstance().Textures;
        textures.Bind(textures.LoadTexture(TextureName.Unindexed, _name));
    }
}
