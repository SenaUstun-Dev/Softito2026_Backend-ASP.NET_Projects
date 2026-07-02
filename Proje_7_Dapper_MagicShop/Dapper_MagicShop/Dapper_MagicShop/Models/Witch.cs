using System;

namespace Dapper_MagicShop.Models
{
    // Ortak özellikleri tutan ana Cadı sınıfımız
    public abstract class Witch
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; } // Login için
        public string Role { get; set; } // "Teacher" veya "Student"
        public int? AtelierId { get; set; }
        public DateTime CreatedAt { get; set; }

        public Atelier CurrentAtelier { get; set; }
        public string FullName => $"{FirstName} {LastName}";
    }
}