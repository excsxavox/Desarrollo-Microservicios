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
    }
}
