using SQLite;
using System;

namespace MoneyManager.Models
{
    [Table("Users")]
    public class OnboardingUser
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Encrypted password stored as base64 (nonce+tag+ciphertext)
        public string Password { get; set; } = string.Empty;

        // UTC timestamps for record creation and password updates
        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;

        public DateTime PasswordUpdatedUtc { get; set; } = DateTime.UtcNow;
    }
}