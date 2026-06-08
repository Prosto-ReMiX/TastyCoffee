using SQLite;

namespace TastyCoffee.Models
{
    public enum UserRole
    {
        Guest,
        User,
        Manager,
        Administrator
    }

    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(50)]
        public string FirstName { get; set; }

        [MaxLength(50)]
        public string LastName { get; set; }

        public UserRole Role { get; set; }

        [MaxLength(20)]
        public string Phone { get; set; }

        [MaxLength(100)]
        [Unique]
        public string Email { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }

        [MaxLength(100)]
        public string Password { get; set; }

        [Ignore]
        public string FullName => $"{FirstName} {LastName}";
    }
}
