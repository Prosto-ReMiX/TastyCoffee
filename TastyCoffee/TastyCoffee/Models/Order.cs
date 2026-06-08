using SQLite;

namespace TastyCoffee.Models
{
    [Table("Orders")]
    public class Order
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        [NotNull]
        public int UserId { get; set; }

        [NotNull]
        public string OrderDate { get; set; }

        [NotNull]
        public string Status { get; set; }

        [NotNull]
        public decimal TotalPrice { get; set; }
    }
}
