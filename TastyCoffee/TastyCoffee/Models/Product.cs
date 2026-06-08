using SQLite;

namespace TastyCoffee.Models
{
    [Table("Products")]
    public class Product
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// Свойство отражающее название продукта
        /// </summary>
        [NotNull]
        public string Name { get; set; }

        [NotNull]
        public string Characteristics { get; set; }

        [NotNull]
        public int CategoryId { get; set; }
    }
}
