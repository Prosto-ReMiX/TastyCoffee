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

        public int ProductId { get; set; }

        public ProductFormat? Format { get; set; }

        public decimal Price { get; set; }

        public int QuantityInStock { get; set; }

        // значение упаковки
        public int PackageValue { get; set; }

        // единица измерения
        public PackageUnit PackageUnit { get; set; }

        [Ignore]
        public string PackageDescription => PackageUnit == PackageUnit.Gram ? $"{PackageValue} г" : $"{PackageValue} шт.";
    }
}
