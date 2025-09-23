using TransactionService.Models;
using TransactionService.Data;

namespace TransactionService.Services
{
    /// <summary>
    /// Interfaz que define las operaciones de negocio para transacciones.
    /// Proporciona una capa de abstracción entre el controlador y el repositorio.
    /// </summary>
    public interface ITransactionService
    {
        /// <summary>
        /// Obtiene todas las transacciones con paginación y filtros opcionales.
        /// </summary>
        /// <param name="pageNumber">Número de página (comienza en 1)</param>
        /// <param name="pageSize">Tamaño de la página</param>
        /// <param name="productId">Filtro por ID del producto</param>
        /// <param name="startDate">Filtro por fecha de inicio</param>
        /// <param name="endDate">Filtro por fecha de fin</param>
        /// <param name="type">Filtro por tipo de transacción</param>
        /// <param name="sortBy">Campo por el cual ordenar los resultados</param>
        /// <param name="sortDirection">Dirección del ordenamiento (ascendente o descendente)</param>
        /// <returns>Resultado paginado de transacciones</returns>
        Task<PagedResult<Transaction>> GetTransactionsAsync(int pageNumber = 1, int pageSize = 10,
            int? productId = null, DateTime? startDate = null, DateTime? endDate = null, TransactionType? type = null,
            string sortBy = "Date", string sortDirection = "desc");

        /// <summary>
        /// Obtiene una transacción específica por su ID.
        /// </summary>
        /// <param name="id">ID de la transacción</param>
        /// <returns>Transacción encontrada o null si no existe</returns>
        Task<Transaction?> GetTransactionByIdAsync(int id);

        /// <summary>
        /// Crea una nueva transacción en el sistema.
        /// </summary>
        /// <param name="transaction">Transacción a crear</param>
        /// <returns>Transacción creada con ID asignado</returns>
        Task<Transaction> CreateTransactionAsync(Transaction transaction);

        /// <summary>
        /// Actualiza una transacción existente en el sistema.
        /// </summary>
        /// <param name="id">ID de la transacción a actualizar</param>
        /// <param name="transaction">Transacción con los datos actualizados</param>
        /// <returns>True si la actualización fue exitosa</returns>
        Task<bool> UpdateTransactionAsync(int id, Transaction transaction);

        /// <summary>
        /// Elimina una transacción del sistema.
        /// </summary>
        /// <param name="id">ID de la transacción a eliminar</param>
        /// <returns>True si la eliminación fue exitosa</returns>
        Task<bool> DeleteTransactionAsync(int id);

        /// <summary>
        /// Obtiene el historial de transacciones de un producto específico.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <param name="startDate">Fecha de inicio del filtro (opcional)</param>
        /// <param name="endDate">Fecha de fin del filtro (opcional)</param>
        /// <param name="type">Tipo de transacción (opcional)</param>
        /// <returns>Lista de transacciones del producto</returns>
        Task<IEnumerable<Transaction>> GetProductTransactionHistoryAsync(int productId,
            DateTime? startDate = null, DateTime? endDate = null, TransactionType? type = null);

        /// <summary>
        /// Procesa una transacción de venta validando el stock disponible.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <param name="quantity">Cantidad a vender</param>
        /// <param name="unitPrice">Precio unitario de la venta</param>
        /// <param name="detail">Detalles adicionales de la venta</param>
        /// <returns>Transacción de venta creada o null si no hay stock suficiente</returns>
        Task<Transaction?> ProcessSaleAsync(int productId, int quantity, decimal unitPrice, string? detail = null);

        /// <summary>
        /// Procesa una transacción de compra actualizando el stock.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <param name="quantity">Cantidad a comprar</param>
        /// <param name="unitPrice">Precio unitario de la compra</param>
        /// <param name="detail">Detalles adicionales de la compra</param>
        /// <returns>Transacción de compra creada</returns>
        Task<Transaction?> ProcessPurchaseAsync(int productId, int quantity, decimal unitPrice, string? detail = null);

        /// <summary>
        /// Obtiene transacciones que requieren asignación de procesamiento basándose en fechas límite y prioridad.
        /// </summary>
        /// <param name="urgentOnly">Solo transacciones marcadas como urgentes</param>
        /// <param name="dueDateThreshold">Días límite para considerar fechas cercanas</param>
        /// <returns>Lista de transacciones que requieren atención</returns>
        Task<IEnumerable<Transaction>> GetTransactionsRequiringAssignmentAsync(bool urgentOnly = false, int dueDateThreshold = 7);

        /// <summary>
        /// Obtiene transacciones ordenadas por relevancia y prioridad de procesamiento.
        /// </summary>
        /// <param name="minPriority">Prioridad mínima (1-10)</param>
        /// <param name="maxResults">Número máximo de resultados</param>
        /// <returns>Lista de transacciones ordenadas por relevancia</returns>
        Task<IEnumerable<Transaction>> GetTransactionsByRelevanceAsync(int minPriority = 1, int maxResults = 50);

        /// <summary>
        /// Obtiene transacciones pendientes de asignación ordenadas por fechas límite.
        /// </summary>
        /// <returns>Lista de transacciones ordenadas por urgencia temporal</returns>
        Task<IEnumerable<Transaction>> GetTransactionsPendingAssignmentAsync();

        /// <summary>
        /// Obtiene transacciones asignadas a un usuario específico con filtros de procesamiento.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="processingStatus">Estado del procesamiento (opcional)</param>
        /// <param name="includeCompleted">Incluir procesamiento completado</param>
        /// <returns>Lista de transacciones asignadas al usuario</returns>
        Task<IEnumerable<Transaction>> GetTransactionsAssignedToUserAsync(int userId, string? processingStatus = null, bool includeCompleted = false);

        /// <summary>
        /// Obtiene transacciones que requieren escalamiento basado en fechas vencidas.
        /// </summary>
        /// <returns>Lista de transacciones con fechas vencidas</returns>
        Task<IEnumerable<Transaction>> GetOverdueTransactionsAsync();

        /// <summary>
        /// Asigna procesamiento de transacción a un usuario específico.
        /// </summary>
        /// <param name="transactionId">ID de la transacción</param>
        /// <param name="assignedUserId">ID del usuario asignado</param>
        /// <param name="assignedBy">ID del usuario que asigna</param>
        /// <param name="processingDueDate">Fecha límite de procesamiento</param>
        /// <param name="processingNotes">Notas del procesamiento</param>
        /// <returns>True si la asignación fue exitosa</returns>
        Task<bool> AssignTransactionProcessingAsync(int transactionId, int assignedUserId, int assignedBy, DateTime? processingDueDate = null, string? processingNotes = null);

        /// <summary>
        /// Actualiza el estado de procesamiento de una transacción.
        /// </summary>
        /// <param name="transactionId">ID de la transacción</param>
        /// <param name="newStatus">Nuevo estado de procesamiento</param>
        /// <param name="updatedBy">ID del usuario que actualiza</param>
        /// <param name="processingNotes">Notas adicionales</param>
        /// <returns>True si la actualización fue exitosa</returns>
        Task<bool> UpdateTransactionProcessingStatusAsync(int transactionId, string newStatus, int updatedBy, string? processingNotes = null);

        /// <summary>
        /// Obtiene estadísticas de procesamiento de transacciones.
        /// </summary>
        /// <returns>Estadísticas de procesamiento</returns>
        Task<object> GetProcessingStatisticsAsync();

        /// <summary>
        /// Obtiene análisis de carga de trabajo por fechas.
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha de fin</param>
        /// <returns>Análisis de carga de trabajo</returns>
        Task<object> GetWorkloadAnalysisAsync(DateTime startDate, DateTime endDate);

        /// <summary>
        /// Evalúa si un usuario está saturado basado en la cantidad de ítems relevantes asignados.
        /// Define el criterio para contar transacciones altamente relevantes y determina saturación.
        /// </summary>
        /// <param name="userId">ID del usuario a evaluar</param>
        /// <param name="maxRelevantItems">Máximo número de ítems relevantes antes de considerar saturado</param>
        /// <param name="relevanceCriteria">Criterios para determinar relevancia de transacciones</param>
        /// <returns>Información detallada de saturación por ítems relevantes</returns>
        Task<TransactionRelevanceSaturationInfo> EvaluateUserSaturationByRelevantItemsAsync(int userId, int maxRelevantItems = 5, RelevanceCriteria? relevanceCriteria = null);

        /// <summary>
        /// Obtiene transacciones altamente relevantes para evaluación de saturación.
        /// Implementa la lógica para identificar y contar ítems altamente relevantes.
        /// </summary>
        /// <param name="userId">ID del usuario (opcional, si se especifica filtra por usuario)</param>
        /// <param name="relevanceCriteria">Criterios específicos para determinar relevancia</param>
        /// <returns>Lista de transacciones consideradas altamente relevantes</returns>
        Task<IEnumerable<Transaction>> GetHighlyRelevantTransactionsAsync(int? userId = null, RelevanceCriteria? relevanceCriteria = null);

        /// <summary>
        /// Analiza la saturación de un usuario según criterios establecidos para contar ítems relevantes.
        /// Proporciona análisis detallado basado en cantidad y características de ítems relevantes.
        /// </summary>
        /// <param name="userId">ID del usuario a analizar</param>
        /// <param name="analysisParameters">Parámetros para el análisis de saturación</param>
        /// <returns>Análisis completo de saturación por ítems relevantes</returns>
        Task<UserRelevanceAnalysis> AnalyzeUserSaturationByRelevantItemsAsync(int userId, SaturationAnalysisParameters? analysisParameters = null);

        /// <summary>
        /// Obtiene estadísticas del sistema sobre saturación por ítems relevantes.
        /// Proporciona métricas globales sobre usuarios saturados por cantidad de ítems relevantes.
        /// </summary>
        /// <param name="relevanceCriteria">Criterios para determinar relevancia</param>
        /// <returns>Estadísticas del sistema sobre saturación por relevancia</returns>
        Task<SystemRelevanceSaturationStats> GetSystemRelevanceSaturationStatsAsync(RelevanceCriteria? relevanceCriteria = null);

        /// <summary>
        /// Mantiene ordenada una lista de ítems pendientes según relevancia y fechas.
        /// Implementa función que mantenga ordenada una lista de ítems pendientes de transacciones.
        /// </summary>
        /// <param name="pendingTransactions">Lista de transacciones pendientes</param>
        /// <param name="prioritizeByDueDate">Priorizar por fechas de vencimiento</param>
        /// <param name="prioritizeByRelevance">Priorizar por relevancia</param>
        /// <returns>Lista ordenada de transacciones pendientes</returns>
        Task<IEnumerable<Transaction>> MaintainOrderedPendingItemsListAsync(IEnumerable<Transaction>? pendingTransactions = null, bool prioritizeByDueDate = true, bool prioritizeByRelevance = true);

        /// <summary>
        /// Identifica ítems cuya fecha de entrega esté próxima a vencer (menos de tres días)
        /// y los asigne prioritariamente a usuarios con menor carga de trabajo.
        /// Cumple con el criterio de aceptación especificado.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento (por defecto 3)</param>
        /// <param name="maxUserWorkloadHours">Máximo de horas para considerar baja carga</param>
        /// <returns>Resultado de asignaciones realizadas</returns>
        Task<TransactionAssignmentResult> IdentifyAndAssignNearDueItemsToLowWorkloadUsersAsync(int daysThreshold = 3, decimal maxUserWorkloadHours = 40.0m);

        /// <summary>
        /// Gestiona la ordenación de ítems pendientes tras una asignación.
        /// Mantiene actualizada la lista de pendientes después de operaciones.
        /// </summary>
        /// <param name="assignedTransactionId">ID de transacción recién asignada</param>
        /// <param name="assignedUserId">ID del usuario asignado</param>
        /// <returns>Lista actualizada de transacciones pendientes ordenada</returns>
        Task<TransactionListManagementResult> ManagePendingItemsOrderingAfterAssignmentAsync(int assignedTransactionId, int assignedUserId);
    }

    /// <summary>
    /// Criterios para determinar la relevancia de transacciones en evaluación de saturación.
    /// </summary>
    public class RelevanceCriteria
    {
        /// <summary>
        /// Prioridad mínima para considerar relevante (1-10).
        /// </summary>
        public int MinPriority { get; set; } = 7;

        /// <summary>
        /// Incluir solo transacciones marcadas como urgentes.
        /// </summary>
        public bool OnlyUrgent { get; set; } = false;

        /// <summary>
        /// Días hasta fecha límite para considerar relevante.
        /// </summary>
        public int DaysUntilDueDate { get; set; } = 7;

        /// <summary>
        /// Incluir transacciones vencidas.
        /// </summary>
        public bool IncludeOverdue { get; set; } = true;

        /// <summary>
        /// Horas mínimas de procesamiento para considerar relevante.
        /// </summary>
        public decimal MinProcessingHours { get; set; } = 2.0m;

        /// <summary>
        /// Tipos de complejidad considerados relevantes.
        /// </summary>
        public IEnumerable<string> RelevantComplexityLevels { get; set; } = new[] { "Complex", "Expert" };
    }

    /// <summary>
    /// Parámetros para análisis de saturación por ítems relevantes.
    /// </summary>
    public class SaturationAnalysisParameters
    {
        /// <summary>
        /// Criterios de relevancia a aplicar.
        /// </summary>
        public RelevanceCriteria RelevanceCriteria { get; set; } = new();

        /// <summary>
        /// Máximo número de ítems relevantes antes de considerar saturado.
        /// </summary>
        public int MaxRelevantItems { get; set; } = 5;

        /// <summary>
        /// Máximo de horas de procesamiento antes de considerar saturado.
        /// </summary>
        public decimal MaxProcessingHours { get; set; } = 40.0m;

        /// <summary>
        /// Peso de la cantidad de ítems vs horas en evaluación (0.0-1.0).
        /// </summary>
        public decimal ItemCountWeight { get; set; } = 0.6m;

        /// <summary>
        /// Incluir análisis de distribución temporal.
        /// </summary>
        public bool IncludeTemporalAnalysis { get; set; } = true;
    }

    /// <summary>
    /// Información de saturación basada en ítems relevantes de transacciones.
    /// </summary>
    public class TransactionRelevanceSaturationInfo
    {
        public int UserId { get; set; }
        public int TotalAssignedTransactions { get; set; }
        public int RelevantTransactionsCount { get; set; }
        public int MaxRelevantItems { get; set; }
        public bool IsSaturatedByRelevantItems { get; set; }
        public decimal RelevantItemsPercentage { get; set; }
        public decimal TotalProcessingHours { get; set; }
        public decimal RelevantItemsProcessingHours { get; set; }
        public int UrgentRelevantItems { get; set; }
        public int OverdueRelevantItems { get; set; }
        public decimal AverageRelevantItemPriority { get; set; }
        public DateTime? EarliestRelevantDueDate { get; set; }
        public string SaturationLevel { get; set; } = string.Empty;
        public IEnumerable<Transaction> TopRelevantTransactions { get; set; } = new List<Transaction>();
    }

    /// <summary>
    /// Análisis completo de saturación por ítems relevantes de un usuario.
    /// </summary>
    public class UserRelevanceAnalysis
    {
        public int UserId { get; set; }
        public TransactionRelevanceSaturationInfo SaturationInfo { get; set; } = new();
        public RelevanceCriteria AppliedCriteria { get; set; } = new();
        public Dictionary<string, int> RelevantItemsByComplexity { get; set; } = new();
        public Dictionary<int, int> RelevantItemsByPriority { get; set; } = new();
        public IEnumerable<string> SaturationFactors { get; set; } = new List<string>();
        public IEnumerable<string> Recommendations { get; set; } = new List<string>();
        public decimal RiskScore { get; set; }
        public DateTime AnalysisTimestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Estadísticas del sistema sobre saturación por ítems relevantes.
    /// </summary>
    public class SystemRelevanceSaturationStats
    {
        public int TotalActiveUsers { get; set; }
        public int UsersSaturatedByRelevantItems { get; set; }
        public int TotalRelevantTransactions { get; set; }
        public decimal AverageRelevantItemsPerUser { get; set; }
        public Dictionary<int, int> UsersByRelevantItemCount { get; set; } = new();
        public Dictionary<string, int> RelevantItemsByComplexity { get; set; } = new();
        public string SystemHealthByRelevance { get; set; } = string.Empty;
        public DateTime EvaluationTimestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Resultado de operación de asignación de transacciones.
    /// </summary>
    public class TransactionAssignmentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int TotalIdentifiedItems { get; set; }
        public int TotalAssignedItems { get; set; }
        public IEnumerable<object> AssignmentDetails { get; set; } = new List<object>();
        public bool OptimalDistributionAchieved { get; set; }
        public DateTime AssignmentTimestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Resultado de gestión de listas de transacciones pendientes.
    /// </summary>
    public class TransactionListManagementResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int AssignedTransactionId { get; set; }
        public int AssignedUserId { get; set; }
        public IEnumerable<object> UpdatedPendingTransactions { get; set; } = new List<object>();
        public IEnumerable<object> UserAssignedTransactions { get; set; } = new List<object>();
        public object ManagementStats { get; set; } = new();
        public IEnumerable<object> RedistributionRecommendations { get; set; } = new List<object>();
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Información de carga de trabajo de usuario.
    /// </summary>
    public class UserWorkloadInfo
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public decimal TotalWorkloadHours { get; set; }
        public decimal MaxCapacityHours { get; set; }
        public decimal AvailableCapacityHours { get; set; }
        public decimal WorkloadPercentage { get; set; }
        public int TotalAssignedItems { get; set; }
        public int UrgentProductsCount { get; set; }
        public int TotalNearDueItems { get; set; }
        public string WorkloadCategory { get; set; } = string.Empty;
        public string TimePressureLevel { get; set; } = string.Empty;
        public string AssignmentRecommendation { get; set; } = string.Empty;
        public decimal ProductWorkloadHours { get; set; }
        public int AssignedProductsCount { get; set; }
        public decimal CurrentWorkloadHours { get; set; }
        public decimal MaxWorkloadHours { get; set; }
        public decimal AvailableCapacity { get; set; }
    }

    /// <summary>
    /// Resultado de asignación de transacciones basado en carga de trabajo.
    /// </summary>
    public class TransactionWorkloadAssignmentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int TotalIdentifiedTransactions { get; set; }
        public int TotalAssignedTransactions { get; set; }
        public List<object> TransactionsNearDue { get; set; } = new();
        public List<UserWorkloadInfo> AvailableUsers { get; set; } = new();
        public List<object> AssignmentDetails { get; set; } = new();
        public bool OptimalDistributionAchieved { get; set; }
        public decimal AssignmentEfficiency { get; set; }
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }
}
