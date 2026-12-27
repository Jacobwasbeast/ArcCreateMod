using System.Collections.Generic;
using ArcCreate.Contraptions.Actors;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions;

internal static class ContraptionData
{
    private const string TypeTag = "Type";
    private const string PaletteTag = "Palette";
    private const string BlocksTag = "Blocks";
    private const string EntitiesTag = "BlockEntities";
    private const string IndexTag = "Index";
    private const string DataTag = "Data";
    private const string ClientDataTag = "ClientData";
    private const string ActorsTag = "Actors";
    private const string AnchorTag = "Anchor";
    private const string BoundsTag = "Bounds";
    private const string StalledTag = "Stalled";
    private const int CompoundTagType = 10;
    private const int DoubleTagType = 6;
    private const int IntsPerBlock = 2;
    private const int HalfBits = 16;
    private const int HalfMask = 0xFFFF;

    internal static CompoundTag Save(Contraption contraption, bool forClients)
    {
        contraption.Storage.Write();
        foreach (ActorContext actor in contraption.Actors)
            actor.Behaviour.BeforeSave(actor);
        var tag = new CompoundTag();
        tag.PutString(TypeTag, contraption.TypeId);
        tag.PutLong(AnchorTag, contraption.Anchor.CompressBlockPos());
        tag.PutBoolean(StalledTag, contraption.IsStalled);
        tag.Put(BoundsTag, SaveBounds(contraption.Bounds));
        Dictionary<BlockPos, int> indices = SaveBlocks(contraption, tag, forClients);
        var actors = new ListTag();
        foreach (ActorContext actor in contraption.Actors)
        {
            CompoundTag saved = actor.Save();
            saved.PutInt(IndexTag, indices[actor.Block.Pos]);
            actors.Add(saved);
        }

        tag.Put(ActorsTag, actors);
        if (!forClients)
            contraption.Glue.Save(tag);
        contraption.Seats.Save(tag, forClients);
        contraption.Switches.Save(tag);
        contraption.SaveDetails(tag);
        return tag;
    }

    internal static Contraption Load(CompoundTag tag, bool onClient)
    {
        Contraption contraption = ContraptionTypes.Create(tag.GetString(TypeTag));
        if (contraption == null)
            return null;
        contraption.Anchor = BlockPos.DecompressBlockPos(tag.GetLong(AnchorTag));
        contraption.IsStalled = tag.GetBoolean(StalledTag);
        ListTag bounds = tag.GetList(BoundsTag, DoubleTagType);
        contraption.Bounds = new AABB(bounds.GetDouble(0), bounds.GetDouble(1), bounds.GetDouble(2),
            bounds.GetDouble(3), bounds.GetDouble(4), bounds.GetDouble(5));
        BlockPos[] positions = LoadBlocks(contraption, tag);
        ListTag actors = tag.GetList(ActorsTag, CompoundTagType);
        for (int i = 0; i < actors.Size(); i++)
        {
            CompoundTag saved = actors.GetCompound(i);
            BlockPos pos = positions[saved.GetInt(IndexTag)];
            foreach (ActorContext actor in contraption.Actors)
                if (actor.Block.Pos == pos)
                    actor.Load(saved);
        }

        contraption.Glue.Load(tag);
        contraption.Seats.Load(tag, onClient);
        contraption.Switches.Load(tag);
        contraption.LoadDetails(tag);
        return contraption;
    }

    private static Dictionary<BlockPos, int> SaveBlocks(Contraption contraption, CompoundTag tag, bool forClients)
    {
        var indices = new Dictionary<BlockPos, int>();
        var palette = new Dictionary<BlockState, int>();
        var states = new ListTag();
        var entities = new ListTag();
        var packed = new int[contraption.Blocks.Count * IntsPerBlock];
        foreach (MovedBlock block in contraption.Blocks.Values)
        {
            if (!palette.TryGetValue(block.State, out int state))
            {
                state = palette.Count;
                palette.Add(block.State, state);
                states.Add(NbtUtils.WriteBlockState(block.State));
            }

            int index = indices.Count;
            indices.Add(block.Pos, index);
            packed[index * IntsPerBlock] = Pack(block.Pos.X, block.Pos.Z);
            packed[index * IntsPerBlock + 1] = Pack(block.Pos.Y, state);
            if (block.Data == null && block.ClientData == null)
                continue;
            var entity = new CompoundTag();
            entity.PutInt(IndexTag, index);
            if (block.ClientData != null)
                entity.Put(ClientDataTag, block.ClientData.Copy());
            if (!forClients && block.Data != null)
                entity.Put(DataTag, block.Data.Copy());
            entities.Add(entity);
        }

        tag.Put(PaletteTag, states);
        tag.PutIntArray(BlocksTag, packed);
        tag.Put(EntitiesTag, entities);
        return indices;
    }

    private static BlockPos[] LoadBlocks(Contraption contraption, CompoundTag tag)
    {
        ListTag savedStates = tag.GetList(PaletteTag, CompoundTagType);
        var states = new BlockState[savedStates.Size()];
        for (int i = 0; i < states.Length; i++)
            states[i] = NbtUtils.ReadBlockState(savedStates.GetCompound(i));
        int[] packed = tag.GetIntArray(BlocksTag);
        var entities = new CompoundTag[packed.Length / IntsPerBlock];
        ListTag savedEntities = tag.GetList(EntitiesTag, CompoundTagType);
        for (int i = 0; i < savedEntities.Size(); i++)
        {
            CompoundTag entity = savedEntities.GetCompound(i);
            entities[entity.GetInt(IndexTag)] = entity;
        }

        var positions = new BlockPos[entities.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            int across = packed[i * IntsPerBlock];
            int upAndState = packed[i * IntsPerBlock + 1];
            positions[i] = new BlockPos(across >> HalfBits, upAndState >> HalfBits, (int)(short)(across & HalfMask));
            contraption.Add(new MovedBlock(positions[i], states[upAndState & HalfMask], Part(entities[i], DataTag),
                Part(entities[i], ClientDataTag)));
        }

        return positions;
    }

    private static CompoundTag Part(CompoundTag entity, string name)
    {
        return entity != null && entity.Contains(name) ? entity.GetCompound(name) : null;
    }

    private static int Pack(int high, int low) => high << HalfBits | low & HalfMask;

    private static ListTag SaveBounds(AABB bounds)
    {
        var list = new ListTag();
        list.Add(new DoubleTag(bounds.MinX));
        list.Add(new DoubleTag(bounds.MinY));
        list.Add(new DoubleTag(bounds.MinZ));
        list.Add(new DoubleTag(bounds.MaxX));
        list.Add(new DoubleTag(bounds.MaxY));
        list.Add(new DoubleTag(bounds.MaxZ));
        return list;
    }
}
