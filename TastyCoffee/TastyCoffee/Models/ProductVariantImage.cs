using SQLite;

namespace TastyCoffee.Models
{
    public enum VariantImageType
    {
        Package,
        Additional
    }
    [Table("ProductVariantImages")]
    public class ProductVariantImage
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int VariantId { get; set; }

        public string ImagePath { get; set; }

        public VariantImageType ImageType { get; set; }
    }
}
