using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Linear;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Pulleys;

internal sealed class PulleyGroup
{
    private const string LeaderTag = "MirrorParent";
    private const string FollowersTag = "MirrorChildren";
    private const int PartsPerPos = 3;

    private readonly List<BlockPos> _followers = new();

    internal BlockPos? Leader { get; set; }

    internal void Gather(Level level, TranslatingContraption contraption, BlockPos pulley, Func<BlockPos, bool> join)
    {
        foreach (BlockPos local in contraption.GetLeading(level, Direction.UP))
        {
            if (local.Y != 0)
                continue;
            BlockPos below = local + contraption.Origin;
            var pos = new BlockPos(below.X, pulley.Y, below.Z);
            if (pos != pulley && join(pos))
                _followers.Add(pos);
        }
    }

    internal List<BlockPos> Release()
    {
        var released = new List<BlockPos>(_followers);
        _followers.Clear();
        return released;
    }

    internal void Load(CompoundTag tag)
    {
        Leader = tag.Contains(LeaderTag) ? BlockPos.DecompressBlockPos(tag.GetLong(LeaderTag)) : null;
        _followers.Clear();
        int[] parts = tag.GetIntArray(FollowersTag);
        for (int i = 0; i + PartsPerPos <= parts.Length; i += PartsPerPos)
            _followers.Add(new BlockPos(parts[i], parts[i + 1], parts[i + 2]));
    }

    internal void Save(CompoundTag tag)
    {
        if (Leader is BlockPos leader)
            tag.PutLong(LeaderTag, leader.CompressBlockPos());
        if (_followers.Count == 0)
            return;
        int[] parts = new int[_followers.Count * PartsPerPos];
        for (int i = 0; i < _followers.Count; i++)
        {
            parts[i * PartsPerPos] = _followers[i].X;
            parts[i * PartsPerPos + 1] = _followers[i].Y;
            parts[i * PartsPerPos + 2] = _followers[i].Z;
        }

        tag.PutIntArray(FollowersTag, parts);
    }
}
