namespace TastyCoffeeApi.Models;

public class Image
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }

    public int? PackageFormatId { get; set; }

    public PackageFormat? PackageFormat { get; set; }

    public string ImagePath { get; set; } = string.Empty;

    public int ImageType { get; set; }
}
