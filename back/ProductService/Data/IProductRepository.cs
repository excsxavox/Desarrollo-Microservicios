using ProductService.Models;

namespace ProductService.Data
{
    /// <summary>
    /// Interfaz que define las operaciones de acceso a datos para productos.
    /// Implementa el patrón Repository para abstraer el acceso a datos.
    /// </summary>
    public interface IProductRepository
    {
        /// <summary>
        /// Obtiene todos los productos con paginación y filtros opcionales.
        /// </summary>
        /// <param name="pageNumber">Número de página (comienza en 1)</param>
        /// <param name="pageSize">Tamaño de la página</param>
        /// <param name="nameFilter">Filtro por nombre del producto</param>
        /// <param name="categoryFilter">Filtro por categoría del producto</param>
        /// <param name="isActiveFilter">Filtro por productos activos solamente</param>
        /// <param name="sortBy">Campo por el cual ordenar los resultados</param>
        /// <param name="sortDirection">Dirección del ordenamiento (ascendente o descendente)</param>
        /// <returns>Resultado paginado de productos</returns>
        Task<PagedResult<Product>> GetProductsAsync(int pageNumber = 1, int pageSize = 10, 
            string? nameFilter = null, string? categoryFilter = null, bool? isActiveFilter = null,
            string sortBy = "Name", string sortDirection = "asc");

        /// <summary>
        /// Obtiene un producto específico por su ID.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>Producto encontrado o null si no existe</returns>
        Task<Product?> GetProductByIdAsync(int id);

        /// <summary>
        /// Crea un nuevo producto en la base de datos.
        /// </summary>
        /// <param name="product">Producto a crear</param>
        /// <returns>Producto creado con ID asignado</returns>
        Task<Product> CreateProductAsync(Product product);

        /// <summary>
        /// Actualiza un producto existente en la base de datos.
        /// </summary>
        /// <param name="product">Producto con los datos actualizados</param>
        /// <returns>True si la actualización fue exitosa</returns>
        Task<bool> UpdateProductAsync(Product product);

        /// <summary>
        /// Elimina un producto de la base de datos.
        /// </summary>
        /// <param name="id">ID del producto a eliminar</param>
        /// <returns>True si la eliminación fue exitosa</returns>
        Task<bool> DeleteProductAsync(int id);

        /// <summary>
        /// Verifica si un producto existe por su ID.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>True si el producto existe</returns>
        Task<bool> ProductExistsAsync(int id);

        /// <summary>
        /// Obtiene todas las categorías disponibles en el sistema.
        /// </summary>
        /// <returns>Lista de categorías únicas</returns>
        Task<IEnumerable<string>> GetCategoriesAsync();

        /// <summary>
        /// Guarda todos los cambios pendientes en la base de datos.
        /// </summary>
        /// <returns>Número de registros afectados</returns>
        Task<int> SaveChangesAsync();

        /// <summary>
        /// Obtiene productos que requieren asignación de trabajo basándose en fechas límite y prioridad.
        /// </summary>
        /// <param name="urgentOnly">Solo productos marcados como urgentes</param>
        /// <param name="dueDateThreshold">Días límite para considerar fechas cercanas</param>
        /// <returns>Lista de productos que requieren atención</returns>
        Task<IEnumerable<Product>> GetProductsRequiringWorkAssignmentAsync(bool urgentOnly = false, int dueDateThreshold = 7);

        /// <summary>
        /// Obtiene productos ordenados por relevancia y prioridad de trabajo.
        /// </summary>
        /// <param name="minPriority">Prioridad mínima (1-10)</param>
        /// <param name="maxResults">Número máximo de resultados</param>
        /// <returns>Lista de productos ordenados por relevancia</returns>
        Task<IEnumerable<Product>> GetProductsByWorkRelevanceAsync(int minPriority = 1, int maxResults = 50);

        /// <summary>
        /// Obtiene productos pendientes de asignación ordenados por fechas límite.
        /// </summary>
        /// <returns>Lista de productos ordenados por urgencia temporal</returns>
        Task<IEnumerable<Product>> GetProductsPendingAssignmentByDateAsync();

        /// <summary>
        /// Obtiene productos asignados a un usuario específico con filtros de trabajo.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="workStatus">Estado del trabajo (opcional)</param>
        /// <param name="includeCompleted">Incluir trabajos completados</param>
        /// <returns>Lista de productos asignados al usuario</returns>
        Task<IEnumerable<Product>> GetProductsAssignedToUserAsync(int userId, string? workStatus = null, bool includeCompleted = false);

        /// <summary>
        /// Obtiene productos que requieren escalamiento basado en fechas vencidas.
        /// </summary>
        /// <returns>Lista de productos con fechas vencidas</returns>
        Task<IEnumerable<Product>> GetOverdueWorkItemsAsync();

        /// <summary>
        /// Actualiza masivamente el estado de trabajo de productos.
        /// </summary>
        /// <param name="productIds">Lista de IDs de productos</param>
        /// <param name="newStatus">Nuevo estado</param>
        /// <param name="updatedBy">Usuario que actualiza</param>
        /// <returns>Número de productos actualizados</returns>
        Task<int> BulkUpdateWorkStatusAsync(IEnumerable<int> productIds, string newStatus, int? updatedBy = null);

        /// <summary>
        /// Obtiene estadísticas de carga de trabajo por producto.
        /// </summary>
        /// <returns>Estadísticas de trabajo</returns>
        Task<WorkStatistics> GetWorkStatisticsAsync();

        /// <summary>
        /// Obtiene productos altamente relevantes para evaluación de saturación de usuarios.
        /// </summary>
        /// <param name="minRelevanceLevel">Nivel mínimo de relevancia (1-10)</param>
        /// <param name="includeAssignedOnly">Solo productos asignados</param>
        /// <returns>Lista de productos altamente relevantes</returns>
        Task<IEnumerable<Product>> GetHighlyRelevantProductsForSaturationAsync(int minRelevanceLevel = 7, bool includeAssignedOnly = true);

        /// <summary>
        /// Obtiene productos que contribuyen significativamente a la saturación de usuarios.
        /// </summary>
        /// <param name="minContributionPercentage">Porcentaje mínimo de contribución</param>
        /// <param name="maxUserHours">Máximo de horas de usuario para cálculo</param>
        /// <returns>Lista de productos con alta contribución a saturación</returns>
        Task<IEnumerable<Product>> GetHighSaturationContributorProductsAsync(decimal minContributionPercentage = 15.0m, decimal maxUserHours = 40.0m);

        /// <summary>
        /// Verifica y obtiene información de saturación para usuarios específicos basada en productos.
        /// </summary>
        /// <param name="userIds">Lista de IDs de usuarios a verificar</param>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Información de saturación por usuario</returns>
        Task<IEnumerable<UserSaturationData>> GetUserSaturationDataAsync(IEnumerable<int> userIds, decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene productos asignados que están causando situaciones críticas de saturación.
        /// </summary>
        /// <returns>Lista de productos en situación crítica</returns>
        Task<IEnumerable<Product>> GetCriticalSaturationProductsAsync();

        /// <summary>
        /// Obtiene análisis de distribución de trabajo por usuario para detectar saturación.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas consideradas normales</param>
        /// <returns>Análisis de distribución de trabajo</returns>
        Task<WorkloadDistributionAnalysis> GetWorkloadDistributionAnalysisAsync(decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene recomendaciones de productos para redistribución basada en saturación.
        /// </summary>
        /// <param name="saturatedUserIds">IDs de usuarios saturados</param>
        /// <param name="availableUserIds">IDs de usuarios disponibles</param>
        /// <returns>Lista de productos recomendados para redistribución</returns>
        Task<IEnumerable<Product>> GetProductsForRedistributionAsync(IEnumerable<int> saturatedUserIds, IEnumerable<int> availableUserIds);

        /// <summary>
        /// Obtiene productos pendientes ordenados inteligentemente para gestión de listas.
        /// Implementa función que mantenga organizada la lista de ítems pendientes de usuarios.
        /// </summary>
        /// <param name="maxResults">Número máximo de resultados</param>
        /// <param name="includePartiallyAssigned">Incluir productos parcialmente asignados</param>
        /// <returns>Lista ordenada de productos pendientes</returns>
        Task<IEnumerable<Product>> GetPendingProductsWithListManagementAsync(int maxResults = 100, bool includePartiallyAssigned = true);

        /// <summary>
        /// Obtiene estadísticas de gestión de listas de productos pendientes.
        /// Proporciona métricas para manejo eficiente de listas después de asignaciones.
        /// </summary>
        /// <returns>Estadísticas completas de gestión de listas</returns>
        Task<PendingListManagementStats> GetPendingListManagementStatsAsync();

        /// <summary>
        /// Actualiza el estado de múltiples productos para gestión eficiente de listas.
        /// Mantiene sincronizadas las listas después de operaciones de asignación masiva.
        /// </summary>
        /// <param name="operations">Lista de operaciones de actualización</param>
        /// <returns>Número de productos actualizados</returns>
        Task<int> BulkUpdateProductsForListManagementAsync(IEnumerable<ProductListUpdateOperation> operations);
    }

    /// <summary>
    /// Clase que representa un resultado paginado de productos.
    /// </summary>
    /// <typeparam name="T">Tipo de entidad en el resultado</typeparam>
    public class PagedResult<T>
    {
        /// <summary>
        /// Lista de elementos de la página actual.
        /// </summary>
        public IEnumerable<T> Items { get; set; } = new List<T>();

        /// <summary>
        /// Número total de elementos en toda la colección.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Número de página actual.
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Tamaño de la página.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Número total de páginas disponibles.
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        /// <summary>
        /// Indica si hay una página anterior disponible.
        /// </summary>
        public bool HasPreviousPage => PageNumber > 1;

        /// <summary>
        /// Indica si hay una página siguiente disponible.
        /// </summary>
        public bool HasNextPage => PageNumber < TotalPages;
    }

    /// <summary>
    /// Clase que representa estadísticas de carga de trabajo.
    /// </summary>
    public class WorkStatistics
    {
        /// <summary>
        /// Número total de productos con trabajo asignado.
        /// </summary>
        public int TotalAssignedProducts { get; set; }

        /// <summary>
        /// Número de productos pendientes de asignación.
        /// </summary>
        public int PendingAssignmentProducts { get; set; }

        /// <summary>
        /// Número de productos con trabajo en progreso.
        /// </summary>
        public int InProgressProducts { get; set; }

        /// <summary>
        /// Número de productos con trabajo completado.
        /// </summary>
        public int CompletedProducts { get; set; }

        /// <summary>
        /// Número de productos con fechas vencidas.
        /// </summary>
        public int OverdueProducts { get; set; }

        /// <summary>
        /// Número de productos marcados como urgentes.
        /// </summary>
        public int UrgentProducts { get; set; }

        /// <summary>
        /// Promedio de horas estimadas por producto.
        /// </summary>
        public decimal AverageEstimatedHours { get; set; }

        /// <summary>
        /// Total de horas estimadas en productos activos.
        /// </summary>
        public decimal TotalEstimatedHours { get; set; }

        /// <summary>
        /// Productos agrupados por prioridad.
        /// </summary>
        public Dictionary<int, int> ProductsByPriority { get; set; } = new();

        /// <summary>
        /// Productos agrupados por estado de trabajo.
        /// </summary>
        public Dictionary<string, int> ProductsByWorkStatus { get; set; } = new();
    }

    /// <summary>
    /// Datos de saturación de un usuario basados en productos asignados.
    /// </summary>
    public class UserSaturationData
    {
        public int UserId { get; set; }
        public decimal TotalWorkloadHours { get; set; }
        public decimal MaxWorkloadHours { get; set; }
        public decimal SaturationPercentage { get; set; }
        public bool IsSaturated { get; set; }
        public int AssignedProductsCount { get; set; }
        public int HighlyRelevantProductsCount { get; set; }
        public int CriticalImpactProductsCount { get; set; }
        public int OverdueProductsCount { get; set; }
        public int UrgentProductsCount { get; set; }
        public decimal TotalRelevanceScore { get; set; }
        public decimal AverageProductRelevance { get; set; }
        public decimal TotalSaturationContribution { get; set; }
        public DateTime? EarliestDueDate { get; set; }
        public string SaturationLevel { get; set; } = string.Empty;
        public IEnumerable<Product> TopContributorProducts { get; set; } = new List<Product>();
    }

    /// <summary>
    /// Análisis de distribución de carga de trabajo para detección de saturación.
    /// </summary>
    public class WorkloadDistributionAnalysis
    {
        public decimal MaxWorkloadHours { get; set; }
        public int TotalActiveUsers { get; set; }
        public int SaturatedUsersCount { get; set; }
        public int AvailableUsersCount { get; set; }
        public int OverloadedUsersCount { get; set; }
        public decimal AverageWorkloadPerUser { get; set; }
        public decimal SystemEfficiency { get; set; }
        public decimal WorkloadStandardDeviation { get; set; }
        public IEnumerable<UserWorkloadInfo> UserWorkloads { get; set; } = new List<UserWorkloadInfo>();
        public IEnumerable<Product> UnassignedCriticalProducts { get; set; } = new List<Product>();
        public IEnumerable<WorkloadRebalanceRecommendation> RebalanceRecommendations { get; set; } = new List<WorkloadRebalanceRecommendation>();
        public string OverallSystemHealth { get; set; } = string.Empty;
        public DateTime AnalysisTimestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Información de carga de trabajo de un usuario específico.
    /// </summary>
    public class UserWorkloadInfo
    {
        public int UserId { get; set; }
        public decimal CurrentWorkloadHours { get; set; }
        public decimal WorkloadPercentage { get; set; }
        public int AssignedProductsCount { get; set; }
        public int HighPriorityProductsCount { get; set; }
        public int OverdueProductsCount { get; set; }
        public string WorkloadStatus { get; set; } = string.Empty; // Underloaded, Normal, Saturated, Overloaded
        public decimal AvailableCapacity { get; set; }
        public DateTime? LastAssignmentDate { get; set; }
    }

    /// <summary>
    /// Recomendación de rebalance de carga de trabajo.
    /// </summary>
    public class WorkloadRebalanceRecommendation
    {
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public IEnumerable<Product> RecommendedProductsToTransfer { get; set; } = new List<Product>();
        public decimal EstimatedHoursToTransfer { get; set; }
        public string Priority { get; set; } = string.Empty; // High, Medium, Low
        public string Reason { get; set; } = string.Empty;
        public decimal ImpactScore { get; set; }
        public DateTime RecommendationDate { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Estadísticas de gestión de listas de productos pendientes.
    /// </summary>
    public class PendingListManagementStats
    {
        public int TotalActiveProducts { get; set; }
        public int ProductsInPendingList { get; set; }
        public int AssignedProducts { get; set; }
        public int CompletedProducts { get; set; }
        public int OverdueProducts { get; set; }
        public int UrgentProducts { get; set; }
        public Dictionary<string, int> ProductsByCategory { get; set; } = new();
        public Dictionary<int, int> ProductsByPriority { get; set; } = new();
        public Dictionary<string, int> ProductsByAssignmentCategory { get; set; } = new();
        public double AverageOrderingScore { get; set; }
        public decimal TotalEstimatedHours { get; set; }
        public DateTime CalculatedAt { get; set; }
    }

    /// <summary>
    /// Operación de actualización para gestión de listas de productos.
    /// </summary>
    public class ProductListUpdateOperation
    {
        public int ProductId { get; set; }
        public int? NewAssignedUserId { get; set; }
        public string? NewWorkStatus { get; set; }
        public DateTime? NewDueDate { get; set; }
    }
}
