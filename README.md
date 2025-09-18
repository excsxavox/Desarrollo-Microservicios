# 🏪 Sistema de Gestión de Inventario - Microservicios

Sistema completo de gestión de inventario desarrollado con arquitectura de microservicios, incluyendo gestión de productos y transacciones con validación de stock en tiempo real.

## 📋 Tabla de Contenidos

- [Características](#-características)
- [Arquitectura](#-arquitectura)
- [Tecnologías](#-tecnologías)
- [Estructura del Proyecto](#-estructura-del-proyecto)
- [Instalación](#-instalación)
- [Configuración](#-configuración)
- [Uso](#-uso)
- [API Endpoints](#-api-endpoints)
- [Base de Datos](#-base-de-datos)
- [Comunicación entre Microservicios](#-comunicación-entre-microservicios)
- [Evidencias](#-evidencias)

## ✨ Características

### 🛍️ Microservicio de Productos
- **CRUD completo** de productos con validación de datos
- **Filtros dinámicos** por nombre, categoría y estado
- **Paginación** con ordenamiento personalizable
- **Gestión de stock** en tiempo real
- **Categorización** automática de productos
- **Validación de datos** robusta con mensajes de error detallados

### 💰 Microservicio de Transacciones
- **Transacciones de compra y venta** con validación de stock
- **Validación automática** de stock disponible para ventas
- **Actualización automática** de stock después de transacciones
- **Historial completo** de transacciones por producto
- **Filtros avanzados** por fecha, tipo y producto
- **Comunicación síncrona** con el microservicio de productos

### 🔄 Comunicación entre Microservicios
- **Validación de productos** antes de procesar transacciones
- **Actualización de stock** en tiempo real
- **Manejo de errores** y rollback automático
- **Logging detallado** para auditoría

## 🏗️ Arquitectura

```
┌─────────────────┐    ┌─────────────────┐
│   Frontend      │    │   Frontend      │
│   (Angular)     │    │   (React)       │
└─────────┬───────┘    └─────────┬───────┘
          │                      │
          └──────────┬───────────┘
                     │
          ┌──────────▼───────────┐
          │   API Gateway        │
          │   (Load Balancer)    │
          └──────────┬───────────┘
                     │
    ┌────────────────┼────────────────┐
    │                │                │
┌───▼────┐    ┌─────▼─────┐    ┌─────▼─────┐
│Product │    │Transaction│    │   User    │
│Service │    │  Service  │    │ Service   │
│:7001   │    │   :7002   │    │  :7003    │
└───┬────┘    └─────┬─────┘    └───────────┘
    │               │
    └───────┬───────┘
            │
    ┌───────▼───────┐
    │   SQL Server  │
    │   Database    │
    └───────────────┘
```

## 🛠️ Tecnologías

### Backend
- **.NET 8.0** - Framework principal
- **ASP.NET Core Web API** - Para crear APIs RESTful
- **Entity Framework Core** - ORM para acceso a datos
- **SQL Server** - Base de datos relacional
- **MediatR** - Patrón CQRS para separación de responsabilidades
- **Swagger/OpenAPI** - Documentación automática de APIs
- **CORS** - Para comunicación con frontend

### Frontend (Próximamente)
- **Angular 17+** - Framework frontend
- **TypeScript** - Lenguaje de programación
- **Bootstrap/Tailwind CSS** - Framework de estilos
- **RxJS** - Programación reactiva
- **Angular Material** - Componentes UI

### Herramientas de Desarrollo
- **Visual Studio 2022** - IDE principal
- **SQL Server Management Studio** - Gestión de base de datos
- **Postman** - Pruebas de API
- **Git** - Control de versiones

## 📁 Estructura del Proyecto

```
📦 InventoryManagementSystem/
├── 📁 back/                          # Microservicios backend
│   ├── 📁 ProductService/            # Microservicio de productos
│   │   ├── 📁 Controllers/           # Controladores API
│   │   ├── 📁 Data/                  # Repositorios y DbContext
│   │   ├── 📁 Models/                # Entidades de dominio
│   │   ├── 📁 Services/              # Lógica de negocio
│   │   ├── 📄 Program.cs             # Configuración de la aplicación
│   │   └── 📄 appsettings.json       # Configuración
│   └── 📁 TransactionService/        # Microservicio de transacciones
│       ├── 📁 Controllers/           # Controladores API
│       ├── 📁 Data/                  # Repositorios y DbContext
│       ├── 📁 Models/                # Entidades de dominio
│       ├── 📁 Services/              # Lógica de negocio
│       ├── 📄 Program.cs             # Configuración de la aplicación
│       └── 📄 appsettings.json       # Configuración
├── 📁 front/                         # Aplicación frontend (próximamente)
├── 📄 DatabaseScript.sql             # Script de creación de base de datos
└── 📄 README.md                      # Este archivo
```

## 🚀 Instalación

### Prerrequisitos

- **.NET 8.0 SDK** o superior
- **SQL Server** (LocalDB, Express o Developer)
- **Visual Studio 2022** o **Visual Studio Code**
- **Git** para clonar el repositorio

### Pasos de Instalación

1. **Clonar el repositorio**
   ```bash
   git clone <url-del-repositorio>
   cd InventoryManagementSystem
   ```

2. **Configurar la base de datos**
   ```sql
   -- Ejecutar el script DatabaseScript.sql en SQL Server
   -- O usar Entity Framework para crear automáticamente las tablas
   ```

3. **Restaurar paquetes NuGet**
   ```bash
   # En la carpeta back/ProductService
   dotnet restore
   
   # En la carpeta back/TransactionService
   dotnet restore
   ```

4. **Configurar las cadenas de conexión**
   - Editar `back/ProductService/appsettings.json`
   - Editar `back/TransactionService/appsettings.json`

## ⚙️ Configuración

### Configuración de Base de Datos

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProductServiceDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### Configuración de Microservicios

```json
{
  "ProductServiceUrl": "https://localhost:7001",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## 🎯 Uso

### Ejecutar los Microservicios

1. **ProductService** (Puerto 7001)
   ```bash
   cd back/ProductService
   dotnet run
   ```

2. **TransactionService** (Puerto 7002)
   ```bash
   cd back/TransactionService
   dotnet run
   ```

### Acceder a la Documentación API

- **ProductService Swagger**: https://localhost:7001
- **TransactionService Swagger**: https://localhost:7002

## 📡 API Endpoints

### 🛍️ ProductService API

#### Productos
- `GET /api/products` - Obtener lista paginada de productos
- `GET /api/products/{id}` - Obtener producto por ID
- `POST /api/products` - Crear nuevo producto
- `PUT /api/products/{id}` - Actualizar producto
- `DELETE /api/products/{id}` - Eliminar producto
- `GET /api/products/categories` - Obtener categorías disponibles
- `GET /api/products/{id}/stock` - Obtener stock actual
- `PUT /api/products/{id}/stock` - Actualizar stock

#### Parámetros de Consulta
- `pageNumber` - Número de página (por defecto: 1)
- `pageSize` - Tamaño de página (por defecto: 10)
- `nameFilter` - Filtro por nombre
- `categoryFilter` - Filtro por categoría
- `isActiveFilter` - Filtro por productos activos
- `sortBy` - Campo de ordenamiento
- `sortDirection` - Dirección (asc/desc)

### 💰 TransactionService API

#### Transacciones
- `GET /api/transactions` - Obtener lista paginada de transacciones
- `GET /api/transactions/{id}` - Obtener transacción por ID
- `POST /api/transactions` - Crear nueva transacción
- `PUT /api/transactions/{id}` - Actualizar transacción
- `DELETE /api/transactions/{id}` - Eliminar transacción
- `GET /api/transactions/product/{productId}/history` - Historial por producto
- `POST /api/transactions/sale` - Procesar venta
- `POST /api/transactions/purchase` - Procesar compra

#### Parámetros de Consulta
- `pageNumber` - Número de página (por defecto: 1)
- `pageSize` - Tamaño de página (por defecto: 10)
- `productId` - Filtro por ID de producto
- `startDate` - Filtro por fecha de inicio
- `endDate` - Filtro por fecha de fin
- `type` - Filtro por tipo (Purchase/Sale)
- `sortBy` - Campo de ordenamiento
- `sortDirection` - Dirección (asc/desc)

## 🗄️ Base de Datos

### Tabla Products
```sql
CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000),
    Category NVARCHAR(100) NOT NULL,
    ImageUrl NVARCHAR(500),
    Price DECIMAL(18,2) NOT NULL,
    Stock INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2,
    IsActive BIT NOT NULL DEFAULT 1
);
```

### Tabla Transactions
```sql
CREATE TABLE Transactions (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Date DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    Type NVARCHAR(50) NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    TotalPrice DECIMAL(18,2) NOT NULL,
    Detail NVARCHAR(500),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
```

## 🔄 Comunicación entre Microservicios

### Flujo de Validación de Stock

1. **TransactionService** recibe solicitud de venta
2. **TransactionService** consulta **ProductService** para validar producto
3. **ProductService** retorna información del producto y stock actual
4. **TransactionService** valida stock suficiente
5. Si hay stock suficiente:
   - Crea transacción de venta
   - Actualiza stock en **ProductService**
6. Si no hay stock suficiente:
   - Retorna error de stock insuficiente

### Endpoints de Comunicación

- `GET /api/products/{id}` - Validar producto
- `GET /api/products/{id}/stock` - Obtener stock
- `PUT /api/products/{id}/stock` - Actualizar stock

## 📊 Evidencias

### Capturas de Pantalla

#### 1. Swagger UI - ProductService
![ProductService Swagger](docs/images/product-service-swagger.png)
*Documentación automática de la API de productos*

#### 2. Swagger UI - TransactionService
![TransactionService Swagger](docs/images/transaction-service-swagger.png)
*Documentación automática de la API de transacciones*

#### 3. Base de Datos - Tabla Products
![Database Products](docs/images/database-products.png)
*Estructura y datos de la tabla Products*

#### 4. Base de Datos - Tabla Transactions
![Database Transactions](docs/images/database-transactions.png)
*Estructura y datos de la tabla Transactions*

#### 5. Pruebas de API - Postman
![Postman Tests](docs/images/postman-tests.png)
*Colección de pruebas de API en Postman*

### Logs de Aplicación

```
[2025-01-17 23:45:12] [INFO] ProductService: Obteniendo productos - Página: 1, Tamaño: 10
[2025-01-17 23:45:13] [INFO] TransactionService: Procesando venta para producto ID: 1, Cantidad: 5
[2025-01-17 23:45:14] [INFO] TransactionService: Venta procesada exitosamente con ID: 1
[2025-01-17 23:45:15] [INFO] ProductService: Stock del producto 1 actualizado exitosamente con cantidad -5
```

## 🚧 Próximas Características

- [ ] **Frontend Angular** con interfaz de usuario completa
- [ ] **Autenticación y autorización** con JWT
- [ ] **Docker** para containerización
- [ ] **Kubernetes** para orquestación
- [ ] **Redis** para caché distribuido
- [ ] **Message Queue** para comunicación asíncrona
- [ ] **Métricas y monitoreo** con Prometheus
- [ ] **Logs centralizados** con ELK Stack

## 🤝 Contribución

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📝 Licencia

Este proyecto está bajo la Licencia MIT - ver el archivo [LICENSE](LICENSE) para detalles.

## 👥 Autores

- **Edison Cuichan** - *Desarrollo inicial* - [GitHub](https://github.com/edisoncuichan)

## 📞 Contacto

- **Email**: edison.cuichan@example.com
- **LinkedIn**: [Edison Cuichan](https://linkedin.com/in/edisoncuichan)
- **GitHub**: [@edisoncuichan](https://github.com/edisoncuichan)

---

⭐ **¡No olvides darle una estrella al proyecto si te gusta!** ⭐