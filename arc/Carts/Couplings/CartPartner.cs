using Arc.Api.Attachments;
using Arc.Api.Util;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Carts.Couplings;

internal static class CartPartner
{
    private static AttachmentType<int> s_type;

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<int>(new Identifier(CreateMod.Id, "cart_partner"))
            .Synced((buffer, id) => buffer.WriteVarInt(id), buffer => buffer.ReadVarInt()).Register();
    }

    internal static Minecart Find(Entity holder)
    {
        return holder.Attachments().Has(s_type)
            ? holder.Level.GetEntity(holder.Attachments().Get(s_type)) as Minecart
            : null;
    }

    internal static void Show(Entity holder, Minecart partner)
    {
        bool isShown = holder.Attachments().Has(s_type);
        if (partner == null)
        {
            if (isShown)
                holder.Attachments().Remove(s_type);
        }
        else if (!isShown || holder.Attachments().Get(s_type) != partner.Id)
        {
            holder.Attachments().Set(s_type, partner.Id);
        }
    }
}
