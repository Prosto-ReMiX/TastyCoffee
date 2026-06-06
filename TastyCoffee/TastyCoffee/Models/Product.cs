using SQLite;

[Table("Products")]
public class Product
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; }

    public string Characteristics { get; set; }

    public int CategoryId { get; set; }
}