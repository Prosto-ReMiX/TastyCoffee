CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;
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

SET @sql := (
    SELECT IF(
        COUNT(*) = 0,
        'ALTER TABLE `Favorites` ADD COLUMN `OwnerType` int NOT NULL DEFAULT 1;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'Favorites'
        AND COLUMN_NAME = 'OwnerType'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) = 0,
        'ALTER TABLE `Favorites` ADD COLUMN `OwnerId` int NOT NULL DEFAULT 0;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'Favorites'
        AND COLUMN_NAME = 'OwnerId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) > 0,
        'UPDATE `Favorites` SET `OwnerType` = 1, `OwnerId` = `UserId`;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'Favorites'
        AND COLUMN_NAME = 'UserId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) > 0,
        'ALTER TABLE `Favorites` DROP COLUMN `UserId`;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'Favorites'
        AND COLUMN_NAME = 'UserId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) = 0,
        'ALTER TABLE `CartItems` ADD COLUMN `OwnerType` int NOT NULL DEFAULT 1;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'CartItems'
        AND COLUMN_NAME = 'OwnerType'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) = 0,
        'ALTER TABLE `CartItems` ADD COLUMN `OwnerId` int NOT NULL DEFAULT 0;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'CartItems'
        AND COLUMN_NAME = 'OwnerId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) > 0,
        'UPDATE `CartItems` SET `OwnerType` = 1, `OwnerId` = `UserId`;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'CartItems'
        AND COLUMN_NAME = 'UserId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) > 0,
        'ALTER TABLE `CartItems` DROP COLUMN `UserId`;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'CartItems'
        AND COLUMN_NAME = 'UserId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) = 0,
        'ALTER TABLE `Orders` ADD COLUMN `OwnerType` int NOT NULL DEFAULT 1;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'Orders'
        AND COLUMN_NAME = 'OwnerType'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) = 0,
        'ALTER TABLE `Orders` ADD COLUMN `OwnerId` int NOT NULL DEFAULT 0;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'Orders'
        AND COLUMN_NAME = 'OwnerId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) > 0,
        'UPDATE `Orders` SET `OwnerType` = 1, `OwnerId` = `UserId`;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'Orders'
        AND COLUMN_NAME = 'UserId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) > 0,
        'ALTER TABLE `Orders` DROP COLUMN `UserId`;',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'Orders'
        AND COLUMN_NAME = 'UserId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) = 0,
        'CREATE UNIQUE INDEX `IX_GuestSessions_SessionKey` ON `GuestSessions` (`SessionKey`);',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.STATISTICS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'GuestSessions'
        AND INDEX_NAME = 'IX_GuestSessions_SessionKey'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) = 0,
        'CREATE UNIQUE INDEX `IX_Favorites_OwnerType_OwnerId_ProductId` ON `Favorites` (`OwnerType`, `OwnerId`, `ProductId`);',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.STATISTICS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'Favorites'
        AND INDEX_NAME = 'IX_Favorites_OwnerType_OwnerId_ProductId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) = 0,
        'CREATE UNIQUE INDEX `IX_CartItems_OwnerType_OwnerId_VariantId` ON `CartItems` (`OwnerType`, `OwnerId`, `VariantId`);',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.STATISTICS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'CartItems'
        AND INDEX_NAME = 'IX_CartItems_OwnerType_OwnerId_VariantId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SET @sql := (
    SELECT IF(
        COUNT(*) = 0,
        'CREATE INDEX `IX_Orders_OwnerType_OwnerId` ON `Orders` (`OwnerType`, `OwnerId`);',
        'SELECT 1;'
    )
    FROM INFORMATION_SCHEMA.STATISTICS
    WHERE TABLE_SCHEMA = DATABASE()
        AND TABLE_NAME = 'Orders'
        AND INDEX_NAME = 'IX_Orders_OwnerType_OwnerId'
);
PREPARE stmt FROM @sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20260617101853_AddGuestSessionsAndOwnerScope', '9.0.0');

COMMIT;

