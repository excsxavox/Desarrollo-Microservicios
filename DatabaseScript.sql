-- =============================================
-- Script de creación de base de datos para el sistema de gestión de inventarios
-- Microservicios: Productos y Transacciones
-- =============================================

-- Crear la base de datos principal
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'InventoryManagementDb')
BEGIN
    CREATE DATABASE [InventoryManagementDb]
    COLLATE SQL_Latin1_General_CP1_CI_AS;
END
GO

USE [InventoryManagementDb];
GO

-- =============================================
-- Tabla de Productos
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Products](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Name] [nvarchar](200) NOT NULL,
        [Description] [nvarchar](1000) NULL,
        [Category] [nvarchar](100) NOT NULL,
        [ImageUrl] [nvarchar](500) NULL,
        [Price] [decimal](18, 2) NOT NULL,
        [Stock] [int] NOT NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETUTCDATE()),
        [UpdatedAt] [datetime2](7) NULL,
        [IsActive] [bit] NOT NULL DEFAULT (1),
        CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- =============================================
-- Tabla de Transacciones
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Transactions]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Transactions](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [TransactionDate] [datetime2](7) NOT NULL DEFAULT (GETUTCDATE()),
        [TransactionType] [nvarchar](20) NOT NULL,
        [ProductId] [int] NOT NULL,
        [ProductName] [nvarchar](200) NOT NULL,
        [Quantity] [int] NOT NULL,
        [UnitPrice] [decimal](18, 2) NOT NULL,
        [TotalPrice] [decimal](18, 2) NOT NULL,
        [Detail] [nvarchar](1000) NULL,
        [CreatedBy] [nvarchar](100) NULL,
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETUTCDATE()),
        [UpdatedAt] [datetime2](7) NULL,
        [IsActive] [bit] NOT NULL DEFAULT (1),
        [StockAfterTransaction] [int] NOT NULL,
        CONSTRAINT [PK_Transactions] PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- =============================================
-- Índices para optimizar consultas
-- =============================================

-- Índices para la tabla Products
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND name = N'IX_Products_Name')
    CREATE NONCLUSTERED INDEX [IX_Products_Name] ON [dbo].[Products] ([Name] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND name = N'IX_Products_Category')
    CREATE NONCLUSTERED INDEX [IX_Products_Category] ON [dbo].[Products] ([Category] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND name = N'IX_Products_IsActive')
    CREATE NONCLUSTERED INDEX [IX_Products_IsActive] ON [dbo].[Products] ([IsActive] ASC);
GO

-- Índices para la tabla Transactions
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Transactions]') AND name = N'IX_Transactions_ProductId')
    CREATE NONCLUSTERED INDEX [IX_Transactions_ProductId] ON [dbo].[Transactions] ([ProductId] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Transactions]') AND name = N'IX_Transactions_TransactionType')
    CREATE NONCLUSTERED INDEX [IX_Transactions_TransactionType] ON [dbo].[Transactions] ([TransactionType] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Transactions]') AND name = N'IX_Transactions_TransactionDate')
    CREATE NONCLUSTERED INDEX [IX_Transactions_TransactionDate] ON [dbo].[Transactions] ([TransactionDate] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Transactions]') AND name = N'IX_Transactions_IsActive')
    CREATE NONCLUSTERED INDEX [IX_Transactions_IsActive] ON [dbo].[Transactions] ([IsActive] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Transactions]') AND name = N'IX_Transactions_ProductId_TransactionDate')
    CREATE NONCLUSTERED INDEX [IX_Transactions_ProductId_TransactionDate] ON [dbo].[Transactions] ([ProductId] ASC, [TransactionDate] ASC);
GO

-- =============================================
-- Constraints de validación
-- =============================================

-- Constraints para la tabla Products
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_Products_Price')
    ALTER TABLE [dbo].[Products] ADD CONSTRAINT [CK_Products_Price] CHECK ([Price] > 0);
GO

IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_Products_Stock')
    ALTER TABLE [dbo].[Products] ADD CONSTRAINT [CK_Products_Stock] CHECK ([Stock] >= 0);
GO

-- Constraints para la tabla Transactions
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_Transactions_Quantity')
    ALTER TABLE [dbo].[Transactions] ADD CONSTRAINT [CK_Transactions_Quantity] CHECK ([Quantity] > 0);
GO

IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_Transactions_UnitPrice')
    ALTER TABLE [dbo].[Transactions] ADD CONSTRAINT [CK_Transactions_UnitPrice] CHECK ([UnitPrice] > 0);
GO

IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_Transactions_TotalPrice')
    ALTER TABLE [dbo].[Transactions] ADD CONSTRAINT [CK_Transactions_TotalPrice] CHECK ([TotalPrice] > 0);
GO

IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_Transactions_StockAfterTransaction')
    ALTER TABLE [dbo].[Transactions] ADD CONSTRAINT [CK_Transactions_StockAfterTransaction] CHECK ([StockAfterTransaction] >= 0);
GO

IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_Transactions_TransactionType')
    ALTER TABLE [dbo].[Transactions] ADD CONSTRAINT [CK_Transactions_TransactionType] CHECK ([TransactionType] IN ('Compra', 'Venta'));
GO

-- =============================================
-- Foreign Keys (si es necesario en el futuro)
-- =============================================
-- Nota: En una arquitectura de microservicios, las foreign keys directas
-- entre servicios no son recomendadas. Se mantiene la integridad referencial
-- a nivel de aplicación.

-- =============================================
-- Datos de prueba (opcional)
-- =============================================

-- Insertar categorías de ejemplo
-- Las categorías se insertarán automáticamente cuando se creen productos

-- Insertar algunos productos de ejemplo
IF NOT EXISTS (SELECT * FROM [dbo].[Products] WHERE [Name] = 'Laptop Dell Inspiron 15')
BEGIN
    INSERT INTO [dbo].[Products] ([Name], [Description], [Category], [ImageUrl], [Price], [Stock], [IsActive])
    VALUES 
    ('Laptop Dell Inspiron 15', 'Laptop de 15 pulgadas con procesador Intel i5, 8GB RAM, 256GB SSD', 'Electrónicos', 'https://example.com/laptop-dell.jpg', 899.99, 10, 1),
    ('Mouse Inalámbrico Logitech', 'Mouse inalámbrico con sensor óptico de alta precisión', 'Electrónicos', 'https://example.com/mouse-logitech.jpg', 29.99, 50, 1),
    ('Teclado Mecánico RGB', 'Teclado mecánico con retroiluminación RGB y switches azules', 'Electrónicos', 'https://example.com/teclado-rgb.jpg', 79.99, 25, 1),
    ('Camiseta Algodón 100%', 'Camiseta de algodón 100% en varios colores y tallas', 'Ropa', 'https://example.com/camiseta-algodon.jpg', 19.99, 100, 1),
    ('Pantalón Jean Clásico', 'Pantalón jean de corte clásico en color azul', 'Ropa', 'https://example.com/pantalon-jean.jpg', 49.99, 75, 1),
    ('Sofá 3 Plazas Gris', 'Sofá de 3 plazas en tela gris, ideal para sala de estar', 'Hogar', 'https://example.com/sofa-gris.jpg', 599.99, 5, 1),
    ('Mesa de Centro Madera', 'Mesa de centro de madera de roble con acabado natural', 'Hogar', 'https://example.com/mesa-centro.jpg', 199.99, 8, 1);
END
GO

-- Insertar algunas transacciones de ejemplo
IF NOT EXISTS (SELECT * FROM [dbo].[Transactions] WHERE [ProductId] = 1 AND [TransactionType] = 'Compra')
BEGIN
    INSERT INTO [dbo].[Transactions] ([TransactionDate], [TransactionType], [ProductId], [ProductName], [Quantity], [UnitPrice], [TotalPrice], [Detail], [CreatedBy], [StockAfterTransaction])
    VALUES 
    (GETUTCDATE(), 'Compra', 1, 'Laptop Dell Inspiron 15', 10, 750.00, 7500.00, 'Compra inicial de inventario', 'Admin', 10),
    (GETUTCDATE(), 'Compra', 2, 'Mouse Inalámbrico Logitech', 50, 20.00, 1000.00, 'Compra de stock inicial', 'Admin', 50),
    (GETUTCDATE(), 'Venta', 1, 'Laptop Dell Inspiron 15', 2, 899.99, 1799.98, 'Venta a cliente corporativo', 'Vendedor1', 8),
    (GETUTCDATE(), 'Venta', 2, 'Mouse Inalámbrico Logitech', 5, 29.99, 149.95, 'Venta al por menor', 'Vendedor2', 45);
END
GO

-- =============================================
-- Stored Procedures útiles (opcional)
-- =============================================

-- Procedimiento para obtener el stock actual de un producto
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetCurrentStock]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[GetCurrentStock];
GO

CREATE PROCEDURE [dbo].[GetCurrentStock]
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @CurrentStock INT = 0;
    
    -- Calcular stock basado en transacciones
    SELECT @CurrentStock = ISNULL(SUM(
        CASE 
            WHEN [TransactionType] = 'Compra' THEN [Quantity]
            WHEN [TransactionType] = 'Venta' THEN -[Quantity]
            ELSE 0
        END
    ), 0)
    FROM [dbo].[Transactions]
    WHERE [ProductId] = @ProductId AND [IsActive] = 1;
    
    -- Asegurar que el stock no sea negativo
    SET @CurrentStock = CASE WHEN @CurrentStock < 0 THEN 0 ELSE @CurrentStock END;
    
    SELECT @CurrentStock AS CurrentStock;
END
GO

-- Procedimiento para obtener estadísticas de transacciones
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetTransactionStatistics]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[GetTransactionStatistics];
GO

CREATE PROCEDURE [dbo].[GetTransactionStatistics]
    @StartDate DATETIME2,
    @EndDate DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        COUNT(CASE WHEN [TransactionType] = 'Compra' THEN 1 END) AS TotalPurchases,
        COUNT(CASE WHEN [TransactionType] = 'Venta' THEN 1 END) AS TotalSales,
        ISNULL(SUM(CASE WHEN [TransactionType] = 'Compra' THEN [TotalPrice] ELSE 0 END), 0) AS TotalPurchaseValue,
        ISNULL(SUM(CASE WHEN [TransactionType] = 'Venta' THEN [TotalPrice] ELSE 0 END), 0) AS TotalSalesValue,
        ISNULL(SUM(CASE WHEN [TransactionType] = 'Compra' THEN [Quantity] ELSE 0 END), 0) AS TotalPurchasedQuantity,
        ISNULL(SUM(CASE WHEN [TransactionType] = 'Venta' THEN [Quantity] ELSE 0 END), 0) AS TotalSoldQuantity
    FROM [dbo].[Transactions]
    WHERE [TransactionDate] >= @StartDate 
      AND [TransactionDate] <= @EndDate 
      AND [IsActive] = 1;
END
GO

-- =============================================
-- Mensaje de finalización
-- =============================================
PRINT 'Base de datos InventoryManagementDb creada exitosamente.';
PRINT 'Tablas: Products, Transactions';
PRINT 'Índices y constraints aplicados.';
PRINT 'Datos de prueba insertados.';
PRINT 'Stored procedures creados.';
GO
