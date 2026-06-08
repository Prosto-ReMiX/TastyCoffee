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

        [NotNull]
        public int VariantId { get; set; }

        [NotNull]
        public string ImagePath { get; set; }

        [NotNull]
        public VariantImageType ImageType { get; set; }
    }
}
