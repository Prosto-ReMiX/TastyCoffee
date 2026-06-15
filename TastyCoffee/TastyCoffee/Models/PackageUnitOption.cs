using SQLite;

namespace TastyCoffee.Models
{
    [Table("PackageUnits")]
    public class PackageUnitOption
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Name { get; set; }

        [NotNull]
        public string DisplayName { get; set; }
    }
}
