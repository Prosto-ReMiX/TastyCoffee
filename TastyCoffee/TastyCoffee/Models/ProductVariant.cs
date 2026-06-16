
namespace TastyCoffee.Models
{
    public class ProductVariant
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int PackageFormatId { get; set; }

        public decimal Price { get; set; }

        public int QuantityInStock { get; set; }

        public int PackageValue { get; set; }

        public string PackageFormat { get; set; }

        public string PackageUnit { get; set; }

        public string PackageDescription =>
            $"{PackageValue} {PackageUnit}";
    }
}
