using Arc.Api.Client.Models;
using ConsolesForever.Client.Models;

namespace ArcCreate.Rendering;

internal abstract class WrappedModel : ContextualBlockModel
{
    protected WrappedModel(JavaBakedModel original)
        : base(original)
    {
        Display = original.Display;
    }
}
