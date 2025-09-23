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
-- =============================================
-- Procedimientos para evaluación de saturación de usuarios
-- =============================================

-- Procedimiento para evaluar saturación de un usuario específico
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EvaluateUserSaturation]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[EvaluateUserSaturation];
GO

CREATE PROCEDURE [dbo].[EvaluateUserSaturation]
    @UserId INT,
    @MaxWorkloadHours DECIMAL(5,2) = 40.0
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @CurrentWorkloadHours DECIMAL(5,2) = 0;
    DECLARE @IsSaturated BIT = 0;
    DECLARE @SaturationPercentage DECIMAL(5,2) = 0;
    DECLARE @AvailableHours DECIMAL(5,2) = 0;
    DECLARE @AssignedProductsCount INT = 0;
    DECLARE @UrgentProductsCount INT = 0;
    DECLARE @OverdueProductsCount INT = 0;
    
    -- Calcular carga de trabajo actual
    SELECT @CurrentWorkloadHours = ISNULL(SUM([EstimatedWorkHours]), 0),
           @AssignedProductsCount = COUNT(*),
           @UrgentProductsCount = SUM(CASE WHEN [RequiresUrgentWork] = 1 THEN 1 ELSE 0 END),
           @OverdueProductsCount = SUM(CASE 
               WHEN [WorkDueDate] IS NOT NULL 
                    AND [WorkDueDate] < GETUTCDATE() 
                    AND [WorkStatus] NOT IN ('Completed', 'Cancelled') 
               THEN 1 ELSE 0 END)
    FROM [dbo].[Products]
    WHERE [AssignedUserId] = @UserId 
      AND [IsActive] = 1
      AND [WorkStatus] NOT IN ('Completed', 'Cancelled');
    
    -- Calcular métricas
    SET @IsSaturated = CASE WHEN @CurrentWorkloadHours >= @MaxWorkloadHours THEN 1 ELSE 0 END;
    SET @SaturationPercentage = CASE WHEN @MaxWorkloadHours > 0 THEN (@CurrentWorkloadHours / @MaxWorkloadHours) * 100 ELSE 0 END;
    SET @AvailableHours = CASE WHEN @MaxWorkloadHours > @CurrentWorkloadHours THEN @MaxWorkloadHours - @CurrentWorkloadHours ELSE 0 END;
    
    -- Retornar resultados
    SELECT 
        @UserId AS UserId,
        @CurrentWorkloadHours AS CurrentWorkloadHours,
        @MaxWorkloadHours AS MaxWorkloadHours,
        @IsSaturated AS IsSaturated,
        @SaturationPercentage AS SaturationPercentage,
        @AvailableHours AS AvailableHours,
        @AssignedProductsCount AS AssignedProductsCount,
        @UrgentProductsCount AS UrgentProductsCount,
        @OverdueProductsCount AS OverdueProductsCount,
        CASE 
            WHEN @SaturationPercentage >= 150 THEN 'Critical'
            WHEN @SaturationPercentage >= 120 THEN 'High'
            WHEN @SaturationPercentage >= 100 THEN 'Medium'
            ELSE 'Low'
        END AS SaturationLevel,
        GETUTCDATE() AS EvaluationTimestamp;
END
GO

-- Procedimiento para obtener usuarios saturados
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSaturatedUsers]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[GetSaturatedUsers];
GO

CREATE PROCEDURE [dbo].[GetSaturatedUsers]
    @MaxWorkloadHours DECIMAL(5,2) = 40.0
AS
BEGIN
    SET NOCOUNT ON;
    
    WITH UserWorkloads AS (
        SELECT 
            [AssignedUserId] AS UserId,
            ISNULL(SUM([EstimatedWorkHours]), 0) AS CurrentWorkloadHours,
            COUNT(*) AS AssignedProductsCount,
            SUM(CASE WHEN [RequiresUrgentWork] = 1 THEN 1 ELSE 0 END) AS UrgentProductsCount,
            SUM(CASE 
                WHEN [WorkDueDate] IS NOT NULL 
                     AND [WorkDueDate] < GETUTCDATE() 
                     AND [WorkStatus] NOT IN ('Completed', 'Cancelled') 
                THEN 1 ELSE 0 END) AS OverdueProductsCount,
            AVG(CAST([WorkPriority] AS DECIMAL(5,2))) AS AveragePriority,
            MIN([WorkDueDate]) AS EarliestDueDate
        FROM [dbo].[Products]
        WHERE [AssignedUserId] IS NOT NULL
          AND [IsActive] = 1
          AND [WorkStatus] NOT IN ('Completed', 'Cancelled')
        GROUP BY [AssignedUserId]
    )
    SELECT 
        UserId,
        CurrentWorkloadHours,
        @MaxWorkloadHours AS MaxWorkloadHours,
        (CurrentWorkloadHours / @MaxWorkloadHours) * 100 AS SaturationPercentage,
        AssignedProductsCount,
        UrgentProductsCount,
        OverdueProductsCount,
        ISNULL(AveragePriority, 5.0) AS AveragePriority,
        EarliestDueDate,
        CASE 
            WHEN (CurrentWorkloadHours / @MaxWorkloadHours) * 100 >= 150 THEN 'Critical'
            WHEN (CurrentWorkloadHours / @MaxWorkloadHours) * 100 >= 120 THEN 'High'
            WHEN (CurrentWorkloadHours / @MaxWorkloadHours) * 100 >= 100 THEN 'Medium'
            ELSE 'Low'
        END AS SaturationLevel
    FROM UserWorkloads
    WHERE CurrentWorkloadHours >= @MaxWorkloadHours
    ORDER BY CurrentWorkloadHours DESC;
END
GO

-- Procedimiento para obtener usuarios disponibles
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetAvailableUsers]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[GetAvailableUsers];
GO

CREATE PROCEDURE [dbo].[GetAvailableUsers]
    @MaxWorkloadHours DECIMAL(5,2) = 40.0,
    @MinAvailableHours DECIMAL(5,2) = 1.0
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Simular usuarios activos (en un escenario real, esto vendría de una tabla de usuarios)
    WITH AllUsers AS (
        SELECT 1 AS UserId UNION SELECT 2 UNION SELECT 3 UNION SELECT 4 UNION SELECT 5 UNION
        SELECT 6 UNION SELECT 7 UNION SELECT 8 UNION SELECT 9 UNION SELECT 10
    ),
    UserWorkloads AS (
        SELECT 
            u.UserId,
            ISNULL(SUM(p.[EstimatedWorkHours]), 0) AS CurrentWorkloadHours,
            COUNT(p.Id) AS AssignedProductsCount,
            MAX(p.[WorkAssignedDate]) AS LastAssignmentDate
        FROM AllUsers u
        LEFT JOIN [dbo].[Products] p ON u.UserId = p.[AssignedUserId] 
                                     AND p.[IsActive] = 1 
                                     AND p.[WorkStatus] NOT IN ('Completed', 'Cancelled')
        GROUP BY u.UserId
    )
    SELECT 
        UserId,
        CurrentWorkloadHours,
        @MaxWorkloadHours - CurrentWorkloadHours AS AvailableHours,
        ((@MaxWorkloadHours - CurrentWorkloadHours) / @MaxWorkloadHours) * 100 AS AvailabilityPercentage,
        AssignedProductsCount,
        LastAssignmentDate,
        CASE 
            WHEN ((@MaxWorkloadHours - CurrentWorkloadHours) / @MaxWorkloadHours) * 100 >= 70 THEN 'High'
            WHEN ((@MaxWorkloadHours - CurrentWorkloadHours) / @MaxWorkloadHours) * 100 >= 30 THEN 'Medium'
            ELSE 'Low'
        END AS AvailabilityLevel
    FROM UserWorkloads
    WHERE (@MaxWorkloadHours - CurrentWorkloadHours) >= @MinAvailableHours
    ORDER BY AvailableHours DESC;
END
GO

-- Procedimiento para estadísticas de saturación del sistema
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetSystemSaturationStats]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[GetSystemSaturationStats];
GO

CREATE PROCEDURE [dbo].[GetSystemSaturationStats]
    @MaxWorkloadHours DECIMAL(5,2) = 40.0
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @TotalActiveUsers INT;
    DECLARE @SaturatedUsersCount INT;
    DECLARE @TotalWorkloadHours DECIMAL(10,2);
    DECLARE @TotalAssignedProducts INT;
    DECLARE @TotalUrgentProducts INT;
    DECLARE @TotalOverdueProducts INT;
    DECLARE @AverageSystemSaturation DECIMAL(5,2);
    DECLARE @SystemEfficiency DECIMAL(5,2);
    
    -- Calcular usuarios únicos con asignaciones
    SELECT @TotalActiveUsers = COUNT(DISTINCT [AssignedUserId])
    FROM [dbo].[Products]
    WHERE [AssignedUserId] IS NOT NULL AND [IsActive] = 1;
    
    -- Calcular usuarios saturados
    WITH UserWorkloads AS (
        SELECT 
            [AssignedUserId],
            SUM([EstimatedWorkHours]) AS WorkloadHours
        FROM [dbo].[Products]
        WHERE [AssignedUserId] IS NOT NULL 
          AND [IsActive] = 1 
          AND [WorkStatus] NOT IN ('Completed', 'Cancelled')
        GROUP BY [AssignedUserId]
    )
    SELECT @SaturatedUsersCount = COUNT(*),
           @TotalWorkloadHours = SUM(ISNULL(WorkloadHours, 0)),
           @AverageSystemSaturation = AVG((WorkloadHours / @MaxWorkloadHours) * 100)
    FROM UserWorkloads
    WHERE WorkloadHours >= @MaxWorkloadHours;
    
    -- Calcular totales de productos
    SELECT @TotalAssignedProducts = COUNT(*)
    FROM [dbo].[Products]
    WHERE [AssignedUserId] IS NOT NULL AND [IsActive] = 1;
    
    SELECT @TotalUrgentProducts = COUNT(*)
    FROM [dbo].[Products]
    WHERE [RequiresUrgentWork] = 1 AND [IsActive] = 1;
    
    SELECT @TotalOverdueProducts = COUNT(*)
    FROM [dbo].[Products]
    WHERE [WorkDueDate] IS NOT NULL 
      AND [WorkDueDate] < GETUTCDATE()
      AND [WorkStatus] NOT IN ('Completed', 'Cancelled')
      AND [IsActive] = 1;
    
    -- Calcular eficiencia del sistema
    SET @SystemEfficiency = CASE 
        WHEN @TotalActiveUsers > 0 
        THEN (@TotalWorkloadHours / (@TotalActiveUsers * @MaxWorkloadHours)) * 100
        ELSE 0 
    END;
    
    -- Retornar estadísticas
    SELECT 
        ISNULL(@TotalActiveUsers, 0) AS TotalActiveUsers,
        ISNULL(@SaturatedUsersCount, 0) AS SaturatedUsersCount,
        @TotalActiveUsers - ISNULL(@SaturatedUsersCount, 0) AS AvailableUsersCount,
        ISNULL(@AverageSystemSaturation, 0) AS AverageSystemSaturation,
        ISNULL(@SystemEfficiency, 0) AS SystemEfficiency,
        ISNULL(@TotalWorkloadHours, 0) AS TotalWorkloadHours,
        @TotalActiveUsers * @MaxWorkloadHours AS TotalCapacityHours,
        ISNULL(@TotalAssignedProducts, 0) AS TotalAssignedProducts,
        ISNULL(@TotalUrgentProducts, 0) AS TotalUrgentProducts,
        ISNULL(@TotalOverdueProducts, 0) AS TotalOverdueProducts,
        CASE 
            WHEN ISNULL(@SaturatedUsersCount, 0) = 0 AND ISNULL(@SystemEfficiency, 0) >= 80 THEN 'Excellent'
            WHEN ISNULL(@SaturatedUsersCount, 0) <= @TotalActiveUsers * 0.2 AND ISNULL(@SystemEfficiency, 0) >= 70 THEN 'Good'
            WHEN ISNULL(@SaturatedUsersCount, 0) <= @TotalActiveUsers * 0.4 AND ISNULL(@SystemEfficiency, 0) >= 60 THEN 'Warning'
            ELSE 'Critical'
        END AS OverallSystemHealth,
        GETUTCDATE() AS EvaluationTimestamp;
END
GO

-- =============================================
-- Procedimientos para lógica de asignación y ordenamiento de ítems pendientes
-- =============================================

-- Procedimiento para obtener ítems pendientes ordenados inteligentemente
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[GetPendingItemsWithIntelligentOrdering]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[GetPendingItemsWithIntelligentOrdering];
GO

CREATE PROCEDURE [dbo].[GetPendingItemsWithIntelligentOrdering]
    @ItemType NVARCHAR(20) = 'ALL', -- 'PRODUCTS', 'WORKITEMS', 'ALL'
    @MaxResults INT = 50,
    @PriorityThreshold INT = 5,
    @UrgentOnly BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Crear tabla temporal para combinar todos los ítems pendientes
    CREATE TABLE #PendingItems (
        ItemId INT,
        ItemType NVARCHAR(20),
        Title NVARCHAR(200),
        Priority INT,
        IsUrgent BIT,
        DueDate DATETIME2,
        EstimatedHours DECIMAL(5,2),
        CreatedAt DATETIME2,
        Category NVARCHAR(100),
        Relevance INT,
        AssignedUserId INT,
        Status NVARCHAR(50),
        -- Campos calculados para ordenamiento inteligente
        UrgencyScore INT,
        TimeScore INT,
        RelevanceScore INT,
        TotalScore INT
    );
    
    -- Insertar productos pendientes
    IF @ItemType IN ('PRODUCTS', 'ALL')
    BEGIN
        INSERT INTO #PendingItems (
            ItemId, ItemType, Title, Priority, IsUrgent, DueDate, EstimatedHours, 
            CreatedAt, Category, Relevance, AssignedUserId, Status
        )
        SELECT 
            p.Id,
            'PRODUCT',
            p.Name,
            p.WorkPriority,
            p.RequiresUrgentWork,
            p.WorkDueDate,
            p.EstimatedWorkHours,
            p.CreatedAt,
            p.Category,
            CASE 
                WHEN p.WorkPriority >= 8 THEN 10
                WHEN p.WorkPriority >= 6 THEN 7
                WHEN p.WorkPriority >= 4 THEN 5
                ELSE 3
            END,
            p.AssignedUserId,
            ISNULL(p.WorkStatus, 'Pending')
        FROM Products p
        WHERE p.IsActive = 1
          AND (p.AssignedUserId IS NULL OR p.WorkStatus IN ('Pending', 'Assigned'))
          AND p.WorkPriority >= @PriorityThreshold
          AND (@UrgentOnly = 0 OR p.RequiresUrgentWork = 1);
    END
    
    -- Insertar work items pendientes
    IF @ItemType IN ('WORKITEMS', 'ALL')
    BEGIN
        INSERT INTO #PendingItems (
            ItemId, ItemType, Title, Priority, IsUrgent, DueDate, EstimatedHours, 
            CreatedAt, Category, Relevance, AssignedUserId, Status
        )
        SELECT 
            wi.Id,
            'WORKITEM',
            wi.Title,
            CASE wi.Priority
                WHEN 'High' THEN 8
                WHEN 'Medium' THEN 5
                WHEN 'Low' THEN 2
                ELSE 5
            END,
            CASE WHEN wi.Priority = 'High' AND DATEDIFF(DAY, GETUTCDATE(), wi.DueDate) <= 2 THEN 1 ELSE 0 END,
            wi.DueDate,
            wi.EstimatedHours,
            wi.CreatedAt,
            wi.Category,
            wi.Relevance,
            wi.AssignedTo,
            wi.Status
        FROM WorkItems wi
        WHERE wi.IsActive = 1
          AND (wi.AssignedTo IS NULL OR wi.Status IN ('Pending', 'Assigned'))
          AND wi.Relevance >= (@PriorityThreshold / 2)
          AND (@UrgentOnly = 0 OR (wi.Priority = 'High' AND DATEDIFF(DAY, GETUTCDATE(), wi.DueDate) <= 2));
    END
    
    -- Calcular scores para ordenamiento inteligente
    UPDATE #PendingItems
    SET UrgencyScore = CASE 
                        WHEN IsUrgent = 1 THEN 100
                        WHEN Priority >= 8 THEN 80
                        WHEN Priority >= 6 THEN 60
                        WHEN Priority >= 4 THEN 40
                        ELSE 20
                      END,
        TimeScore = CASE 
                     WHEN DueDate IS NULL THEN 10
                     WHEN DueDate < GETUTCDATE() THEN 100 -- Vencido
                     WHEN DATEDIFF(DAY, GETUTCDATE(), DueDate) <= 1 THEN 90 -- Vence mañana
                     WHEN DATEDIFF(DAY, GETUTCDATE(), DueDate) <= 3 THEN 70 -- Vence en 3 días
                     WHEN DATEDIFF(DAY, GETUTCDATE(), DueDate) <= 7 THEN 50 -- Vence en una semana
                     ELSE 20
                   END,
        RelevanceScore = Relevance * 10;
    
    -- Calcular score total ponderado
    UPDATE #PendingItems
    SET TotalScore = (UrgencyScore * 0.4) + (TimeScore * 0.35) + (RelevanceScore * 0.25);
    
    -- Retornar ítems ordenados inteligentemente
    SELECT TOP (@MaxResults)
        ItemId,
        ItemType,
        Title,
        Priority,
        IsUrgent,
        DueDate,
        EstimatedHours,
        CreatedAt,
        Category,
        Relevance,
        AssignedUserId,
        Status,
        UrgencyScore,
        TimeScore,
        RelevanceScore,
        TotalScore,
        -- Información adicional para decisiones de asignación
        CASE 
            WHEN DueDate IS NOT NULL AND DueDate < GETUTCDATE() THEN 'OVERDUE'
            WHEN DueDate IS NOT NULL AND DATEDIFF(DAY, GETUTCDATE(), DueDate) <= 1 THEN 'CRITICAL'
            WHEN IsUrgent = 1 AND Priority >= 8 THEN 'HIGH_PRIORITY'
            WHEN Priority >= 6 THEN 'MEDIUM_PRIORITY'
            ELSE 'NORMAL'
        END AS AssignmentCategory,
        CASE 
            WHEN TotalScore >= 90 THEN 'Immediate'
            WHEN TotalScore >= 70 THEN 'High'
            WHEN TotalScore >= 50 THEN 'Medium'
            WHEN TotalScore >= 30 THEN 'Low'
            ELSE 'Deferred'
        END AS RecommendedPriority
    FROM #PendingItems
    ORDER BY TotalScore DESC, DueDate ASC, CreatedAt ASC;
    
    DROP TABLE #PendingItems;
END
GO

-- Procedimiento para asignación inteligente de ítems
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[AssignItemIntelligently]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[AssignItemIntelligently];
GO

CREATE PROCEDURE [dbo].[AssignItemIntelligently]
    @ItemId INT,
    @ItemType NVARCHAR(20), -- 'PRODUCT' o 'WORKITEM'
    @AssignedTo INT,
    @AssignedBy INT,
    @DueDate DATETIME2 = NULL,
    @Notes NVARCHAR(1000) = NULL,
    @MaxWorkloadHours DECIMAL(5,2) = 40.0
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Result NVARCHAR(50) = 'Success';
    DECLARE @Message NVARCHAR(1000) = '';
    DECLARE @UserCurrentWorkload DECIMAL(5,2) = 0;
    DECLARE @ItemEstimatedHours DECIMAL(5,2) = 0;
    DECLARE @UserSaturationAfterAssignment DECIMAL(5,2) = 0;
    
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Verificar carga actual del usuario
        SELECT @UserCurrentWorkload = ISNULL(SUM([EstimatedWorkHours]), 0)
        FROM [dbo].[Products]
        WHERE [AssignedUserId] = @AssignedTo 
          AND [IsActive] = 1 
          AND [WorkStatus] NOT IN ('Completed', 'Cancelled');
        
        -- Agregar horas de WorkItems si existen
        SELECT @UserCurrentWorkload = @UserCurrentWorkload + ISNULL(SUM([EstimatedHours]), 0)
        FROM [dbo].[WorkItems]
        WHERE [AssignedTo] = @AssignedTo 
          AND [IsActive] = 1 
          AND [Status] NOT IN ('Completed', 'Cancelled');
        
        -- Obtener horas estimadas del ítem a asignar
        IF @ItemType = 'PRODUCT'
        BEGIN
            SELECT @ItemEstimatedHours = ISNULL([EstimatedWorkHours], 0)
            FROM [dbo].[Products]
            WHERE [Id] = @ItemId AND [IsActive] = 1;
        END
        ELSE IF @ItemType = 'WORKITEM'
        BEGIN
            SELECT @ItemEstimatedHours = ISNULL([EstimatedHours], 0)
            FROM [dbo].[WorkItems]
            WHERE [Id] = @ItemId AND [IsActive] = 1;
        END
        
        -- Calcular saturación después de la asignación
        SET @UserSaturationAfterAssignment = ((@UserCurrentWorkload + @ItemEstimatedHours) / @MaxWorkloadHours) * 100;
        
        -- Verificar si la asignación es segura
        IF @UserSaturationAfterAssignment > 120 -- Más del 120% es crítico
        BEGIN
            SET @Result = 'Warning';
            SET @Message = 'Asignación resultará en sobrecarga crítica del usuario (>' + CAST(@UserSaturationAfterAssignment AS NVARCHAR(10)) + '%). Considere redistribuir trabajo existente.';
        END
        ELSE IF @UserSaturationAfterAssignment > 100
        BEGIN
            SET @Result = 'Caution';
            SET @Message = 'Asignación resultará en saturación del usuario (' + CAST(@UserSaturationAfterAssignment AS NVARCHAR(10)) + '%). Monitorear de cerca.';
        END
        
        -- Proceder con la asignación
        IF @ItemType = 'PRODUCT'
        BEGIN
            UPDATE [dbo].[Products]
            SET [AssignedUserId] = @AssignedTo,
                [WorkAssignedDate] = GETUTCDATE(),
                [WorkDueDate] = @DueDate,
                [WorkStatus] = 'Assigned',
                [UpdatedAt] = GETUTCDATE()
            WHERE [Id] = @ItemId AND [IsActive] = 1;
            
            SET @Message = @Message + ' Producto asignado exitosamente.';
        END
        ELSE IF @ItemType = 'WORKITEM'
        BEGIN
            UPDATE [dbo].[WorkItems]
            SET [AssignedTo] = @AssignedTo,
                [DueDate] = @DueDate,
                [Status] = 'Assigned',
                [UpdatedAt] = GETUTCDATE()
            WHERE [Id] = @ItemId AND [IsActive] = 1;
            
            -- Crear registro en WorkAssignments
            INSERT INTO [dbo].[WorkAssignments] ([WorkItemId], [AssignedTo], [AssignedBy], [DueDate], [Notes])
            VALUES (@ItemId, @AssignedTo, @AssignedBy, @DueDate, @Notes);
            
            -- Registrar en historial
            INSERT INTO [dbo].[WorkItemHistory] ([WorkItemId], [ChangedBy], [ChangeType], [NewValue], [Notes])
            VALUES (@ItemId, @AssignedBy, 'Assigned', CAST(@AssignedTo AS NVARCHAR(50)), @Notes);
            
            SET @Message = @Message + ' Work item asignado exitosamente.';
        END
        
        COMMIT TRANSACTION;
        
        -- Retornar resultado con información de saturación
        SELECT 
            @Result AS Result,
            @Message AS Message,
            @ItemId AS ItemId,
            @ItemType AS ItemType,
            @AssignedTo AS AssignedTo,
            @UserCurrentWorkload AS PreviousWorkloadHours,
            @UserCurrentWorkload + @ItemEstimatedHours AS NewWorkloadHours,
            @UserSaturationAfterAssignment AS SaturationPercentage,
            CASE 
                WHEN @UserSaturationAfterAssignment >= 120 THEN 'Critical'
                WHEN @UserSaturationAfterAssignment >= 100 THEN 'High'
                WHEN @UserSaturationAfterAssignment >= 80 THEN 'Medium'
                ELSE 'Normal'
            END AS SaturationLevel,
            GETUTCDATE() AS AssignmentTimestamp;
            
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        
        SELECT 
            'Error' AS Result,
            ERROR_MESSAGE() AS Message,
            @ItemId AS ItemId,
            @ItemType AS ItemType,
            NULL AS AssignedTo,
            NULL AS PreviousWorkloadHours,
            NULL AS NewWorkloadHours,
            NULL AS SaturationPercentage,
            NULL AS SaturationLevel,
            GETUTCDATE() AS AssignmentTimestamp;
    END CATCH
END
GO

-- =============================================
-- Mensaje de finalización
-- =============================================
-- Procedimientos para identificar ítems próximos a vencer y estrategia de carga
-- =============================================

-- Procedimiento para identificar ítems próximos a vencer
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[IdentifyNearDueItems]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[IdentifyNearDueItems];
GO

CREATE PROCEDURE [dbo].[IdentifyNearDueItems]
    @DaysThreshold INT = 3,
    @ItemType NVARCHAR(20) = 'ALL', -- 'PRODUCTS', 'WORKITEMS', 'ALL'
    @IncludeAssigned BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @ThresholdDate DATETIME2 = DATEADD(DAY, @DaysThreshold, GETUTCDATE());
    
    -- Crear tabla temporal para resultados
    CREATE TABLE #NearDueItems (
        ItemId INT,
        ItemType NVARCHAR(20),
        Title NVARCHAR(200),
        DueDate DATETIME2,
        DaysUntilDue INT,
        Priority INT,
        IsUrgent BIT,
        EstimatedHours DECIMAL(5,2),
        AssignedUserId INT,
        Status NVARCHAR(50),
        Category NVARCHAR(100),
        CriticalityLevel NVARCHAR(20)
    );
    
    -- Identificar productos próximos a vencer
    IF @ItemType IN ('PRODUCTS', 'ALL')
    BEGIN
        INSERT INTO #NearDueItems (
            ItemId, ItemType, Title, DueDate, DaysUntilDue, Priority, IsUrgent, 
            EstimatedHours, AssignedUserId, Status, Category, CriticalityLevel
        )
        SELECT 
            p.Id,
            'PRODUCT',
            p.Name,
            p.WorkDueDate,
            DATEDIFF(DAY, GETUTCDATE(), p.WorkDueDate),
            p.WorkPriority,
            p.RequiresUrgentWork,
            p.EstimatedWorkHours,
            p.AssignedUserId,
            ISNULL(p.WorkStatus, 'Pending'),
            p.Category,
            CASE 
                WHEN DATEDIFF(DAY, GETUTCDATE(), p.WorkDueDate) <= 1 THEN 'CRITICAL'
                WHEN DATEDIFF(DAY, GETUTCDATE(), p.WorkDueDate) <= 2 THEN 'HIGH'
                ELSE 'MEDIUM'
            END
        FROM Products p
        WHERE p.IsActive = 1
          AND p.WorkDueDate IS NOT NULL
          AND p.WorkDueDate >= GETUTCDATE()
          AND p.WorkDueDate <= @ThresholdDate
          AND p.WorkStatus NOT IN ('Completed', 'Cancelled')
          AND (@IncludeAssigned = 1 OR p.AssignedUserId IS NULL);
    END
    
    -- Identificar work items próximos a vencer
    IF @ItemType IN ('WORKITEMS', 'ALL')
    BEGIN
        INSERT INTO #NearDueItems (
            ItemId, ItemType, Title, DueDate, DaysUntilDue, Priority, IsUrgent, 
            EstimatedHours, AssignedUserId, Status, Category, CriticalityLevel
        )
        SELECT 
            wi.Id,
            'WORKITEM',
            wi.Title,
            wi.DueDate,
            DATEDIFF(DAY, GETUTCDATE(), wi.DueDate),
            CASE wi.Priority
                WHEN 'High' THEN 8
                WHEN 'Medium' THEN 5
                WHEN 'Low' THEN 2
                ELSE 5
            END,
            CASE WHEN wi.Priority = 'High' THEN 1 ELSE 0 END,
            wi.EstimatedHours,
            wi.AssignedTo,
            wi.Status,
            wi.Category,
            CASE 
                WHEN DATEDIFF(DAY, GETUTCDATE(), wi.DueDate) <= 1 THEN 'CRITICAL'
                WHEN DATEDIFF(DAY, GETUTCDATE(), wi.DueDate) <= 2 THEN 'HIGH'
                ELSE 'MEDIUM'
            END
        FROM WorkItems wi
        WHERE wi.IsActive = 1
          AND wi.DueDate IS NOT NULL
          AND wi.DueDate >= GETUTCDATE()
          AND wi.DueDate <= @ThresholdDate
          AND wi.Status NOT IN ('Completed', 'Cancelled')
          AND (@IncludeAssigned = 1 OR wi.AssignedTo IS NULL);
    END
    
    -- Retornar resultados ordenados por criticidad y fecha
    SELECT 
        ItemId,
        ItemType,
        Title,
        DueDate,
        DaysUntilDue,
        Priority,
        IsUrgent,
        EstimatedHours,
        AssignedUserId,
        Status,
        Category,
        CriticalityLevel,
        CASE 
            WHEN DaysUntilDue <= 0 THEN 'OVERDUE'
            WHEN DaysUntilDue <= 1 THEN 'DUE_TODAY_TOMORROW'
            WHEN DaysUntilDue <= 2 THEN 'DUE_VERY_SOON'
            ELSE 'DUE_SOON'
        END AS UrgencyCategory
    FROM #NearDueItems
    ORDER BY DaysUntilDue ASC, Priority DESC, IsUrgent DESC;
    
    DROP TABLE #NearDueItems;
END
GO

-- Procedimiento para evaluar carga de trabajo de usuarios
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[EvaluateUserWorkloadDistribution]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[EvaluateUserWorkloadDistribution];
GO

CREATE PROCEDURE [dbo].[EvaluateUserWorkloadDistribution]
    @MaxWorkloadHours DECIMAL(5,2) = 40.0,
    @LowWorkloadThreshold DECIMAL(5,2) = 0.8 -- 80% de capacidad
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Simular usuarios activos (en un sistema real, esto vendría de una tabla de usuarios)
    WITH AllUsers AS (
        SELECT 1 AS UserId, 'Usuario 1' AS UserName UNION ALL
        SELECT 2, 'Usuario 2' UNION ALL
        SELECT 3, 'Usuario 3' UNION ALL
        SELECT 4, 'Usuario 4' UNION ALL
        SELECT 5, 'Usuario 5' UNION ALL
        SELECT 6, 'Usuario 6' UNION ALL
        SELECT 7, 'Usuario 7' UNION ALL
        SELECT 8, 'Usuario 8' UNION ALL
        SELECT 9, 'Usuario 9' UNION ALL
        SELECT 10, 'Usuario 10'
    ),
    UserProductWorkload AS (
        SELECT 
            u.UserId,
            u.UserName,
            ISNULL(SUM(p.EstimatedWorkHours), 0) AS ProductWorkloadHours,
            COUNT(p.Id) AS AssignedProductsCount,
            SUM(CASE WHEN p.RequiresUrgentWork = 1 THEN 1 ELSE 0 END) AS UrgentProductsCount,
            SUM(CASE 
                WHEN p.WorkDueDate IS NOT NULL 
                     AND p.WorkDueDate <= DATEADD(DAY, 3, GETUTCDATE())
                     AND p.WorkDueDate >= GETUTCDATE()
                THEN 1 ELSE 0 END) AS NearDueProductsCount
        FROM AllUsers u
        LEFT JOIN Products p ON u.UserId = p.AssignedUserId 
                             AND p.IsActive = 1 
                             AND p.WorkStatus NOT IN ('Completed', 'Cancelled')
        GROUP BY u.UserId, u.UserName
    ),
    UserWorkItemWorkload AS (
        SELECT 
            u.UserId,
            ISNULL(SUM(wi.EstimatedHours), 0) AS WorkItemWorkloadHours,
            COUNT(wi.Id) AS AssignedWorkItemsCount,
            SUM(CASE WHEN wi.Priority = 'High' THEN 1 ELSE 0 END) AS HighPriorityWorkItemsCount,
            SUM(CASE 
                WHEN wi.DueDate IS NOT NULL 
                     AND wi.DueDate <= DATEADD(DAY, 3, GETUTCDATE())
                     AND wi.DueDate >= GETUTCDATE()
                THEN 1 ELSE 0 END) AS NearDueWorkItemsCount
        FROM AllUsers u
        LEFT JOIN WorkItems wi ON u.UserId = wi.AssignedTo 
                               AND wi.IsActive = 1 
                               AND wi.Status NOT IN ('Completed', 'Cancelled')
        GROUP BY u.UserId
    ),
    CombinedWorkload AS (
        SELECT 
            p.UserId,
            p.UserName,
            p.ProductWorkloadHours,
            w.WorkItemWorkloadHours,
            (p.ProductWorkloadHours + w.WorkItemWorkloadHours) AS TotalWorkloadHours,
            p.AssignedProductsCount,
            w.AssignedWorkItemsCount,
            (p.AssignedProductsCount + w.AssignedWorkItemsCount) AS TotalAssignedItems,
            p.UrgentProductsCount,
            w.HighPriorityWorkItemsCount,
            p.NearDueProductsCount,
            w.NearDueWorkItemsCount,
            (p.NearDueProductsCount + w.NearDueWorkItemsCount) AS TotalNearDueItems
        FROM UserProductWorkload p
        LEFT JOIN UserWorkItemWorkload w ON p.UserId = w.UserId
    )
    SELECT 
        UserId,
        UserName,
        TotalWorkloadHours,
        @MaxWorkloadHours AS MaxCapacityHours,
        (@MaxWorkloadHours - TotalWorkloadHours) AS AvailableCapacityHours,
        (TotalWorkloadHours / @MaxWorkloadHours) * 100 AS WorkloadPercentage,
        TotalAssignedItems,
        UrgentProductsCount,
        HighPriorityWorkItemsCount,
        TotalNearDueItems,
        CASE 
            WHEN (TotalWorkloadHours / @MaxWorkloadHours) <= @LowWorkloadThreshold THEN 'LOW_WORKLOAD'
            WHEN (TotalWorkloadHours / @MaxWorkloadHours) <= 1.0 THEN 'NORMAL_WORKLOAD'
            WHEN (TotalWorkloadHours / @MaxWorkloadHours) <= 1.2 THEN 'HIGH_WORKLOAD'
            ELSE 'OVERLOADED'
        END AS WorkloadCategory,
        CASE 
            WHEN TotalNearDueItems > 3 THEN 'HIGH_PRESSURE'
            WHEN TotalNearDueItems > 1 THEN 'MEDIUM_PRESSURE'
            WHEN TotalNearDueItems > 0 THEN 'LOW_PRESSURE'
            ELSE 'NO_PRESSURE'
        END AS TimePressureLevel,
        CASE 
            WHEN (TotalWorkloadHours / @MaxWorkloadHours) <= @LowWorkloadThreshold 
                 AND TotalNearDueItems <= 1 
            THEN 'AVAILABLE_FOR_ASSIGNMENT'
            WHEN (TotalWorkloadHours / @MaxWorkloadHours) <= 1.0 
                 AND TotalNearDueItems <= 2 
            THEN 'LIMITED_AVAILABILITY'
            ELSE 'NOT_AVAILABLE'
        END AS AssignmentRecommendation,
        ProductWorkloadHours,
        WorkItemWorkloadHours,
        AssignedProductsCount,
        AssignedWorkItemsCount
    FROM CombinedWorkload
    ORDER BY WorkloadPercentage ASC, TotalNearDueItems ASC;
END
GO

-- =============================================
PRINT 'Base de datos InventoryManagementDb creada exitosamente.';
PRINT 'Tablas: Users, Products, Transactions, WorkItems, WorkAssignments, WorkItemHistory';
PRINT 'Índices y constraints aplicados.';
PRINT 'Datos de prueba insertados.';
PRINT 'Stored procedures creados.';
PRINT 'Sistema de asignación de trabajo implementado con manejo de fechas y relevancia.';
PRINT 'Procedimientos de evaluación de saturación de usuarios implementados.';
PRINT 'Lógica de asignación y ordenamiento inteligente de ítems pendientes implementada.';
PRINT 'Gestión de listas de ítems pendientes después de asignación implementada.';
PRINT 'Procedimientos para identificar ítems próximos a vencer y estrategia de carga implementados.';
GO
