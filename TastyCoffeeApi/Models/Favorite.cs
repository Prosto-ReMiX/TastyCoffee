namespace TastyCoffeeApi.Models;

public class Favorite
{
    public int Id { get; set; }

    public OwnerType OwnerType { get; set; }

    public int OwnerId { get; set; }

    public int ProductId { get; set; }

    public Product? Product { get; set; }
}
