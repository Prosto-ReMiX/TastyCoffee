using Android.App;
using System.IO;
using System.Threading.Tasks;

namespace TastyCoffee.Droid.Services
{
    public static class DatabaseInitializerService
    {
        public static async Task<string> InitializeDatabaseAsync()
        {
            string dbName = "TastyCoffee.db";

            string dbPath = Path.Combine(
                System.Environment.GetFolderPath(
                    System.Environment.SpecialFolder.LocalApplicationData),
                dbName);

            if (!File.Exists(dbPath))
            {
                using var assetStream =
                    Application.Context.Assets.Open(dbName);

                using var fileStream =
                    File.Create(dbPath);

                await assetStream.CopyToAsync(fileStream);
            }

            return dbPath;
        }
    }
}