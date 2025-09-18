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
