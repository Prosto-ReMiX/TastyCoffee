
namespace TastyCoffee.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string OwnerType { get; set; }

        public int OwnerId { get; set; }

        public string OrderDate { get; set; }

        public string Status { get; set; }

        public decimal TotalPrice { get; set; }
    }
}
