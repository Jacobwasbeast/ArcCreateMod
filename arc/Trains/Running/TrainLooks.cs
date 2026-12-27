namespace ArcCreate.Trains.Running;

internal static class TrainLooks
{
    internal const int Count = 3;

    internal static string GetKey(int look)
    {
        return look switch
        {
            1 => "arccreate.train.look.electric",
            2 => "arccreate.train.look.modern",
            _ => "arccreate.train.look.traditional"
        };
    }
}
