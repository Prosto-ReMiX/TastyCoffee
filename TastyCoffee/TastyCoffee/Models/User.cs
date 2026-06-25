
namespace TastyCoffee.Models
{
    public enum UserRole
    {
        Guest,
        User,
        Manager,
        Administrator
    }

    public class User
    {
        public int Id { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public UserRole Role { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string Password { get; set; }

        public int OrdersCount { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}
