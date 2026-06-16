
namespace TastyCoffee.Models
{
    public enum ImageType
    {
        Product,
        Package,
        Additional
    }

    public class ProductImageAsset
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int? PackageFormatId { get; set; }

        public string ImagePath { get; set; }

        public ImageType ImageType { get; set; }
    }
}
