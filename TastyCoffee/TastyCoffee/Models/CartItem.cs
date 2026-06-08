using SQLite;

namespace TastyCoffee.Models
{
    [Table("CartItems")]
    public class CartItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        [NotNull]
        public int UserId { get; set; }

        [Column("VariantId")]
        [Indexed]
        [NotNull]
        public int ProductVariantId { get; set; }

        [NotNull]
        public int Quantity { get; set; }
    }
}
