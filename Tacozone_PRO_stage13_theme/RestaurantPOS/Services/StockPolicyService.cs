namespace RestaurantPOS.Services;

public static class StockPolicyService
{
    // إذا True: يمنع البيع إذا المخزون غير كاف
    public static bool StrictStock()
        => string.Equals(SettingsService.Get("strict_stock", "1"), "1");

    public static void SetStrict(bool strict)
        => SettingsService.Set("strict_stock", strict ? "1" : "0");
}
