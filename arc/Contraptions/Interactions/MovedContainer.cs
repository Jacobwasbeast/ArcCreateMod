using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Logistics;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Menus;
using ConsolesForever.Network.Packets.Clientbound.Containers;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Contraptions.Interactions;

internal sealed class MovedContainer : JoinedInventory, IInteractionObject
{
    private const string NameKey = "create.contraptions.moving_container";
    private const string Place = "%1$s";
    private const double Reach = 8.0;
    private const float Volume = 0.75f;
    private const float Range = 16.0f;

    private readonly ContraptionEntity _entity;
    private readonly MovedBlock _block;
    private readonly ContainerInteraction _interaction;

    internal MovedContainer(ContraptionEntity entity, MovedBlock block, IReadOnlyList<CountedInventory> parts,
        ContainerInteraction interaction)
        : base(NameKey, parts, parts[0].Size)
    {
        _entity = entity;
        _block = block;
        _interaction = interaction;
    }

    private Vector3d Centre => _entity.ToWorld(Vector3d.CentreOf(_block.Pos), 1.0f);

    public AbstractContainerMenu CreateMenu(Inventory inventory, Player player)
    {
        return _interaction.MenuType == ClientboundContainerOpenPacket.Container
            ? new ChestMenu(inventory, this, player)
            : new TrapMenu(inventory, this);
    }

    public int GetTypeId(bool large) => _interaction.MenuType;

    public NameData GetNetworkNameData() => IInteractionObject.GetNetworkNameData(this);

    public override string GetName()
    {
        string block = L10N.GetString(_block.State.GetBlock().GetDescriptionId(-1));
        return L10N.GetString(NameKey).Replace(Place, block);
    }

    public override bool StillValid(Player player)
    {
        Vector3d centre = Centre;
        return !_entity.Removed && player.DistanceToSqr(centre.X, centre.Y, centre.Z) < Reach * Reach;
    }

    public override void StartOpen(Player player) => Play(player, _interaction.OpenSound);

    public override void StopOpen(Player player) => Play(player, _interaction.CloseSound);

    private void Play(Player player, SoundEvent sound)
    {
        if (sound != null && !player.IsSpectator())
            _entity.Level.PlaySound(null, Centre.ToBlockPos(), sound, SoundSource.Blocks, Volume, 1.0f, Range);
    }
}
