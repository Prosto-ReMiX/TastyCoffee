
namespace TastyCoffee.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        public string OwnerType { get; set; }

        public int OwnerId { get; set; }

        public int ProductVariantId { get; set; }

        public int Quantity { get; set; }
    }
}
