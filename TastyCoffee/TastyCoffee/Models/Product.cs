using SQLite;

namespace TastyCoffee.Models
{
    [Table("Products")]
    public class Product
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        [MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(1000)]
        public string Description { get; set; }

        [NotNull]
        public double Price { get; set; }

        /// <summary>
        /// Вес в граммах
        /// </summary>
        public int Weight { get; set; }

        /// <summary>
        /// Путь к изображению товара
        /// </summary>
        [MaxLength(255)]
        public string ImagePath { get; set; }

        /// <summary>
        /// Внешний ключ на категорию
        /// </summary>
        [Indexed]
        public int CategoryId { get; set; }

        /// <summary>
        /// Удобное свойство для отображения цены
        /// </summary>
        [Ignore]
        public string PriceString => $"{Price:F2} ₽";
    }
}