using ArcCreate.Fans.Treatments;
using ArcCreate.Settings.Server;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Fans;

internal sealed class AirProgress
{
    private const string TypeTag = "Type";
    private const string TimeTag = "Time";
    private const int ItemsPerStage = 16;
    private const int Done = -1;

    private readonly AirTreatment _treatment;
    private int _time;

    private AirProgress(AirTreatment treatment, int time)
    {
        _treatment = treatment;
        _time = time;
    }

    internal static AirProgress Start(AirTreatment treatment, ItemInstance stack)
    {
        return new AirProgress(treatment,
            treatment.Accepts(stack)
                ? KineticSettings.FanTreatmentTicks.Value * ((stack.GetCount() - 1) / ItemsPerStage + 1)
                : Done);
    }

    internal static AirProgress Finished(AirTreatment treatment) => new(treatment, Done);

    internal static AirProgress Load(CompoundTag tag)
    {
        return new AirProgress(AirTreatments.Find(tag.GetString(TypeTag)), tag.GetInt(TimeTag));
    }

    internal bool IsFrom(AirTreatment treatment) => _treatment == treatment;

    internal bool Advance()
    {
        if (_time == Done || _time-- > 0)
            return false;
        _time = Done;
        return true;
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutString(TypeTag, _treatment?.Name ?? "");
        tag.PutInt(TimeTag, _time);
    }
}
