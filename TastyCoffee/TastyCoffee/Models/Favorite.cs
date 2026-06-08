using SQLite;

namespace TastyCoffee.Models
{
    [Table("Favorites")]
    public class Favorite
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        [NotNull]
        public int UserId { get; set; }

        [Indexed]
        [NotNull]
        public int ProductId { get; set; }
    }
}
