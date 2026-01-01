using System.IO;
using System;
using System.Threading.Tasks;
using SQLite;
using MoneyManager.Models;
using Microsoft.Maui.Storage;
using System.Diagnostics;

namespace MoneyManager.Services
{
    public static class DatabaseService
    {
        static SQLiteAsyncConnection? _database;

        static async Task InitAsync()
        {
            if (_database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "moneymanager.db3");
            Debug.WriteLine($"Database path: {dbPath}");
            _database = new SQLiteAsyncConnection(dbPath);

            // Ensure table exists with the latest model schema
            await _database.CreateTableAsync<OnboardingUser>();

            // If the existing DB had an older schema, try to add missing columns.
            // Attempt each ALTER and log result so we can diagnose missing-column cases.
            try
            {
                await _database.ExecuteAsync("ALTER TABLE Users ADD COLUMN Password TEXT");
                Debug.WriteLine("ALTER TABLE: added Password column");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ALTER TABLE Password ignored: {ex.Message}");
            }

            try
            {
                await _database.ExecuteAsync("ALTER TABLE Users ADD COLUMN CreatedUtc TEXT");
                Debug.WriteLine("ALTER TABLE: added CreatedUtc column");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ALTER TABLE CreatedUtc ignored: {ex.Message}");
            }

            try
            {
                await _database.ExecuteAsync("ALTER TABLE Users ADD COLUMN PasswordUpdatedUtc TEXT");
                Debug.WriteLine("ALTER TABLE: added PasswordUpdatedUtc column");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"ALTER TABLE PasswordUpdatedUtc ignored: {ex.Message}");
            }
        }

        public static async Task<int> SaveUserAsync(OnboardingUser user)
        {
            await InitAsync();

            if (user.Id != 0)
                return await _database!.UpdateAsync(user);

            return await _database!.InsertAsync(user);
        }

        public static async Task<OnboardingUser?> GetUserByEmailAsync(string email)
        {
            await InitAsync();
            return await _database!.Table<OnboardingUser>()
                                   .Where(u => u.Email == email)
                                   .FirstOrDefaultAsync();
        }

        public static async Task<int> UpdatePasswordTimestampAsync(int userId, DateTime utc)
        {
            await InitAsync();
            var sql = "UPDATE Users SET PasswordUpdatedUtc = ? WHERE Id = ?";
            return await _database!.ExecuteAsync(sql, utc.ToString("o"), userId);
        }

        public static bool IsPasswordExpired(OnboardingUser user, int maxAgeDays = 30)
        {
            return (DateTime.UtcNow - user.PasswordUpdatedUtc).TotalDays > maxAgeDays;
        }
    }
}