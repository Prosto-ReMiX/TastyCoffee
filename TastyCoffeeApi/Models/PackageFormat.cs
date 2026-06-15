namespace TastyCoffeeApi.Models;

public class PackageFormat
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public int PackageUnitId { get; set; }

    public PackageUnit? PackageUnit { get; set; }

    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
}
