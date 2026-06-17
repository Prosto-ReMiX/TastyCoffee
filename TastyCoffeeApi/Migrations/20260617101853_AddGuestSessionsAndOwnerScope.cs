using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TastyCoffeeApi.Migrations
{
    /// <inheritdoc />
    public partial class AddGuestSessionsAndOwnerScope : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS `GuestSessions` (
                    `Id` int NOT NULL AUTO_INCREMENT,
                    `SessionKey` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
                    `CreatedAt` datetime(6) NOT NULL,
                    `LastSeenAt` datetime(6) NOT NULL,
                    `ExpiresAt` datetime(6) NULL,
                    `IsConverted` tinyint(1) NOT NULL,
                    `ConvertedUserId` int NULL,
                    CONSTRAINT `PK_GuestSessions` PRIMARY KEY (`Id`)
                ) CHARACTER SET=utf8mb4;
                """);

            AddColumnIfMissing(migrationBuilder, "Favorites", "OwnerType", "int NOT NULL DEFAULT 1");
            AddColumnIfMissing(migrationBuilder, "Favorites", "OwnerId", "int NOT NULL DEFAULT 0");
            CopyUserIdToOwnerIdIfExists(migrationBuilder, "Favorites");
            DropColumnIfExists(migrationBuilder, "Favorites", "UserId");

            AddColumnIfMissing(migrationBuilder, "CartItems", "OwnerType", "int NOT NULL DEFAULT 1");
            AddColumnIfMissing(migrationBuilder, "CartItems", "OwnerId", "int NOT NULL DEFAULT 0");
            CopyUserIdToOwnerIdIfExists(migrationBuilder, "CartItems");
            DropColumnIfExists(migrationBuilder, "CartItems", "UserId");

            AddColumnIfMissing(migrationBuilder, "Orders", "OwnerType", "int NOT NULL DEFAULT 1");
            AddColumnIfMissing(migrationBuilder, "Orders", "OwnerId", "int NOT NULL DEFAULT 0");
            CopyUserIdToOwnerIdIfExists(migrationBuilder, "Orders");
            DropColumnIfExists(migrationBuilder, "Orders", "UserId");

            CreateIndexIfMissing(migrationBuilder, "GuestSessions", "IX_GuestSessions_SessionKey", "`SessionKey`", true);
            CreateIndexIfMissing(migrationBuilder, "Favorites", "IX_Favorites_OwnerType_OwnerId_ProductId", "`OwnerType`, `OwnerId`, `ProductId`", true);
            CreateIndexIfMissing(migrationBuilder, "CartItems", "IX_CartItems_OwnerType_OwnerId_VariantId", "`OwnerType`, `OwnerId`, `VariantId`", true);
            CreateIndexIfMissing(migrationBuilder, "Orders", "IX_Orders_OwnerType_OwnerId", "`OwnerType`, `OwnerId`", false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            DropIndexIfExists(migrationBuilder, "GuestSessions", "IX_GuestSessions_SessionKey");
            DropIndexIfExists(migrationBuilder, "Favorites", "IX_Favorites_OwnerType_OwnerId_ProductId");
            DropIndexIfExists(migrationBuilder, "CartItems", "IX_CartItems_OwnerType_OwnerId_VariantId");
            DropIndexIfExists(migrationBuilder, "Orders", "IX_Orders_OwnerType_OwnerId");

            AddColumnIfMissing(migrationBuilder, "Favorites", "UserId", "int NOT NULL DEFAULT 0");
            migrationBuilder.Sql("UPDATE `Favorites` SET `UserId` = `OwnerId` WHERE `OwnerType` = 1;");
            DropColumnIfExists(migrationBuilder, "Favorites", "OwnerType");
            DropColumnIfExists(migrationBuilder, "Favorites", "OwnerId");

            AddColumnIfMissing(migrationBuilder, "CartItems", "UserId", "int NOT NULL DEFAULT 0");
            migrationBuilder.Sql("UPDATE `CartItems` SET `UserId` = `OwnerId` WHERE `OwnerType` = 1;");
            DropColumnIfExists(migrationBuilder, "CartItems", "OwnerType");
            DropColumnIfExists(migrationBuilder, "CartItems", "OwnerId");

            AddColumnIfMissing(migrationBuilder, "Orders", "UserId", "int NOT NULL DEFAULT 0");
            migrationBuilder.Sql("UPDATE `Orders` SET `UserId` = `OwnerId` WHERE `OwnerType` = 1;");
            DropColumnIfExists(migrationBuilder, "Orders", "OwnerType");
            DropColumnIfExists(migrationBuilder, "Orders", "OwnerId");

            migrationBuilder.Sql("DROP TABLE IF EXISTS `GuestSessions`;");
        }

        private static void AddColumnIfMissing(
            MigrationBuilder migrationBuilder,
            string tableName,
            string columnName,
            string columnDefinition)
        {
            migrationBuilder.Sql($"""
                SET @sql := (
                    SELECT IF(
                        COUNT(*) = 0,
                        'ALTER TABLE `{tableName}` ADD COLUMN `{columnName}` {columnDefinition};',
                        'SELECT 1;'
                    )
                    FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = DATABASE()
                        AND TABLE_NAME = '{tableName}'
                        AND COLUMN_NAME = '{columnName}'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                """);
        }

        private static void CopyUserIdToOwnerIdIfExists(
            MigrationBuilder migrationBuilder,
            string tableName)
        {
            migrationBuilder.Sql($"""
                SET @sql := (
                    SELECT IF(
                        COUNT(*) > 0,
                        'UPDATE `{tableName}` SET `OwnerType` = 1, `OwnerId` = `UserId`;',
                        'SELECT 1;'
                    )
                    FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = DATABASE()
                        AND TABLE_NAME = '{tableName}'
                        AND COLUMN_NAME = 'UserId'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                """);
        }

        private static void DropColumnIfExists(
            MigrationBuilder migrationBuilder,
            string tableName,
            string columnName)
        {
            migrationBuilder.Sql($"""
                SET @sql := (
                    SELECT IF(
                        COUNT(*) > 0,
                        'ALTER TABLE `{tableName}` DROP COLUMN `{columnName}`;',
                        'SELECT 1;'
                    )
                    FROM INFORMATION_SCHEMA.COLUMNS
                    WHERE TABLE_SCHEMA = DATABASE()
                        AND TABLE_NAME = '{tableName}'
                        AND COLUMN_NAME = '{columnName}'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                """);
        }

        private static void CreateIndexIfMissing(
            MigrationBuilder migrationBuilder,
            string tableName,
            string indexName,
            string columns,
            bool unique)
        {
            string uniqueSql = unique ? "UNIQUE " : string.Empty;
            migrationBuilder.Sql($"""
                SET @sql := (
                    SELECT IF(
                        COUNT(*) = 0,
                        'CREATE {uniqueSql}INDEX `{indexName}` ON `{tableName}` ({columns});',
                        'SELECT 1;'
                    )
                    FROM INFORMATION_SCHEMA.STATISTICS
                    WHERE TABLE_SCHEMA = DATABASE()
                        AND TABLE_NAME = '{tableName}'
                        AND INDEX_NAME = '{indexName}'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                """);
        }

        private static void DropIndexIfExists(
            MigrationBuilder migrationBuilder,
            string tableName,
            string indexName)
        {
            migrationBuilder.Sql($"""
                SET @sql := (
                    SELECT IF(
                        COUNT(*) > 0,
                        'DROP INDEX `{indexName}` ON `{tableName}`;',
                        'SELECT 1;'
                    )
                    FROM INFORMATION_SCHEMA.STATISTICS
                    WHERE TABLE_SCHEMA = DATABASE()
                        AND TABLE_NAME = '{tableName}'
                        AND INDEX_NAME = '{indexName}'
                );
                PREPARE stmt FROM @sql;
                EXECUTE stmt;
                DEALLOCATE PREPARE stmt;
                """);
        }
    }
}
