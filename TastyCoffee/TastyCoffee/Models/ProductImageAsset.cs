using SQLite;

namespace TastyCoffee.Models
{
    public enum ImageType
    {
        Product,
        Package,
        Additional
    }

    [Table("Images")]
    public class ProductImageAsset
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        [NotNull]
        public int ProductId { get; set; }

        [Indexed]
        public int? PackageFormatId { get; set; }

        [NotNull]
        public string ImagePath { get; set; }

        [NotNull]
        public ImageType ImageType { get; set; }
    }
}
