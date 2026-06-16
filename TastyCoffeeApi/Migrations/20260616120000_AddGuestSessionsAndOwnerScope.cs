using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TastyCoffeeApi.Migrations;

public partial class AddGuestSessionsAndOwnerScope : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "GuestSessions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SessionKey = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                LastSeenAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                IsConverted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                ConvertedUserId = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GuestSessions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<int>(
            name: "OwnerType",
            table: "Favorites",
            type: "int",
            nullable: false,
            defaultValue: 1);

        migrationBuilder.AddColumn<int>(
            name: "OwnerId",
            table: "Favorites",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("UPDATE Favorites SET OwnerType = 1, OwnerId = UserId WHERE UserId IS NOT NULL;");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Favorites");

        migrationBuilder.AddColumn<int>(
            name: "OwnerType",
            table: "CartItems",
            type: "int",
            nullable: false,
            defaultValue: 1);

        migrationBuilder.AddColumn<int>(
            name: "OwnerId",
            table: "CartItems",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("UPDATE CartItems SET OwnerType = 1, OwnerId = UserId WHERE UserId IS NOT NULL;");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "CartItems");

        migrationBuilder.AddColumn<int>(
            name: "OwnerType",
            table: "Orders",
            type: "int",
            nullable: false,
            defaultValue: 1);

        migrationBuilder.AddColumn<int>(
            name: "OwnerId",
            table: "Orders",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("UPDATE Orders SET OwnerType = 1, OwnerId = UserId WHERE UserId IS NOT NULL;");

        migrationBuilder.DropColumn(
            name: "UserId",
            table: "Orders");

        migrationBuilder.CreateIndex(
            name: "IX_GuestSessions_SessionKey",
            table: "GuestSessions",
            column: "SessionKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Favorites_OwnerType_OwnerId_ProductId",
            table: "Favorites",
            columns: new[] { "OwnerType", "OwnerId", "ProductId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CartItems_OwnerType_OwnerId_VariantId",
            table: "CartItems",
            columns: new[] { "OwnerType", "OwnerId", "VariantId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Orders_OwnerType_OwnerId",
            table: "Orders",
            columns: new[] { "OwnerType", "OwnerId" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Orders_OwnerType_OwnerId",
            table: "Orders");

        migrationBuilder.DropIndex(
            name: "IX_CartItems_OwnerType_OwnerId_VariantId",
            table: "CartItems");

        migrationBuilder.DropIndex(
            name: "IX_Favorites_OwnerType_OwnerId_ProductId",
            table: "Favorites");

        migrationBuilder.DropTable(
            name: "GuestSessions");

        migrationBuilder.AddColumn<int>(
            name: "UserId",
            table: "Favorites",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("UPDATE Favorites SET UserId = OwnerId WHERE OwnerType = 1;");

        migrationBuilder.DropColumn(
            name: "OwnerType",
            table: "Favorites");

        migrationBuilder.DropColumn(
            name: "OwnerId",
            table: "Favorites");

        migrationBuilder.AddColumn<int>(
            name: "UserId",
            table: "CartItems",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("UPDATE CartItems SET UserId = OwnerId WHERE OwnerType = 1;");

        migrationBuilder.DropColumn(
            name: "OwnerType",
            table: "CartItems");

        migrationBuilder.DropColumn(
            name: "OwnerId",
            table: "CartItems");

        migrationBuilder.AddColumn<int>(
            name: "UserId",
            table: "Orders",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("UPDATE Orders SET UserId = OwnerId WHERE OwnerType = 1;");

        migrationBuilder.DropColumn(
            name: "OwnerType",
            table: "Orders");

        migrationBuilder.DropColumn(
            name: "OwnerId",
            table: "Orders");
    }
}
