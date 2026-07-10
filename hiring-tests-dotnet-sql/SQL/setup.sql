/*
    Jeu de données SQL Server – Test technique SQL
    Contexte : commandes client e-commerce

    Ce script crée une base de test simple avec :
    - Customer
    - Product
    - Order
    - OrderItem

    Période utile du jeu de données : 2026-06-01 au 2026-06-10.
*/

SET NOCOUNT ON;
GO

/* Nettoyage */
IF OBJECT_ID('dbo.OrderItem', 'U') IS NOT NULL DROP TABLE dbo.OrderItem;
IF OBJECT_ID('dbo.[Order]', 'U') IS NOT NULL DROP TABLE dbo.[Order];
IF OBJECT_ID('dbo.Product', 'U') IS NOT NULL DROP TABLE dbo.Product;
IF OBJECT_ID('dbo.Customer', 'U') IS NOT NULL DROP TABLE dbo.Customer;
GO

/* Structure */
CREATE TABLE dbo.Customer (
    Id INT NOT NULL CONSTRAINT PK_Customer PRIMARY KEY,
    Email NVARCHAR(255) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL
);
GO

CREATE TABLE dbo.Product (
    Id INT NOT NULL CONSTRAINT PK_Product PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE dbo.[Order] (
    Id BIGINT NOT NULL CONSTRAINT PK_Order PRIMARY KEY,
    CustomerId INT NOT NULL,
    TotalAmount DECIMAL(10,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    CreatedAt DATETIME2(0) NOT NULL,
    CONSTRAINT FK_Order_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.Customer(Id)
);
GO

CREATE TABLE dbo.OrderItem (
    Id BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItem PRIMARY KEY,
    OrderId BIGINT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_OrderItem_Order FOREIGN KEY (OrderId) REFERENCES dbo.[Order](Id),
    CONSTRAINT FK_OrderItem_Product FOREIGN KEY (ProductId) REFERENCES dbo.Product(Id)
);
GO

/* Données */
INSERT INTO dbo.Customer (Id, Email, CreatedAt) VALUES
(1, N'alice@example.com', '2026-05-01T09:00:00'),
(2, N'bob@example.com',   '2026-05-10T12:30:00'),
(3, N'carol@example.com', '2026-05-15T15:45:00'),
(4, N'david@example.com', '2026-05-20T08:10:00');
GO

INSERT INTO dbo.Product (Id, Name) VALUES
(1, N'Laptop'),
(2, N'Mouse'),
(3, N'Keyboard'),
(4, N'Screen'),
(5, N'Headphones'),
(6, N'Docking station');
GO

INSERT INTO dbo.[Order] (Id, CustomerId, TotalAmount, Status, CreatedAt) VALUES
(1001, 1, 120.00, N'Completed', '2026-06-01T10:15:00'),
(1002, 2,  80.00, N'Completed', '2026-06-01T14:32:00'),
(1003, 4,  40.00, N'Cancelled', '2026-06-02T09:20:00'),
(1004, 1,  50.00, N'Completed', '2026-06-03T09:10:00'),
(1005, 3, 200.00, N'Completed', '2026-06-04T16:45:00'),
(1006, 2, 150.00, N'Completed', '2026-06-04T18:20:00'),
(1007, 1,  75.00, N'Completed', '2026-06-05T11:00:00'),
(1008, 3, 300.00, N'Completed', '2026-06-07T13:50:00'),
(1009, 1,  20.00, N'Completed', '2026-06-07T17:05:00'),
(1010, 2,  60.00, N'Completed', '2026-06-08T10:30:00'),
(1011, 1,  90.00, N'Completed', '2026-06-09T15:00:00'),
(1012, 3, 500.00, N'Completed', '2026-06-10T19:40:00'),
(1013, 2, 130.00, N'Completed', '2026-06-10T20:15:00');
GO

INSERT INTO dbo.OrderItem (OrderId, ProductId, Quantity, UnitPrice) VALUES
(1001, 1, 1, 120.00), -- Laptop x1
(1002, 2, 2,  40.00), -- Mouse x2
(1003, 2, 1,  40.00), -- Mouse x1
(1004, 3, 1,  50.00), -- Keyboard x1
(1005, 1, 2, 100.00), -- Laptop x2
(1006, 2, 3,  50.00), -- Mouse x3
(1007, 5, 1,  75.00), -- Headphones x1
(1008, 4, 3, 100.00), -- Screen x3
(1009, 2, 2,  10.00), -- Mouse x2
(1010, 3, 1,  60.00), -- Keyboard x1
(1011, 2, 3,  30.00), -- Mouse x3
(1012, 1, 5, 100.00), -- Laptop x5
(1013, 6, 1, 130.00); -- Docking station x1
GO

CREATE INDEX IX_Order_CreatedAt ON dbo.[Order](CreatedAt);
CREATE INDEX IX_Order_CustomerId ON dbo.[Order](CustomerId);
CREATE INDEX IX_OrderItem_OrderId ON dbo.OrderItem(OrderId);
GO

/* Vérification rapide du jeu de données. */
SELECT COUNT(1) AS CustomerCount FROM dbo.Customer;
SELECT COUNT(1) AS ProductCount FROM dbo.Product;
SELECT COUNT(1) AS OrderCount FROM dbo.[Order];
SELECT COUNT(1) AS OrderItemCount FROM dbo.OrderItem;
GO
