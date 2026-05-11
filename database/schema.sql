-- ============================================================
-- ECommerceDB Schema & Seed Data
-- Run this script against your MS SQL Server instance
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ECommerceDB')
BEGIN
    CREATE DATABASE ECommerceDB;
END
GO

USE ECommerceDB;
GO

-- ─── Users ──────────────────────────────────────────────────
IF OBJECT_ID('Users', 'U') IS NULL
BEGIN
    CREATE TABLE Users (
        Id           INT IDENTITY(1,1) PRIMARY KEY,
        Name         NVARCHAR(100)  NOT NULL,
        Email        NVARCHAR(150)  NOT NULL UNIQUE,
        PasswordHash NVARCHAR(256)  NOT NULL,
        CreatedAt    DATETIME2      NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- ─── Products ───────────────────────────────────────────────
IF OBJECT_ID('Products', 'U') IS NULL
BEGIN
    CREATE TABLE Products (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Name        NVARCHAR(150)  NOT NULL,
        Description NVARCHAR(1000) NOT NULL,
        Price       DECIMAL(10,2)  NOT NULL,
        Stock       INT            NOT NULL DEFAULT 100,
        Category    NVARCHAR(100)  NOT NULL,
        ImageUrl    NVARCHAR(500)  NULL
    );
END
GO

-- ─── Orders ─────────────────────────────────────────────────
IF OBJECT_ID('Orders', 'U') IS NULL
BEGIN
    CREATE TABLE Orders (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        UserId          INT            NOT NULL REFERENCES Users(Id),
        ShippingAddress NVARCHAR(300)  NOT NULL,
        City            NVARCHAR(100)  NOT NULL,
        Country         NVARCHAR(100)  NOT NULL,
        ZipCode         NVARCHAR(20)   NOT NULL,
        TotalPrice      DECIMAL(10,2)  NOT NULL,
        Status          NVARCHAR(50)   NOT NULL DEFAULT 'Pending',
        CreatedAt       DATETIME2      NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- ─── OrderItems ─────────────────────────────────────────────
IF OBJECT_ID('OrderItems', 'U') IS NULL
BEGIN
    CREATE TABLE OrderItems (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        OrderId     INT           NOT NULL REFERENCES Orders(Id),
        ProductId   INT           NOT NULL REFERENCES Products(Id),
        ProductName NVARCHAR(150) NOT NULL,
        Quantity    INT           NOT NULL,
        UnitPrice   DECIMAL(10,2) NOT NULL
    );
END
GO

-- ─── Seed Products (idempotent) ──────────────────────────────
IF NOT EXISTS (SELECT 1 FROM Products)
BEGIN
    INSERT INTO Products (Name, Description, Price, Stock, Category, ImageUrl) VALUES
    ('Blue Top',            'Stylish blue cotton top perfect for casual wear',                 500.00, 100, 'Women',      '/assets/images/blue_top.png'),
    ('Men Tshirt',          'Comfortable slim-fit men''s t-shirt in multiple colors',          400.00, 80,  'Men',        '/assets/images/men_tshirt.png'),
    ('Sleeveless Dress',    'Elegant sleeveless dress for special occasions',                  1000.00,60,  'Women',      '/assets/images/sleeveless_dress.png'),
    ('Stylish Dress',       'Trendy floral print dress ideal for summer',                      1500.00,50,  'Women',      '/assets/images/stylish_dress.png'),
    ('Cotton Mull Saree',   'Handwoven cotton mull saree with traditional motifs',             650.00, 40,  'Women',      '/assets/images/cotton_mull_saree.png'),
    ('Fancy Green Top',     'Eye-catching green top that pairs well with jeans or skirts',     700.00, 90,  'Women',      '/assets/images/fancy_green_top.png'),
    ('Soft Stretch Jeans',  'High-waist stretch denim jeans for all-day comfort',              1200.00,70,  'Women',      '/assets/images/soft_stretch_jeans.png'),
    ('Rose Pink Saree',     'Gorgeous rose-pink silk saree for weddings and festivities',      850.00, 30,  'Women',      '/assets/images/rose_pink_saree.png'),
    ('Premium Polo Shirt',  'Classic piqué polo shirt in breathable fabric',                  900.00, 55,  'Men',        '/assets/images/premium_polo_shirt.png'),
    ('Kids Dungaree',       'Fun and durable dungaree for active kids',                        600.00, 45,  'Kids',       '/assets/images/kids_dungaree.png');
END
GO

PRINT 'Schema and seed data applied successfully.';
GO
