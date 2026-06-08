using SQLite;

namespace TastyCoffee.Models
{
    public enum ProductFormat
    {
        Beans,
        Drip,
        Capsules
    }

    public enum PackageUnit
    {
        Gram,
        Piece
    }

    [Table("ProductVariants")]
    public class ProductVariant
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public int ProductId { get; set; }

        public ProductFormat? Format { get; set; }

        [NotNull]
        public decimal Price { get; set; }

        [NotNull]
        public int QuantityInStock { get; set; }

        [NotNull]
        public int PackageValue { get; set; }

        [NotNull]
        public PackageUnit PackageUnit { get; set; }

        [Ignore]
        public string PackageDescription =>
            PackageUnit == PackageUnit.Gram
                ? $"{PackageValue} г"
                : $"{PackageValue} шт.";
    }
}
