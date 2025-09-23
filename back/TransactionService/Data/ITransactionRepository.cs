using TransactionService.Models;

namespace TransactionService.Data
{
    /// <summary>
    /// Interfaz que define las operaciones de acceso a datos para transacciones.
    /// Implementa el patrón Repository para abstraer el acceso a datos.
    /// </summary>
    public interface ITransactionRepository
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
        /// Crea una nueva transacción en la base de datos.
        /// </summary>
        /// <param name="transaction">Transacción a crear</param>
        /// <returns>Transacción creada con ID asignado</returns>
        Task<Transaction> CreateTransactionAsync(Transaction transaction);

        /// <summary>
        /// Actualiza una transacción existente en la base de datos.
        /// </summary>
        /// <param name="transaction">Transacción con los datos actualizados</param>
        /// <returns>True si la actualización fue exitosa</returns>
        Task<bool> UpdateTransactionAsync(Transaction transaction);

        /// <summary>
        /// Elimina una transacción de la base de datos.
        /// </summary>
        /// <param name="id">ID de la transacción a eliminar</param>
        /// <returns>True si la eliminación fue exitosa</returns>
        Task<bool> DeleteTransactionAsync(int id);

        /// <summary>
        /// Verifica si una transacción existe por su ID.
        /// </summary>
        /// <param name="id">ID de la transacción</param>
        /// <returns>True si la transacción existe</returns>
        Task<bool> TransactionExistsAsync(int id);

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
        /// Guarda todos los cambios pendientes en la base de datos.
        /// </summary>
        /// <returns>Número de registros afectados</returns>
        Task<int> SaveChangesAsync();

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
        /// Obtiene transacciones agrupadas por saturación de usuarios.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Análisis de saturación de usuarios</returns>
        Task<object> GetUserSaturationAnalysisAsync(decimal maxWorkloadHours = 40.0m);
    }

    /// <summary>
    /// Clase que representa un resultado paginado de transacciones.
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
}
