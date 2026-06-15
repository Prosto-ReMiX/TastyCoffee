using SQLite;

namespace TastyCoffee.Models
{
    [Table("PackageFormats")]
    public class PackageFormatOption
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Name { get; set; }

        [NotNull]
        public string DisplayName { get; set; }

        [Indexed]
        [NotNull]
        public int PackageUnitId { get; set; }
    }
}
