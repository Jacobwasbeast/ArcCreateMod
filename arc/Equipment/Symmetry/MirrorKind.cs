using System;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Equipment.Symmetry;

internal sealed class MirrorKind
{
    private const float QuarterTurn = 90.0f;
    private const float EighthTurn = 45.0f;
    private const float DiagonalStart = 22.0f;
    private const float DiagonalEnd = EighthTurn + DiagonalStart;

    private readonly Func<Player, int> _facePlayer;

    private MirrorKind(string id, string name, Func<Player, int> facePlayer, params MirrorAlignment[] alignments)
    {
        Id = id;
        NameKey = "create.symmetry.mirror." + name;
        _facePlayer = facePlayer;
        Alignments = alignments;
    }

    internal static MirrorKind Plane { get; } = new("plane", "plane", FaceAcross,
        new MirrorAlignment("alongZ", 0.0f, new[] { Flip.AcrossZ }),
        new MirrorAlignment("alongX", QuarterTurn, new[] { Flip.AcrossX }));

    internal static MirrorKind Cross { get; } = new("cross_plane", "doublePlane", FaceCorner,
        new MirrorAlignment("orthogonal", 0.0f, new[] { Flip.AcrossX }, new[] { Flip.AcrossZ },
            new[] { Flip.AcrossZ, Flip.AcrossX }),
        new MirrorAlignment("diagonal", EighthTurn, new[] { Flip.FirstDiagonal }, new[] { Flip.SecondDiagonal },
            new[] { Flip.SecondDiagonal, Flip.FirstDiagonal }));

    internal static MirrorKind Triple { get; } = new("triple_plane", "triplePlane", player => 0,
        new MirrorAlignment("horizontal", 0.0f, new[] { Flip.AcrossX }, new[] { Flip.AcrossZ },
            new[] { Flip.AcrossZ, Flip.AcrossX }, new[] { Flip.FirstDiagonal },
            new[] { Flip.AcrossX, Flip.FirstDiagonal }, new[] { Flip.AcrossZ, Flip.FirstDiagonal },
            new[] { Flip.AcrossZ, Flip.AcrossX, Flip.FirstDiagonal }));

    internal static MirrorKind[] All { get; } = { Plane, Cross, Triple };

    internal string Id { get; }
    internal string NameKey { get; }
    internal MirrorAlignment[] Alignments { get; }

    internal static MirrorKind Find(string id)
    {
        foreach (MirrorKind kind in All)
            if (kind.Id == id)
                return kind;
        return null;
    }

    internal int GetAlignment(Player player) => _facePlayer(player);

    private static int FaceAcross(Player player) => player.GetDirection().Axis == DirectionAxis.Z ? 0 : 1;

    private static int FaceCorner(Player player)
    {
        float turn = MathF.Abs(player.YHeadRot % QuarterTurn);
        return turn > DiagonalStart && turn < DiagonalEnd ? 1 : 0;
    }
}
