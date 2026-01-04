using RestaurantPOS.Data;

namespace RestaurantPOS.Services;

public static class BackupService
{
    public static string BackupToFolder(string folder)
    {
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var src = Db.DbPath;
        if (!File.Exists(src))
            throw new Exception("Database not found: " + src);

        var name = $"restaurant_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db";
        var dest = Path.Combine(folder, name);

        File.Copy(src, dest, overwrite: false);
        return dest;
    }

    public static void RestoreFromFile(string backupFile)
    {
        if (!File.Exists(backupFile))
            throw new Exception("Backup not found: " + backupFile);

        var dest = Db.DbPath;

        // Safety copy
        if (File.Exists(dest))
        {
            var safety = Path.Combine(Path.GetDirectoryName(dest)!, $"restaurant_before_restore_{DateTime.Now:yyyyMMdd_HHmmss}.db");
            File.Copy(dest, safety, overwrite: false);
        }

        File.Copy(backupFile, dest, overwrite: true);
    }
}
