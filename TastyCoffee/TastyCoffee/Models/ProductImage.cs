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

        [NotNull]
        public int ProductId { get; set; }

        [NotNull]
        public string ImagePath { get; set; }

        [NotNull]
        public ProductImageType ImageType { get; set; }
    }
}
