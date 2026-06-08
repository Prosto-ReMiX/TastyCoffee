using SQLite;

namespace TastyCoffee.Models
{
    [Table("OrderItems")]
    public class OrderItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        [NotNull]
        public int OrderId { get; set; }

        [Column("VariantId")]
        [Indexed]
        [NotNull]
        public int ProductVariantId { get; set; }

        [NotNull]
        public int Quantity { get; set; }

        [NotNull]
        public decimal Price { get; set; }
    }
}
