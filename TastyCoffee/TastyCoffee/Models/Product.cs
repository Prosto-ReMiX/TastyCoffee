
namespace TastyCoffee.Models
{
    public class Product
    {
        public int Id { get; set; }

        /// <summary>
        /// Свойство отражающее название продукта
        /// </summary>
        public string Name { get; set; }

        public string Characteristics { get; set; }

        public int CategoryId { get; set; }
    }
}
