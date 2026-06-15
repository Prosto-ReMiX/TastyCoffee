namespace TastyCoffeeApi.Models;

public class ProductVariant
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public int PackageFormatId { get; set; }

    public PackageFormat? PackageFormat { get; set; }

    public decimal Price { get; set; }

    public int PackageValue { get; set; }

    public int QuantityInStock { get; set; }
}
