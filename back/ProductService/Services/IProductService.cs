using ProductService.Models;
using ProductService.Data;

namespace ProductService.Services
{
    /// <summary>
    /// Interfaz que define las operaciones de negocio para productos.
    /// Proporciona una capa de abstracción entre el controlador y el repositorio.
    /// </summary>
    public interface IProductService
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
        /// Crea un nuevo producto en el sistema.
        /// </summary>
        /// <param name="product">Producto a crear</param>
        /// <returns>Producto creado con ID asignado</returns>
        Task<Product> CreateProductAsync(Product product);

        /// <summary>
        /// Actualiza un producto existente en el sistema.
        /// </summary>
        /// <param name="id">ID del producto a actualizar</param>
        /// <param name="product">Producto con los datos actualizados</param>
        /// <returns>True si la actualización fue exitosa</returns>
        Task<bool> UpdateProductAsync(int id, Product product);

        /// <summary>
        /// Elimina un producto del sistema.
        /// </summary>
        /// <param name="id">ID del producto a eliminar</param>
        /// <returns>True si la eliminación fue exitosa</returns>
        Task<bool> DeleteProductAsync(int id);

        /// <summary>
        /// Obtiene todas las categorías disponibles en el sistema.
        /// </summary>
        /// <returns>Lista de categorías únicas</returns>
        Task<IEnumerable<string>> GetCategoriesAsync();

        /// <summary>
        /// Valida si un producto existe y está activo.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>True si el producto existe y está activo</returns>
        Task<bool> ValidateProductExistsAsync(int id);

        /// <summary>
        /// Obtiene el stock actual de un producto.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>Stock actual del producto</returns>
        Task<int> GetProductStockAsync(int id);

        /// <summary>
        /// Actualiza el stock de un producto.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <param name="newStock">Nuevo stock del producto</param>
        /// <returns>True si la actualización fue exitosa</returns>
        Task<bool> UpdateProductStockAsync(int id, int newStock);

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
        /// Implementa la lógica para determinar qué productos son críticos para saturación.
        /// </summary>
        /// <param name="minRelevanceLevel">Nivel mínimo de relevancia (1-10)</param>
        /// <param name="includeAssignedOnly">Solo productos asignados</param>
        /// <returns>Lista de productos altamente relevantes para saturación</returns>
        Task<IEnumerable<Product>> GetHighlyRelevantProductsForSaturationAsync(int minRelevanceLevel = 7, bool includeAssignedOnly = true);

        /// <summary>
        /// Obtiene productos que contribuyen significativamente a la saturación de usuarios.
        /// Define y determina los productos con mayor impacto en la saturación.
        /// </summary>
        /// <param name="minContributionPercentage">Porcentaje mínimo de contribución</param>
        /// <param name="maxUserHours">Máximo de horas de usuario para cálculo</param>
        /// <returns>Lista de productos con alta contribución a saturación</returns>
        Task<IEnumerable<Product>> GetHighSaturationContributorProductsAsync(decimal minContributionPercentage = 15.0m, decimal maxUserHours = 40.0m);

        /// <summary>
        /// Verifica y obtiene información de saturación para usuarios específicos basada en productos.
        /// Implementa la verificación completa de saturación según ítems altamente relevantes.
        /// </summary>
        /// <param name="userIds">Lista de IDs de usuarios a verificar</param>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Información detallada de saturación por usuario</returns>
        Task<IEnumerable<UserSaturationData>> GetUserSaturationDataAsync(IEnumerable<int> userIds, decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene productos asignados que están causando situaciones críticas de saturación.
        /// Define los productos que requieren atención inmediata para evitar saturación.
        /// </summary>
        /// <returns>Lista de productos en situación crítica de saturación</returns>
        Task<IEnumerable<Product>> GetCriticalSaturationProductsAsync();

        /// <summary>
        /// Obtiene análisis completo de distribución de trabajo por usuario para detectar saturación.
        /// Proporciona análisis exhaustivo del estado de saturación del sistema.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas consideradas normales</param>
        /// <returns>Análisis completo de distribución y saturación</returns>
        Task<WorkloadDistributionAnalysis> GetWorkloadDistributionAnalysisAsync(decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene recomendaciones de productos para redistribución basada en saturación.
        /// Determina qué productos deben redistribuirse para optimizar la saturación.
        /// </summary>
        /// <param name="saturatedUserIds">IDs de usuarios saturados</param>
        /// <param name="availableUserIds">IDs de usuarios disponibles</param>
        /// <returns>Lista de productos recomendados para redistribución</returns>
        Task<IEnumerable<Product>> GetProductsForRedistributionAsync(IEnumerable<int> saturatedUserIds, IEnumerable<int> availableUserIds);

        /// <summary>
        /// Obtiene productos pendientes ordenados inteligentemente según múltiples criterios.
        /// Proporciona lógica de asignación y ordenamiento de ítems pendientes.
        /// </summary>
        /// <param name="priorityThreshold">Umbral mínimo de prioridad</param>
        /// <param name="urgentOnly">Solo productos urgentes</param>
        /// <param name="maxResults">Número máximo de resultados</param>
        /// <returns>Lista de productos pendientes ordenados inteligentemente</returns>
        Task<IEnumerable<Product>> GetPendingProductsWithIntelligentOrderingAsync(int priorityThreshold = 5, bool urgentOnly = false, int maxResults = 50);

        /// <summary>
        /// Obtiene listas actualizadas de productos después de realizar una asignación.
        /// Gestiona listas de ítems pendientes después de una asignación.
        /// </summary>
        /// <param name="assignedUserId">ID del usuario al que se asignó</param>
        /// <param name="includeAssignedItems">Incluir productos asignados al usuario</param>
        /// <param name="maxResults">Número máximo de resultados</param>
        /// <returns>Resultado completo con listas actualizadas</returns>
        Task<ProductAssignmentResult> GetUpdatedProductListsAfterAssignmentAsync(int assignedUserId, bool includeAssignedItems = true, int maxResults = 100);

        /// <summary>
        /// Mantiene y gestiona el estado de productos pendientes después de operaciones de asignación.
        /// Función que mantenga listas de ítems pendientes después de una asignación.
        /// </summary>
        /// <param name="productId">ID del producto a asignar</param>
        /// <param name="assignedUserId">ID del usuario al que se asigna</param>
        /// <param name="assignedByUserId">ID del usuario que realiza la asignación</param>
        /// <param name="dueDate">Fecha límite opcional</param>
        /// <param name="notes">Notas adicionales</param>
        /// <returns>True si la asignación fue exitosa</returns>
        Task<bool> UpdatePendingProductsListAfterAssignmentAsync(int productId, int assignedUserId, int assignedByUserId, DateTime? dueDate = null, string? notes = null);

        /// <summary>
        /// Identifica ítems con fechas de entrega próximas a vencer y gestiona su asignación a usuarios adecuados.
        /// Implementa servicio que gestione la asignación de ítems con fechas de entrega próximas.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento (por defecto 3)</param>
        /// <param name="maxUserWorkloadHours">Máximo de horas para considerar usuario con baja carga</param>
        /// <returns>Resultado de identificación y asignación de productos próximos a vencer</returns>
        Task<ProductNearDueAssignmentResult> IdentifyAndManageNearDueProductAssignmentsAsync(int daysThreshold = 3, decimal maxUserWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene productos próximos a vencer dentro del umbral especificado.
        /// Identifica ítems con fechas de entrega próximas.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento</param>
        /// <returns>Lista de productos próximos a vencer</returns>
        Task<IEnumerable<Product>> IdentifyNearDueProductsAsync(int daysThreshold = 3);

        /// <summary>
        /// Evalúa la carga de trabajo de usuarios para determinar disponibilidad para asignaciones.
        /// Proporciona estrategia para la carga de trabajo entre usuarios.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas de trabajo consideradas</param>
        /// <returns>Información de carga de trabajo por usuario</returns>
        Task<IEnumerable<UserWorkloadInfo>> EvaluateUsersWorkloadForAssignmentAsync(decimal maxWorkloadHours = 40.0m);
    }

    /// <summary>
    /// Resultado de operación de asignación de productos con listas actualizadas.
    /// </summary>
    public class ProductAssignmentResult
    {
        /// <summary>
        /// Lista de productos pendientes ordenados inteligentemente.
        /// </summary>
        public List<Product> PendingProducts { get; set; } = new();

        /// <summary>
        /// Lista de productos asignados al usuario específico.
        /// </summary>
        public List<Product> AssignedToUser { get; set; } = new();

        /// <summary>
        /// Estadísticas de carga de trabajo del usuario.
        /// </summary>
        public UserWorkloadStats UserWorkloadStats { get; set; } = new();

        /// <summary>
        /// Recomendaciones de productos para redistribución.
        /// </summary>
        public List<Product> RedistributionRecommendations { get; set; } = new();

        /// <summary>
        /// Número total de productos pendientes.
        /// </summary>
        public int TotalPendingCount { get; set; }

        /// <summary>
        /// Número total de productos asignados al usuario.
        /// </summary>
        public int TotalAssignedCount { get; set; }

        /// <summary>
        /// Timestamp de la última actualización.
        /// </summary>
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// Estadísticas de carga de trabajo de un usuario específico.
    /// </summary>
    public class UserWorkloadStats
    {
        /// <summary>
        /// ID del usuario.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Total de horas de trabajo asignadas.
        /// </summary>
        public decimal TotalWorkloadHours { get; set; }

        /// <summary>
        /// Número total de ítems asignados.
        /// </summary>
        public int TotalAssignedItems { get; set; }

        /// <summary>
        /// Número de ítems urgentes asignados.
        /// </summary>
        public int UrgentItems { get; set; }

        /// <summary>
        /// Número de ítems vencidos asignados.
        /// </summary>
        public int OverdueItems { get; set; }

        /// <summary>
        /// Porcentaje de saturación del usuario.
        /// </summary>
        public decimal SaturationPercentage { get; set; }

        /// <summary>
        /// Nivel de carga de trabajo (Normal, Medium, High, Critical).
        /// </summary>
        public string WorkloadLevel { get; set; } = string.Empty;

        /// <summary>
        /// Timestamp del cálculo.
        /// </summary>
        public DateTime CalculatedAt { get; set; }
    }

    /// <summary>
    /// Resultado de identificación y asignación de productos próximos a vencer.
    /// </summary>
    public class ProductNearDueAssignmentResult
    {
        /// <summary>
        /// Indica si la operación fue exitosa.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Mensaje descriptivo del resultado.
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Número total de productos identificados próximos a vencer.
        /// </summary>
        public int TotalIdentifiedProducts { get; set; }

        /// <summary>
        /// Número total de productos asignados exitosamente.
        /// </summary>
        public int TotalAssignedProducts { get; set; }

        /// <summary>
        /// Lista de productos próximos a vencer identificados.
        /// </summary>
        public List<object> ProductsNearDue { get; set; } = new();

        /// <summary>
        /// Lista de usuarios disponibles para asignación.
        /// </summary>
        public List<UserWorkloadInfo> AvailableUsers { get; set; } = new();

        /// <summary>
        /// Detalles específicos de las asignaciones realizadas.
        /// </summary>
        public List<object> AssignmentDetails { get; set; } = new();

        /// <summary>
        /// Indica si se logró la distribución óptima.
        /// </summary>
        public bool OptimalDistributionAchieved { get; set; }

        /// <summary>
        /// Porcentaje de eficiencia en las asignaciones.
        /// </summary>
        public decimal AssignmentEfficiency { get; set; }

        /// <summary>
        /// Timestamp de la operación.
        /// </summary>
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Información detallada de carga de trabajo de usuario para asignaciones.
    /// </summary>
    public class UserWorkloadInfo
    {
        /// <summary>
        /// ID del usuario.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Nombre del usuario.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Total de horas de trabajo asignadas.
        /// </summary>
        public decimal TotalWorkloadHours { get; set; }

        /// <summary>
        /// Máximo de horas de capacidad.
        /// </summary>
        public decimal MaxCapacityHours { get; set; }

        /// <summary>
        /// Horas de capacidad disponibles.
        /// </summary>
        public decimal AvailableCapacityHours { get; set; }

        /// <summary>
        /// Porcentaje de carga de trabajo.
        /// </summary>
        public decimal WorkloadPercentage { get; set; }

        /// <summary>
        /// Total de ítems asignados.
        /// </summary>
        public int TotalAssignedItems { get; set; }

        /// <summary>
        /// Número de productos urgentes asignados.
        /// </summary>
        public int UrgentProductsCount { get; set; }

        /// <summary>
        /// Número de ítems próximos a vencer.
        /// </summary>
        public int TotalNearDueItems { get; set; }

        /// <summary>
        /// Categoría de carga de trabajo.
        /// </summary>
        public string WorkloadCategory { get; set; } = string.Empty;

        /// <summary>
        /// Nivel de presión temporal.
        /// </summary>
        public string TimePressureLevel { get; set; } = string.Empty;

        /// <summary>
        /// Recomendación de asignación.
        /// </summary>
        public string AssignmentRecommendation { get; set; } = string.Empty;

        /// <summary>
        /// Horas de trabajo de productos.
        /// </summary>
        public decimal ProductWorkloadHours { get; set; }

        /// <summary>
        /// Número de productos asignados.
        /// </summary>
        public int AssignedProductsCount { get; set; }
    }
}
