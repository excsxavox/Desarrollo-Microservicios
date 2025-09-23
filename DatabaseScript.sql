-- =============================================
-- Script de creación de base de datos para el sistema de gestión de inventarios
-- Microservicios: Productos, Transacciones y Asignación de Trabajo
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
-- Tabla de Usuarios/Empleados
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Users](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Username] [nvarchar](50) NOT NULL,
        [Email] [nvarchar](100) NOT NULL,
        [FullName] [nvarchar](200) NOT NULL,
        [Role] [nvarchar](50) NOT NULL,
        [Department] [nvarchar](100) NULL,
        [IsActive] [bit] NOT NULL DEFAULT (1),
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETUTCDATE()),
        [UpdatedAt] [datetime2](7) NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_Users_Username] UNIQUE ([Username]),
        CONSTRAINT [UQ_Users_Email] UNIQUE ([Email])
    );
END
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
-- Tabla de Tareas/Items de Trabajo
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[WorkItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[WorkItems](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [Title] [nvarchar](200) NOT NULL,
        [Description] [nvarchar](2000) NULL,
        [Priority] [nvarchar](20) NOT NULL DEFAULT ('Medium'),
        [Status] [nvarchar](20) NOT NULL DEFAULT ('Pending'),
        [Category] [nvarchar](100) NOT NULL,
        [AssignedTo] [int] NULL,
        [CreatedBy] [int] NOT NULL,
        [DueDate] [datetime2](7) NULL,
        [StartDate] [datetime2](7) NULL,
        [CompletedDate] [datetime2](7) NULL,
        [EstimatedHours] [decimal](5,2) NULL,
        [ActualHours] [decimal](5,2) NULL,
        [Relevance] [int] NOT NULL DEFAULT (5), -- Escala de 1-10
        [Tags] [nvarchar](500) NULL,
        [IsActive] [bit] NOT NULL DEFAULT (1),
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETUTCDATE()),
        [UpdatedAt] [datetime2](7) NULL,
        CONSTRAINT [PK_WorkItems] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_WorkItems_AssignedTo] FOREIGN KEY ([AssignedTo]) REFERENCES [dbo].[Users]([Id]),
        CONSTRAINT [FK_WorkItems_CreatedBy] FOREIGN KEY ([CreatedBy]) REFERENCES [dbo].[Users]([Id])
    );
END
GO

-- =============================================
-- Tabla de Asignaciones de Trabajo
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[WorkAssignments]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[WorkAssignments](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [WorkItemId] [int] NOT NULL,
        [AssignedTo] [int] NOT NULL,
        [AssignedBy] [int] NOT NULL,
        [AssignedDate] [datetime2](7) NOT NULL DEFAULT (GETUTCDATE()),
        [DueDate] [datetime2](7) NULL,
        [Status] [nvarchar](20) NOT NULL DEFAULT ('Assigned'),
        [Notes] [nvarchar](1000) NULL,
        [IsActive] [bit] NOT NULL DEFAULT (1),
        [CreatedAt] [datetime2](7) NOT NULL DEFAULT (GETUTCDATE()),
        [UpdatedAt] [datetime2](7) NULL,
        CONSTRAINT [PK_WorkAssignments] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_WorkAssignments_WorkItem] FOREIGN KEY ([WorkItemId]) REFERENCES [dbo].[WorkItems]([Id]),
        CONSTRAINT [FK_WorkAssignments_AssignedTo] FOREIGN KEY ([AssignedTo]) REFERENCES [dbo].[Users]([Id]),
        CONSTRAINT [FK_WorkAssignments_AssignedBy] FOREIGN KEY ([AssignedBy]) REFERENCES [dbo].[Users]([Id])
    );
END
GO

-- =============================================
-- Tabla de Historial de Cambios de Tareas
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[WorkItemHistory]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[WorkItemHistory](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [WorkItemId] [int] NOT NULL,
        [ChangedBy] [int] NOT NULL,
        [ChangeType] [nvarchar](50) NOT NULL,
        [OldValue] [nvarchar](500) NULL,
        [NewValue] [nvarchar](500) NULL,
        [ChangeDate] [datetime2](7) NOT NULL DEFAULT (GETUTCDATE()),
        [Notes] [nvarchar](1000) NULL,
        CONSTRAINT [PK_WorkItemHistory] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [FK_WorkItemHistory_WorkItem] FOREIGN KEY ([WorkItemId]) REFERENCES [dbo].[WorkItems]([Id]),
        CONSTRAINT [FK_WorkItemHistory_ChangedBy] FOREIGN KEY ([ChangedBy]) REFERENCES [dbo].[Users]([Id])
    );
END
GO

-- =============================================
-- Índices para optimizar consultas
-- =============================================

-- Índices para la tabla Users
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = N'IX_Users_Username')
    CREATE NONCLUSTERED INDEX [IX_Users_Username] ON [dbo].[Users] ([Username] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = N'IX_Users_Email')
    CREATE NONCLUSTERED INDEX [IX_Users_Email] ON [dbo].[Users] ([Email] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = N'IX_Users_Role')
    CREATE NONCLUSTERED INDEX [IX_Users_Role] ON [dbo].[Users] ([Role] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND name = N'IX_Users_IsActive')
    CREATE NONCLUSTERED INDEX [IX_Users_IsActive] ON [dbo].[Users] ([IsActive] ASC);
GO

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

-- Índices para la tabla WorkItems
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkItems]') AND name = N'IX_WorkItems_AssignedTo')
    CREATE NONCLUSTERED INDEX [IX_WorkItems_AssignedTo] ON [dbo].[WorkItems] ([AssignedTo] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkItems]') AND name = N'IX_WorkItems_Status')
    CREATE NONCLUSTERED INDEX [IX_WorkItems_Status] ON [dbo].[WorkItems] ([Status] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkItems]') AND name = N'IX_WorkItems_Priority')
    CREATE NONCLUSTERED INDEX [IX_WorkItems_Priority] ON [dbo].[WorkItems] ([Priority] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkItems]') AND name = N'IX_WorkItems_DueDate')
    CREATE NONCLUSTERED INDEX [IX_WorkItems_DueDate] ON [dbo].[WorkItems] ([DueDate] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkItems]') AND name = N'IX_WorkItems_Relevance')
    CREATE NONCLUSTERED INDEX [IX_WorkItems_Relevance] ON [dbo].[WorkItems] ([Relevance] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkItems]') AND name = N'IX_WorkItems_Category')
    CREATE NONCLUSTERED INDEX [IX_WorkItems_Category] ON [dbo].[WorkItems] ([Category] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkItems]') AND name = N'IX_WorkItems_IsActive')
    CREATE NONCLUSTERED INDEX [IX_WorkItems_IsActive] ON [dbo].[WorkItems] ([IsActive] ASC);
GO

-- Índices para la tabla WorkAssignments
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkAssignments]') AND name = N'IX_WorkAssignments_WorkItemId')
    CREATE NONCLUSTERED INDEX [IX_WorkAssignments_WorkItemId] ON [dbo].[WorkAssignments] ([WorkItemId] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkAssignments]') AND name = N'IX_WorkAssignments_AssignedTo')
    CREATE NONCLUSTERED INDEX [IX_WorkAssignments_AssignedTo] ON [dbo].[WorkAssignments] ([AssignedTo] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkAssignments]') AND name = N'IX_WorkAssignments_Status')
    CREATE NONCLUSTERED INDEX [IX_WorkAssignments_Status] ON [dbo].[WorkAssignments] ([Status] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkAssignments]') AND name = N'IX_WorkAssignments_DueDate')
    CREATE NONCLUSTERED INDEX [IX_WorkAssignments_DueDate] ON [dbo].[WorkAssignments] ([DueDate] ASC);
GO

-- Índices para la tabla WorkItemHistory
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkItemHistory]') AND name = N'IX_WorkItemHistory_WorkItemId')
    CREATE NONCLUSTERED INDEX [IX_WorkItemHistory_WorkItemId] ON [dbo].[WorkItemHistory] ([WorkItemId] ASC);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE object_id = OBJECT_ID(N'[dbo].[WorkItemHistory]') AND name = N'IX_WorkItemHistory_ChangeDate')
    CREATE NONCLUSTERED INDEX [IX_WorkItemHistory_ChangeDate] ON [dbo].[WorkItemHistory] ([ChangeDate] ASC);
GO

-- =============================================
-- Constraints de validación
-- =============================================

-- Constraints para la tabla Users
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_Users_Relevance')
    ALTER TABLE [dbo].[Users] ADD CONSTRAINT [CK_Users_Relevance] CHECK ([Role] IN ('Admin', 'Manager', 'Employee', 'Supervisor'));
GO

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

-- Constraints para la tabla WorkItems
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_WorkItems_Priority')
    ALTER TABLE [dbo].[WorkItems] ADD CONSTRAINT [CK_WorkItems_Priority] CHECK ([Priority] IN ('Low', 'Medium', 'High', 'Critical'));
GO

IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_WorkItems_Status')
    ALTER TABLE [dbo].[WorkItems] ADD CONSTRAINT [CK_WorkItems_Status] CHECK ([Status] IN ('Pending', 'InProgress', 'Completed', 'Cancelled', 'OnHold'));
GO

IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_WorkItems_Relevance')
    ALTER TABLE [dbo].[WorkItems] ADD CONSTRAINT [CK_WorkItems_Relevance] CHECK ([Relevance] >= 1 AND [Relevance] <= 10);
GO

IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_WorkItems_EstimatedHours')
    ALTER TABLE [dbo].[WorkItems] ADD CONSTRAINT [CK_WorkItems_EstimatedHours] CHECK ([EstimatedHours] IS NULL OR [EstimatedHours] > 0);
GO

IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_WorkItems_ActualHours')
    ALTER TABLE [dbo].[WorkItems] ADD CONSTRAINT [CK_WorkItems_ActualHours] CHECK ([ActualHours] IS NULL OR [ActualHours] >= 0);
GO

-- Constraints para la tabla WorkAssignments
IF NOT EXISTS (SELECT * FROM sys.check_constraints WHERE name = N'CK_WorkAssignments_Status')
    ALTER TABLE [dbo].[WorkAssignments] ADD CONSTRAINT [CK_WorkAssignments_Status] CHECK ([Status] IN ('Assigned', 'Accepted', 'InProgress', 'Completed', 'Rejected', 'Cancelled'));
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

-- Insertar usuarios de ejemplo
IF NOT EXISTS (SELECT * FROM [dbo].[Users] WHERE [Username] = 'admin')
BEGIN
    INSERT INTO [dbo].[Users] ([Username], [Email], [FullName], [Role], [Department], [IsActive])
    VALUES 
    ('admin', 'admin@company.com', 'Administrador del Sistema', 'Admin', 'IT', 1),
    ('manager1', 'manager1@company.com', 'Juan Pérez', 'Manager', 'Ventas', 1),
    ('supervisor1', 'supervisor1@company.com', 'María García', 'Supervisor', 'Inventario', 1),
    ('employee1', 'employee1@company.com', 'Carlos López', 'Employee', 'Ventas', 1),
    ('employee2', 'employee2@company.com', 'Ana Martínez', 'Employee', 'Inventario', 1),
    ('employee3', 'employee3@company.com', 'Luis Rodríguez', 'Employee', 'IT', 1);
END
GO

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

-- Insertar items de trabajo de ejemplo
IF NOT EXISTS (SELECT * FROM [dbo].[WorkItems] WHERE [Title] = 'Auditoría de Inventario Q1')
BEGIN
    INSERT INTO [dbo].[WorkItems] ([Title], [Description], [Priority], [Status], [Category], [AssignedTo], [CreatedBy], [DueDate], [StartDate], [EstimatedHours], [Relevance], [Tags], [IsActive])
    VALUES 
    ('Auditoría de Inventario Q1', 'Realizar auditoría completa del inventario para el primer trimestre', 'High', 'Pending', 'Auditoría', 4, 1, DATEADD(day, 30, GETUTCDATE()), NULL, 40.0, 8, 'auditoría,inventario,trimestre', 1),
    ('Actualización de Precios', 'Actualizar precios de productos según nueva política comercial', 'Medium', 'InProgress', 'Precios', 5, 2, DATEADD(day, 15, GETUTCDATE()), GETUTCDATE(), 16.0, 6, 'precios,actualización,comercial', 1),
    ('Implementación de Códigos QR', 'Implementar sistema de códigos QR para productos', 'Critical', 'Pending', 'Tecnología', 6, 1, DATEADD(day, 45, GETUTCDATE()), NULL, 60.0, 9, 'códigos,qr,tecnología,productos', 1),
    ('Capacitación de Personal', 'Capacitar al personal en el nuevo sistema de gestión', 'Medium', 'Pending', 'Recursos Humanos', 3, 2, DATEADD(day, 20, GETUTCDATE()), NULL, 24.0, 7, 'capacitación,personal,sistema', 1),
    ('Optimización de Almacén', 'Reorganizar el almacén para mejorar eficiencia', 'Low', 'Completed', 'Logística', 5, 3, DATEADD(day, -5, GETUTCDATE()), DATEADD(day, -10, GETUTCDATE()), 32.0, 5, 'almacén,optimización,logística', 1);
END
GO

-- Insertar asignaciones de trabajo de ejemplo
IF NOT EXISTS (SELECT * FROM [dbo].[WorkAssignments] WHERE [WorkItemId] = 1)
BEGIN
    INSERT INTO [dbo].[WorkAssignments] ([WorkItemId], [AssignedTo], [AssignedBy], [AssignedDate], [DueDate], [Status], [Notes], [IsActive])
    VALUES 
    (1, 4, 1, GETUTCDATE(), DATEADD(day, 30, GETUTCDATE()), 'Assigned', 'Prioridad alta - completar antes del cierre trimestral', 1),
    (2, 5, 2, GETUTCDATE(), DATEADD(day, 15, GETUTCDATE()), 'Accepted', 'Ya iniciado - continuar con la actualización', 1),
    (3, 6, 1, GETUTCDATE(), DATEADD(day, 45, GETUTCDATE()), 'Assigned', 'Proyecto crítico - coordinar con el equipo de desarrollo', 1),
    (4, 3, 2, GETUTCDATE(), DATEADD(day, 20, GETUTCDATE()), 'Assigned', 'Preparar material de capacitación', 1),
    (5, 5, 3, DATEADD(day, -10, GETUTCDATE()), DATEADD(day, -5, GETUTCDATE()), 'Completed', 'Proyecto completado exitosamente', 1);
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

-- Procedimiento para asignar tareas de trabajo
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AssignWorkItem]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[AssignWorkItem];
GO

CREATE PROCEDURE [dbo].[AssignWorkItem]
    @WorkItemId INT,
    @AssignedTo INT,
    @AssignedBy INT,
    @DueDate DATETIME2 = NULL,
    @Notes NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Actualizar el WorkItem
        UPDATE [dbo].[WorkItems]
        SET [AssignedTo] = @AssignedTo,
            [DueDate] = @DueDate,
            [UpdatedAt] = GETUTCDATE()
        WHERE [Id] = @WorkItemId AND [IsActive] = 1;
        
        -- Crear la asignación
        INSERT INTO [dbo].[WorkAssignments] ([WorkItemId], [AssignedTo], [AssignedBy], [DueDate], [Notes])
        VALUES (@WorkItemId, @AssignedTo, @AssignedBy, @DueDate, @Notes);
        
        -- Registrar en el historial
        INSERT INTO [dbo].[WorkItemHistory] ([WorkItemId], [ChangedBy], [ChangeType], [NewValue], [Notes])
        VALUES (@WorkItemId, @AssignedBy, 'Assigned', CAST(@AssignedTo AS NVARCHAR(50)), @Notes);
        
        COMMIT TRANSACTION;
        
        SELECT 'Success' AS Result, 'Work item assigned successfully' AS Message;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT 'Error' AS Result, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO

-- Procedimiento para obtener tareas por usuario y relevancia
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetWorkItemsByUserAndRelevance]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[GetWorkItemsByUserAndRelevance];
GO

CREATE PROCEDURE [dbo].[GetWorkItemsByUserAndRelevance]
    @UserId INT,
    @MinRelevance INT = 1,
    @MaxRelevance INT = 10,
    @Status NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        wi.[Id],
        wi.[Title],
        wi.[Description],
        wi.[Priority],
        wi.[Status],
        wi.[Category],
        wi.[DueDate],
        wi.[StartDate],
        wi.[CompletedDate],
        wi.[EstimatedHours],
        wi.[ActualHours],
        wi.[Relevance],
        wi.[Tags],
        wi.[CreatedAt],
        wi.[UpdatedAt],
        u.[FullName] AS [AssignedToName],
        c.[FullName] AS [CreatedByName]
    FROM [dbo].[WorkItems] wi
    LEFT JOIN [dbo].[Users] u ON wi.[AssignedTo] = u.[Id]
    LEFT JOIN [dbo].[Users] c ON wi.[CreatedBy] = c.[Id]
    WHERE wi.[AssignedTo] = @UserId
      AND wi.[Relevance] >= @MinRelevance
      AND wi.[Relevance] <= @MaxRelevance
      AND wi.[IsActive] = 1
      AND (@Status IS NULL OR wi.[Status] = @Status)
    ORDER BY wi.[Relevance] DESC, wi.[Priority] DESC, wi.[DueDate] ASC;
END
GO

-- Procedimiento para obtener estadísticas de trabajo por fechas
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetWorkItemStatisticsByDate]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[GetWorkItemStatisticsByDate];
GO

CREATE PROCEDURE [dbo].[GetWorkItemStatisticsByDate]
    @StartDate DATETIME2,
    @EndDate DATETIME2,
    @UserId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        COUNT(CASE WHEN [Status] = 'Pending' THEN 1 END) AS PendingTasks,
        COUNT(CASE WHEN [Status] = 'InProgress' THEN 1 END) AS InProgressTasks,
        COUNT(CASE WHEN [Status] = 'Completed' THEN 1 END) AS CompletedTasks,
        COUNT(CASE WHEN [Status] = 'Cancelled' THEN 1 END) AS CancelledTasks,
        COUNT(CASE WHEN [Priority] = 'Critical' THEN 1 END) AS CriticalTasks,
        COUNT(CASE WHEN [Priority] = 'High' THEN 1 END) AS HighPriorityTasks,
        ISNULL(AVG([Relevance]), 0) AS AverageRelevance,
        ISNULL(SUM([EstimatedHours]), 0) AS TotalEstimatedHours,
        ISNULL(SUM([ActualHours]), 0) AS TotalActualHours,
        COUNT(CASE WHEN [DueDate] < GETUTCDATE() AND [Status] NOT IN ('Completed', 'Cancelled') THEN 1 END) AS OverdueTasks
    FROM [dbo].[WorkItems]
    WHERE [CreatedAt] >= @StartDate 
      AND [CreatedAt] <= @EndDate 
      AND [IsActive] = 1
      AND (@UserId IS NULL OR [AssignedTo] = @UserId);
END
GO

-- Procedimiento para actualizar el estado de una tarea
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UpdateWorkItemStatus]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[UpdateWorkItemStatus];
GO

CREATE PROCEDURE [dbo].[UpdateWorkItemStatus]
    @WorkItemId INT,
    @NewStatus NVARCHAR(20),
    @UpdatedBy INT,
    @ActualHours DECIMAL(5,2) = NULL,
    @Notes NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        DECLARE @OldStatus NVARCHAR(20);
        SELECT @OldStatus = [Status] FROM [dbo].[WorkItems] WHERE [Id] = @WorkItemId;
        
        -- Actualizar el WorkItem
        UPDATE [dbo].[WorkItems]
        SET [Status] = @NewStatus,
            [ActualHours] = ISNULL(@ActualHours, [ActualHours]),
            [CompletedDate] = CASE WHEN @NewStatus = 'Completed' THEN GETUTCDATE() ELSE [CompletedDate] END,
            [UpdatedAt] = GETUTCDATE()
        WHERE [Id] = @WorkItemId AND [IsActive] = 1;
        
        -- Registrar en el historial
        INSERT INTO [dbo].[WorkItemHistory] ([WorkItemId], [ChangedBy], [ChangeType], [OldValue], [NewValue], [Notes])
        VALUES (@WorkItemId, @UpdatedBy, 'StatusChanged', @OldStatus, @NewStatus, @Notes);
        
        COMMIT TRANSACTION;
        
        SELECT 'Success' AS Result, 'Work item status updated successfully' AS Message;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT 'Error' AS Result, ERROR_MESSAGE() AS Message;
    END CATCH
END
GO

-- =============================================
-- Mensaje de finalización
-- =============================================
PRINT 'Base de datos InventoryManagementDb creada exitosamente.';
PRINT 'Tablas: Users, Products, Transactions, WorkItems, WorkAssignments, WorkItemHistory';
PRINT 'Índices y constraints aplicados.';
PRINT 'Datos de prueba insertados.';
PRINT 'Stored procedures creados.';
PRINT 'Sistema de asignación de trabajo implementado con manejo de fechas y relevancia.';
GO
