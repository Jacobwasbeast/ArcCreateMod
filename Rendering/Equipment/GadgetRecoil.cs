using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcCreate.Rendering.Equipment;

internal sealed class GadgetRecoil
{
    private const int Players = 4;
    private const int Hands = 2;
    private const float Start = 0.2f;
    private const float Decay = 0.8f;
    private const float Least = 0.01f;

    private static readonly GadgetRecoil[] s_all = MakeAll();

    private float _kick;
    private float _before;
    private bool _isFiring;

    internal bool HoldsStill => _isFiring || _kick > Least;

    internal static GadgetRecoil Of(int player, InteractionHand hand) => s_all[player * Hands + (int)hand];

    internal static void TickAll()
    {
        foreach (GadgetRecoil recoil in s_all)
        {
            recoil._before = recoil._kick;
            recoil._kick *= Decay;
        }
    }

    internal void Fire() => _isFiring = true;

    internal void Kick()
    {
        _kick = Start;
        _isFiring = false;
    }

    internal float Get(float partialTicks) => Mth.Lerp(_before, _kick, partialTicks);

    private static GadgetRecoil[] MakeAll()
    {
        var all = new GadgetRecoil[Players * Hands];
        for (int i = 0; i < all.Length; i++)
            all[i] = new GadgetRecoil();
        return all;
    }
}
