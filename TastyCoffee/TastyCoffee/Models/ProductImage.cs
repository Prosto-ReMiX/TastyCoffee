using SQLite;

namespace TastyCoffee.Models
{
    public enum ProductImageType
    {
        Beans
    }
    [Table("ProductImages")]
    public class ProductImage
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ImagePath { get; set; }

        public ProductImageType ImageType { get; set; }
    }
}
