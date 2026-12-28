namespace ArcCreate.Logistics.Filters;

internal static class FilterText
{
    internal const string AttributePrefix = "create.gui.attribute_filter.";
    private const string ListPrefix = "create.gui.filter.";
    private const string DescriptionSuffix = ".description";

    internal static string GetListKey(bool denies) => ListPrefix + (denies ? "deny_list" : "allow_list");

    internal static string GetDataKey(bool respectsData)
    {
        return ListPrefix + (respectsData ? "respect_data" : "ignore_data");
    }

    internal static string GetModeKey(AttributeMode mode)
    {
        return AttributePrefix + mode switch
        {
            AttributeMode.AllowAny => "allow_list_disjunctive",
            AttributeMode.AllowAll => "allow_list_conjunctive",
            _ => "deny_list"
        };
    }

    internal static string GetDescriptionKey(string key) => key + DescriptionSuffix;
}
