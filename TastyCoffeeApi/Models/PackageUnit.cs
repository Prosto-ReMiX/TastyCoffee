namespace TastyCoffeeApi.Models;

public class PackageUnit
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public ICollection<PackageFormat> PackageFormats { get; set; } = new List<PackageFormat>();
}
