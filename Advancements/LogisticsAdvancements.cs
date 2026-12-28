namespace ArcCreate.Advancements;

internal static class LogisticsAdvancements
{
    internal static Advancement Packager { get; private set; }
    internal static Advancement StockTicker { get; private set; }
    internal static Advancement Frogport { get; private set; }
    internal static Advancement TableClothShop { get; private set; }
    internal static Advancement FactoryGauge { get; private set; }
    internal static Advancement CardboardArmor { get; private set; }
    internal static Advancement PackageChuteThrow { get; private set; }

    internal static void Register()
    {
        var page = new AdvancementPage("logistics", "create:cardboard");
        page.AddCollected("cardboard", "create:cardboard");
        Packager = page.Add("packager", "create:packager");
        StockTicker = page.Add("stock_ticker", "create:stock_ticker");
        Frogport = page.Add("frogport", "create:package_frogport");
        TableClothShop = page.Add("table_cloth_shop", "create:red_table_cloth");
        FactoryGauge = page.Add("factory_gauge", "create:factory_gauge");
        CardboardArmor = page.Add("cardboard_armor", "create:cardboard_chestplate");
        PackageChuteThrow = page.AddHidden("package_chute_throw", "create:cardboard_package_12x12");
    }
}
