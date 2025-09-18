using TransactionService.Data;
using TransactionService.Models;

namespace TransactionService.Services
{
    /// <summary>
    /// Implementación del servicio de transacciones.
    /// Proporciona operaciones de negocio para la gestión de transacciones con validación de stock.
    /// </summary>
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repository;
        private readonly IProductService _productService;
        private readonly ILogger<TransactionService> _logger;

        /// <summary>
        /// Constructor que recibe las dependencias necesarias.
        /// </summary>
        /// <param name="repository">Repositorio para acceso a datos de transacciones</param>
        /// <param name="productService">Servicio para comunicación con el microservicio de productos</param>
        /// <param name="logger">Logger para registrar eventos</param>
        public TransactionService(ITransactionRepository repository, IProductService productService, ILogger<TransactionService> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Obtiene transacciones con paginación y filtros opcionales.
        /// </summary>
        public async Task<PagedResult<Transaction>> GetTransactionsAsync(int pageNumber = 1, int pageSize = 10,
            int? productId = null, DateTime? startDate = null, DateTime? endDate = null, TransactionType? type = null,
            string sortBy = "Date", string sortDirection = "desc")
        {
            // Validar parámetros de paginación
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize < 1 || pageSize > 100)
                pageSize = 10; // Límite máximo de 100 elementos por página

            return await _repository.GetTransactionsAsync(pageNumber, pageSize, productId, startDate, endDate, type, sortBy, sortDirection);
        }

        /// <summary>
        /// Obtiene una transacción por su ID.
        /// </summary>
        public async Task<Transaction?> GetTransactionByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _repository.GetTransactionByIdAsync(id);
        }

        /// <summary>
        /// Crea una nueva transacción en el sistema.
        /// </summary>
        public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            // Validar datos de la transacción
            ValidateTransaction(transaction);

            // Validar que el producto existe
            if (!await _productService.ValidateProductExistsAsync(transaction.ProductId))
            {
                throw new ArgumentException($"El producto con ID {transaction.ProductId} no existe o no está activo.");
            }

            // Procesar la transacción según su tipo
            if (transaction.Type == TransactionType.Sale)
            {
                return await ProcessSaleAsync(transaction.ProductId, transaction.Quantity, transaction.UnitPrice, transaction.Detail);
            }
            else if (transaction.Type == TransactionType.Purchase)
            {
                return await ProcessPurchaseAsync(transaction.ProductId, transaction.Quantity, transaction.UnitPrice, transaction.Detail);
            }
            else
            {
                throw new ArgumentException("Tipo de transacción no válido.");
            }
        }

        /// <summary>
        /// Actualiza una transacción existente en el sistema.
        /// </summary>
        public async Task<bool> UpdateTransactionAsync(int id, Transaction transaction)
        {
            if (id <= 0)
                return false;

            if (transaction == null)
                return false;

            // Verificar que la transacción existe
            var existingTransaction = await _repository.GetTransactionByIdAsync(id);
            if (existingTransaction == null)
                return false;

            // Validar datos de la transacción
            ValidateTransaction(transaction);

            // Validar que el producto existe
            if (!await _productService.ValidateProductExistsAsync(transaction.ProductId))
            {
                throw new ArgumentException($"El producto con ID {transaction.ProductId} no existe o no está activo.");
            }

            // Asignar el ID correcto
            transaction.Id = id;

            return await _repository.UpdateTransactionAsync(transaction);
        }

        /// <summary>
        /// Elimina una transacción del sistema.
        /// </summary>
        public async Task<bool> DeleteTransactionAsync(int id)
        {
            if (id <= 0)
                return false;

            return await _repository.DeleteTransactionAsync(id);
        }

        /// <summary>
        /// Obtiene el historial de transacciones de un producto específico.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetProductTransactionHistoryAsync(int productId,
            DateTime? startDate = null, DateTime? endDate = null, TransactionType? type = null)
        {
            if (productId <= 0)
                return new List<Transaction>();

            return await _repository.GetProductTransactionHistoryAsync(productId, startDate, endDate, type);
        }

        /// <summary>
        /// Procesa una transacción de venta validando el stock disponible.
        /// </summary>
        public async Task<Transaction?> ProcessSaleAsync(int productId, int quantity, decimal unitPrice, string? detail = null)
        {
            try
            {
                // Validar que el producto existe
                if (!await _productService.ValidateProductExistsAsync(productId))
                {
                    _logger.LogWarning("Intento de venta de producto inexistente con ID: {ProductId}", productId);
                    return null;
                }

                // Obtener stock actual
                var currentStock = await _productService.GetProductStockAsync(productId);

                // Validar stock suficiente
                if (currentStock < quantity)
                {
                    _logger.LogWarning("Stock insuficiente para venta. Producto ID: {ProductId}, Stock actual: {CurrentStock}, Cantidad solicitada: {Quantity}", 
                        productId, currentStock, quantity);
                    return null;
                }

                // Crear transacción de venta
                var transaction = new Transaction
                {
                    Date = DateTime.UtcNow,
                    Type = TransactionType.Sale,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    Detail = detail
                };

                transaction.CalculateTotalPrice();

                // Guardar transacción
                var createdTransaction = await _repository.CreateTransactionAsync(transaction);

                // Actualizar stock (reducir cantidad)
                var stockUpdated = await _productService.UpdateProductStockAsync(productId, -quantity);

                if (!stockUpdated)
                {
                    _logger.LogError("Error al actualizar stock después de venta. Transacción ID: {TransactionId}", createdTransaction.Id);
                    // En un escenario real, podrías implementar un patrón de compensación aquí
                }

                _logger.LogInformation("Venta procesada exitosamente. Transacción ID: {TransactionId}, Producto ID: {ProductId}, Cantidad: {Quantity}", 
                    createdTransaction.Id, productId, quantity);

                return createdTransaction;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar venta para producto ID: {ProductId}", productId);
                return null;
            }
        }

        /// <summary>
        /// Procesa una transacción de compra actualizando el stock.
        /// </summary>
        public async Task<Transaction?> ProcessPurchaseAsync(int productId, int quantity, decimal unitPrice, string? detail = null)
        {
            try
            {
                // Validar que el producto existe
                if (!await _productService.ValidateProductExistsAsync(productId))
                {
                    _logger.LogWarning("Intento de compra de producto inexistente con ID: {ProductId}", productId);
                    return null;
                }

                // Crear transacción de compra
                var transaction = new Transaction
                {
                    Date = DateTime.UtcNow,
                    Type = TransactionType.Purchase,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    Detail = detail
                };

                transaction.CalculateTotalPrice();

                // Guardar transacción
                var createdTransaction = await _repository.CreateTransactionAsync(transaction);

                // Actualizar stock (aumentar cantidad)
                var stockUpdated = await _productService.UpdateProductStockAsync(productId, quantity);

                if (!stockUpdated)
                {
                    _logger.LogError("Error al actualizar stock después de compra. Transacción ID: {TransactionId}", createdTransaction.Id);
                    // En un escenario real, podrías implementar un patrón de compensación aquí
                }

                _logger.LogInformation("Compra procesada exitosamente. Transacción ID: {TransactionId}, Producto ID: {ProductId}, Cantidad: {Quantity}", 
                    createdTransaction.Id, productId, quantity);

                return createdTransaction;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar compra para producto ID: {ProductId}", productId);
                return null;
            }
        }

        /// <summary>
        /// Valida los datos de una transacción.
        /// </summary>
        /// <param name="transaction">Transacción a validar</param>
        /// <exception cref="ArgumentException">Se lanza si los datos de la transacción no son válidos</exception>
        private void ValidateTransaction(Transaction transaction)
        {
            if (transaction.ProductId <= 0)
                throw new ArgumentException("El ID del producto debe ser un número positivo", nameof(transaction));

            if (transaction.Quantity <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a 0", nameof(transaction));

            if (transaction.UnitPrice <= 0)
                throw new ArgumentException("El precio unitario debe ser mayor a 0", nameof(transaction));

            if (!Enum.IsDefined(typeof(TransactionType), transaction.Type))
                throw new ArgumentException("Tipo de transacción no válido", nameof(transaction));

            if (!string.IsNullOrEmpty(transaction.Detail) && transaction.Detail.Length > 500)
                throw new ArgumentException("El detalle no puede exceder 500 caracteres", nameof(transaction));
        }
    }
}
