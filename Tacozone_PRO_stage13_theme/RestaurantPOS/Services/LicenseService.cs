namespace RestaurantPOS.Services;

public static class LicenseService
{
    // Simple offline key (يمكن تغييره لاحقاً)
    // في النسخة التجارية: استبدل هذا بنظام تفعيل حقيقي
    private const string MASTER_KEY = "RPOS-2026-PRO";

    public static bool IsActivated()
    {
        var key = SettingsService.Get("license_key", "").Trim();
        return string.Equals(key, MASTER_KEY, StringComparison.OrdinalIgnoreCase);
    }

    public static void SetKey(string key) => SettingsService.Set("license_key", key.Trim());

    public static string Hint() => "Default key for testing: RPOS-2026-PRO";
}
