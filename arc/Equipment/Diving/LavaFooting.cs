using Arc.Api.Attachments;
using Arc.Api.Util;
using ConsolesForever.Entities;

namespace ArcCreate.Equipment.Diving;

internal static class LavaFooting
{
    private static readonly object s_firm = new();
    private static AttachmentType<object> s_type;

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<object>(new Identifier(CreateMod.Id, "lava_footing")).Register();
    }

    internal static bool Has(LivingEntity wearer) => wearer.Attachments().Has(s_type);

    internal static void Set(LivingEntity wearer, bool isFirm)
    {
        if (isFirm)
            wearer.Attachments().Set(s_type, s_firm);
        else
            wearer.Attachments().Remove(s_type);
    }
}
