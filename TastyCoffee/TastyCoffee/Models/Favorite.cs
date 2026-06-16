
namespace TastyCoffee.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        public string OwnerType { get; set; }

        public int OwnerId { get; set; }

        public int ProductId { get; set; }
    }
}
