using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace KarnelTravelGuide.Data;

/// <summary>
/// Creates the database on a new PC so the site runs straight after cloning.
/// On start-up: if KarnelTravelDB does not exist yet, runs Database/01_create_schema.sql
/// and Database/02_seed_data.sql. Database/04_more_places.sql, 05_place_images.sql, 06_more_place_photos.sql, 07_business_listings.sql and 08_feedback_replies.sql are run every time;
/// they only add rows or tables that are missing, so they never duplicate or overwrite data.
/// Existing databases are never dropped or reset.
/// </summary>
public static class DatabaseSetup
{
    public static void EnsureCreated(string connectionString, string contentRoot, ILogger logger)
    {
        var dbName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
        var folder = FindDatabaseFolder(contentRoot);
        if (folder == null)
        {
            logger.LogWarning("Database folder with the SQL scripts was not found; skipping automatic database setup.");
            return;
        }

        var master = new SqlConnectionStringBuilder(connectionString) { InitialCatalog = "master" }.ConnectionString;
        using var conn = new SqlConnection(master);
        conn.Open();

        bool exists;
        using (var check = new SqlCommand("SELECT DB_ID(@name)", conn))
        {
            check.Parameters.AddWithValue("@name", dbName);
            exists = check.ExecuteScalar() is not (null or DBNull);
        }

        if (!exists)
        {
            logger.LogInformation("Database {Db} not found: creating it from the SQL scripts in {Folder}.", dbName, folder);
            RunScript(conn, Path.Combine(folder, "01_create_schema.sql"));
            RunScript(conn, Path.Combine(folder, "02_seed_data.sql"));
        }

        // Scripts that are safe to run every time: they only add what is missing
        foreach (var name in new[] { "04_more_places.sql", "05_place_images.sql", "06_more_place_photos.sql", "07_business_listings.sql", "08_feedback_replies.sql" })
        {
            var extra = Path.Combine(folder, name);
            if (File.Exists(extra)) RunScript(conn, extra);
        }
    }

    /// <summary>Looks for the repo's Database folder next to or above the project folder.</summary>
    private static string? FindDatabaseFolder(string start)
    {
        for (var dir = new DirectoryInfo(start); dir != null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "Database");
            if (File.Exists(Path.Combine(candidate, "01_create_schema.sql"))) return candidate;
        }
        return null;
    }

    /// <summary>Runs a .sql file batch by batch (batches are separated by GO lines, like in SSMS).</summary>
    private static void RunScript(SqlConnection conn, string path)
    {
        var sql = File.ReadAllText(path);
        foreach (var batch in Regex.Split(sql, @"^\s*GO\s*;?\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(batch)) continue;
            using var cmd = new SqlCommand(batch, conn) { CommandTimeout = 120 };
            cmd.ExecuteNonQuery();
        }
    }
}
