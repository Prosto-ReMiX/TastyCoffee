namespace TastyCoffeeApi.Models;

public class Order
{
    public int Id { get; set; }

    public OwnerType OwnerType { get; set; }

    public int OwnerId { get; set; }

    public DateTime OrderDate { get; set; }

    public string Status { get; set; } = string.Empty;

    public decimal TotalPrice { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
