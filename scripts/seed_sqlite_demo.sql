PRAGMA foreign_keys = OFF;

BEGIN TRANSACTION;

INSERT OR REPLACE INTO Users
    (Id, FirstName, LastName, Role, Phone, Email, Address, Password)
VALUES
    (0, 'Гость', 'TastyCoffee', 0, '', '', '', '');

DELETE FROM Favorites
WHERE UserId = 0;

INSERT INTO Favorites
    (UserId, ProductId)
VALUES
    (0, 1),
    (0, 2),
    (0, 6),
    (0, 8);

DELETE FROM CartItems
WHERE UserId = 0;

INSERT INTO CartItems
    (UserId, VariantId, Quantity)
VALUES
    (0, 1, 2),
    (0, 5, 1),
    (0, 17, 1),
    (0, 23, 1);

DELETE FROM Orders
WHERE UserId = 0;

INSERT INTO Orders
    (Id, UserId, OrderDate, Status, TotalPrice)
VALUES
    (1, 0, '2026-06-08 10:00:00', 'Demo', 8010.0);

DELETE FROM OrderItems
WHERE OrderId = 1;

INSERT INTO OrderItems
    (OrderId, VariantId, Quantity, Price)
VALUES
    (1, 1, 2, 890.0),
    (1, 5, 1, 790.0),
    (1, 17, 1, 450.0),
    (1, 23, 1, 4990.0);

DELETE FROM Images
WHERE ProductId IN (6, 7, 8, 9, 10, 11, 12)
  AND PackageFormatId IS NULL;

INSERT OR IGNORE INTO Images
    (ProductId, PackageFormatId, ImagePath, ImageType)
VALUES
    (6, NULL, 'coffee_beans.png', 0),
    (7, NULL, 'coffee_beans.png', 0),
    (8, NULL, 'coffee_beans.png', 0),
    (9, NULL, 'coffee_beans.png', 0),
    (10, NULL, 'coffee_beans.png', 0),
    (11, NULL, 'coffee_beans.png', 0),
    (12, NULL, 'coffee_beans.png', 0);

COMMIT;

PRAGMA foreign_keys = ON;
