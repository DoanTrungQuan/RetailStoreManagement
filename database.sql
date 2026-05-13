CREATE DATABASE RetailStoreDB;
GO

USE RetailStoreDB;
GO

CREATE TABLE Users
(
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role NVARCHAR(20) NOT NULL,
    FullName NVARCHAR(100),
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE Employees
(
    EmployeeId INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Role NVARCHAR(50),
    HiredAt DATETIME
);

CREATE TABLE Categories
(
    CategoryId INT PRIMARY KEY IDENTITY(1,1),
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255)
);

CREATE TABLE Suppliers
(
    SupplierId INT PRIMARY KEY IDENTITY(1,1),
    SupplierName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    Email NVARCHAR(100),
    Address NVARCHAR(255)
);

CREATE TABLE Products
(
    ProductId INT PRIMARY KEY IDENTITY(1,1),

    ProductName NVARCHAR(150) NOT NULL,

    CategoryId INT NULL,

    SupplierId INT NULL,

    Price DECIMAL(10,2) NOT NULL,

    StockQuantity INT DEFAULT 0,

    LowStockThreshold INT DEFAULT 10,

    Barcode NVARCHAR(50),

    IsActive BIT DEFAULT 1,

    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (CategoryId)
        REFERENCES Categories(CategoryId),

    FOREIGN KEY (SupplierId)
        REFERENCES Suppliers(SupplierId)
);

CREATE TABLE Sales
(
    SaleId INT PRIMARY KEY IDENTITY(1,1),

    UserId INT NULL,

    SaleDate DATETIME DEFAULT GETDATE(),

    TotalAmount DECIMAL(10,2),

    DiscountAmount DECIMAL(10,2),

    FinalAmount DECIMAL(10,2),

    PaymentMethod NVARCHAR(20),

    FOREIGN KEY (UserId)
        REFERENCES Users(UserId)
);

CREATE TABLE SaleDetails
(
    SaleDetailId INT PRIMARY KEY IDENTITY(1,1),

    SaleId INT NULL,

    ProductId INT NULL,

    Quantity INT NOT NULL,

    UnitPrice DECIMAL(10,2) NOT NULL,

    Subtotal DECIMAL(10,2),

    FOREIGN KEY (SaleId)
        REFERENCES Sales(SaleId),

    FOREIGN KEY (ProductId)
        REFERENCES Products(ProductId)
);

CREATE TABLE InventoryImports
(
    ImportId INT PRIMARY KEY IDENTITY(1,1),

    ProductId INT NULL,

    SupplierId INT NOT NULL,

    Quantity INT NOT NULL,

    UnitPrice DECIMAL(18,2) NOT NULL DEFAULT 0,

    TotalPrice DECIMAL(18,2) NOT NULL DEFAULT 0,

    ImportDate DATETIME DEFAULT GETDATE(),

    Note NVARCHAR(255),

    FOREIGN KEY (ProductId)
        REFERENCES Products(ProductId),

    FOREIGN KEY (SupplierId)
        REFERENCES Suppliers(SupplierId)
);

INSERT INTO Categories(CategoryName, Description)
VALUES
('Beverages', 'Soft drinks and beverages'),
('Snacks', 'Snack foods'),
('Instant Food', 'Instant noodles and ready meals'),
('Dairy', 'Milk and dairy products'),
('Frozen Food', 'Frozen products'),
('Personal Care', 'Personal hygiene products'),
('Household', 'Household supplies'),
('Bakery', 'Bread and bakery items');

INSERT INTO Suppliers(SupplierName, Phone, Email, Address)
VALUES
('ABC Wholesale', '0901234567', 'abc@gmail.com', 'Da Nang'),
('Fresh Food Ltd', '0912345678', 'fresh@gmail.com', 'Ha Noi'),
('Mega Supply', '0934567890', 'mega@gmail.com', 'Ho Chi Minh'),
('Daily Goods', '0945678901', 'daily@gmail.com', 'Da Nang'),
('VN Distributor', '0956789012', 'vn@gmail.com', 'Hue');

INSERT INTO Products
(
    ProductName,
    CategoryId,
    SupplierId,
    Price,
    StockQuantity,
    LowStockThreshold,
    Barcode,
    IsActive
)
VALUES
('Coca Cola 330ml', 1, 1, 12000, 100, 10, '1001', 1),
('Pepsi 330ml', 1, 1, 11000, 120, 10, '1002', 1),
('7Up 330ml', 1, 1, 10000, 90, 10, '1003', 1),
('Potato Chips BBQ', 2, 2, 18000, 80, 10, '2001', 1),
('Potato Chips Cheese', 2, 2, 18000, 75, 10, '2002', 1),
('Shrimp Crackers', 2, 3, 15000, 60, 10, '2003', 1),
('Instant Noodles Beef', 3, 3, 7000, 200, 20, '3001', 1),
('Instant Noodles Chicken', 3, 3, 7000, 180, 20, '3002', 1),
('Fresh Milk 1L', 4, 4, 32000, 50, 10, '4001', 1),
('Yogurt Strawberry', 4, 4, 10000, 70, 10, '4002', 1),
('Frozen Dumplings', 5, 5, 65000, 40, 5, '5001', 1),
('Ice Cream Vanilla', 5, 5, 25000, 45, 5, '5002', 1),
('Shampoo 650ml', 6, 2, 89000, 35, 5, '6001', 1),
('Toothpaste', 6, 2, 28000, 65, 10, '6002', 1),
('Dishwashing Liquid', 7, 4, 45000, 55, 10, '7001', 1),
('Laundry Detergent', 7, 4, 120000, 30, 5, '7002', 1),
('Sandwich Bread', 8, 5, 22000, 40, 10, '8001', 1),
('Chocolate Cake', 8, 5, 85000, 15, 5, '8002', 1);

INSERT INTO Employees
(
    FullName,
    Phone,
    Email,
    Role,
    HiredAt
)
VALUES
('Nguyen Van A', '0900000001', 'a@gmail.com', 'ADMIN', GETDATE()),
('Tran Thi B', '0900000002', 'b@gmail.com', 'STAFF', GETDATE()),
('Le Van C', '0900000003', 'c@gmail.com', 'STAFF', GETDATE()),
('Pham Thi D', '0900000004', 'd@gmail.com', 'MANAGER', GETDATE()),
('Hoang Van E', '0900000005', 'e@gmail.com', 'STAFF', GETDATE());

INSERT INTO InventoryImports
(
    ProductId,
    SupplierId,
    Quantity,
    UnitPrice,
    TotalPrice,
    ImportDate,
    Note
)
VALUES
(1, 1, 50, 10000, 500000, GETDATE(), 'First import'),
(2, 1, 60, 9500, 570000, GETDATE(), 'Weekly import'),
(4, 2, 40, 15000, 600000, GETDATE(), 'Snack stock'),
(7, 3, 100, 5000, 500000, GETDATE(), 'Noodles import'),
(13, 2, 20, 70000, 1400000, GETDATE(), 'Personal care import');