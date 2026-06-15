using SQLite;

namespace TastyCoffee.Models
{
    [Table("ProductVariants")]
    public class ProductVariant
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public int ProductId { get; set; }

        [Indexed]
        [NotNull]
        public int PackageFormatId { get; set; }

        [NotNull]
        public decimal Price { get; set; }

        [NotNull]
        public int QuantityInStock { get; set; }

        [NotNull]
        public int PackageValue { get; set; }

        [Ignore]
        public string PackageFormat { get; set; }

        [Ignore]
        public string PackageUnit { get; set; }

        [Ignore]
        public string PackageDescription =>
            $"{PackageValue} {PackageUnit}";
    }
}
