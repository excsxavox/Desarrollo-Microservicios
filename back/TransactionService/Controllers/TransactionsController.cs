using Microsoft.AspNetCore.Mvc;
using TransactionService.Models;
using TransactionService.Services;
using TransactionService.Data;

namespace TransactionService.Controllers
{
    /// <summary>
    /// Controlador REST para la gestión de transacciones.
    /// Proporciona endpoints para CRUD completo de transacciones con validación de stock.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;
        private readonly ILogger<TransactionsController> _logger;

        /// <summary>
        /// Constructor que recibe las dependencias necesarias.
        /// </summary>
        /// <param name="transactionService">Servicio de transacciones</param>
        /// <param name="logger">Logger para registrar eventos</param>
        public TransactionsController(ITransactionService transactionService, ILogger<TransactionsController> logger)
        {
            _transactionService = transactionService ?? throw new ArgumentNullException(nameof(transactionService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Obtiene una lista paginada de transacciones con filtros opcionales.
        /// </summary>
        /// <param name="pageNumber">Número de página (por defecto 1)</param>
        /// <param name="pageSize">Tamaño de página (por defecto 10)</param>
        /// <param name="productId">Filtro por ID del producto</param>
        /// <param name="startDate">Filtro por fecha de inicio</param>
        /// <param name="endDate">Filtro por fecha de fin</param>
        /// <param name="type">Filtro por tipo de transacción</param>
        /// <param name="sortBy">Campo por el cual ordenar</param>
        /// <param name="sortDirection">Dirección del ordenamiento (asc/desc)</param>
        /// <returns>Lista paginada de transacciones</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<Transaction>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetTransactions(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? productId = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] TransactionType? type = null,
            [FromQuery] string sortBy = "Date",
            [FromQuery] string sortDirection = "desc")
        {
            try
            {
                _logger.LogInformation("Obteniendo transacciones - Página: {PageNumber}, Tamaño: {PageSize}", pageNumber, pageSize);

                var result = await _transactionService.GetTransactionsAsync(pageNumber, pageSize, productId, startDate, endDate, type, sortBy, sortDirection);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener transacciones");
                return StatusCode(500, "Error interno del servidor al obtener transacciones.");
            }
        }

        /// <summary>
        /// Obtiene una transacción específica por su ID.
        /// </summary>
        /// <param name="id">ID de la transacción</param>
        /// <returns>Transacción encontrada o 404 si no existe</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Transaction), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetTransaction(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID de la transacción debe ser un número positivo.");
            }

            try
            {
                _logger.LogInformation("Obteniendo transacción con ID: {TransactionId}", id);

                var transaction = await _transactionService.GetTransactionByIdAsync(id);
                
                if (transaction == null)
                {
                    _logger.LogWarning("Transacción con ID {TransactionId} no encontrada", id);
                    return NotFound($"Transacción con ID {id} no encontrada.");
                }
                
                return Ok(transaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener transacción con ID: {TransactionId}", id);
                return StatusCode(500, "Error interno del servidor al obtener la transacción.");
            }
        }

        /// <summary>
        /// Crea una nueva transacción en el sistema.
        /// </summary>
        /// <param name="transaction">Transacción a crear</param>
        /// <returns>Transacción creada con ID asignado</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Transaction), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateTransaction([FromBody] Transaction transaction)
        {
            if (transaction == null)
            {
                return BadRequest("Los datos de la transacción son requeridos.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation("Creando nueva transacción de tipo {TransactionType} para producto {ProductId}", 
                    transaction.Type, transaction.ProductId);

                var createdTransaction = await _transactionService.CreateTransactionAsync(transaction);
                
                if (createdTransaction == null)
                {
                    return BadRequest("No se pudo procesar la transacción. Verifique que el producto existe y que hay stock suficiente para ventas.");
                }
                
                _logger.LogInformation("Transacción creada exitosamente con ID: {TransactionId}", createdTransaction.Id);
                
                return CreatedAtAction(nameof(GetTransaction), new { id = createdTransaction.Id }, createdTransaction);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear transacción");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear transacción");
                return StatusCode(500, "Error interno del servidor al crear la transacción.");
            }
        }

        /// <summary>
        /// Actualiza una transacción existente.
        /// </summary>
        /// <param name="id">ID de la transacción a actualizar</param>
        /// <param name="transaction">Transacción con los datos actualizados</param>
        /// <returns>200 OK si la actualización fue exitosa</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateTransaction(int id, [FromBody] Transaction transaction)
        {
            if (id != transaction.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID de la transacción.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation("Actualizando transacción con ID: {TransactionId}", id);

                var result = await _transactionService.UpdateTransactionAsync(id, transaction);
                
                if (!result)
                {
                    _logger.LogWarning("Transacción con ID {TransactionId} no encontrada para actualizar", id);
                    return NotFound($"Transacción con ID {id} no encontrada.");
                }
                
                _logger.LogInformation("Transacción con ID {TransactionId} actualizada exitosamente", id);
                return Ok(new { message = "Transacción actualizada exitosamente", id = id });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar transacción con ID: {TransactionId}", id);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar transacción con ID: {TransactionId}", id);
                return StatusCode(500, "Error interno del servidor al actualizar la transacción.");
            }
        }

        /// <summary>
        /// Elimina una transacción del sistema.
        /// </summary>
        /// <param name="id">ID de la transacción a eliminar</param>
        /// <returns>200 OK si la eliminación fue exitosa</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID de la transacción debe ser un número positivo.");
            }

            try
            {
                _logger.LogInformation("Eliminando transacción con ID: {TransactionId}", id);

                var result = await _transactionService.DeleteTransactionAsync(id);
                
                if (!result)
                {
                    _logger.LogWarning("Transacción con ID {TransactionId} no encontrada para eliminar", id);
                    return NotFound($"Transacción con ID {id} no encontrada.");
                }
                
                _logger.LogInformation("Transacción con ID {TransactionId} eliminada exitosamente", id);
                return Ok(new { message = "Transacción eliminada exitosamente", id = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar transacción con ID: {TransactionId}", id);
                return StatusCode(500, "Error interno del servidor al eliminar la transacción.");
            }
        }

        /// <summary>
        /// Obtiene el historial de transacciones de un producto específico.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <param name="startDate">Fecha de inicio del filtro (opcional)</param>
        /// <param name="endDate">Fecha de fin del filtro (opcional)</param>
        /// <param name="type">Tipo de transacción (opcional)</param>
        /// <returns>Lista de transacciones del producto</returns>
        [HttpGet("product/{productId}/history")]
        [ProducesResponseType(typeof(IEnumerable<Transaction>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetProductTransactionHistory(int productId,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] TransactionType? type = null)
        {
            if (productId <= 0)
            {
                return BadRequest("El ID del producto debe ser un número positivo.");
            }

            try
            {
                _logger.LogInformation("Obteniendo historial de transacciones para producto ID: {ProductId}", productId);

                var transactions = await _transactionService.GetProductTransactionHistoryAsync(productId, startDate, endDate, type);
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener historial de transacciones para producto ID: {ProductId}", productId);
                return StatusCode(500, "Error interno del servidor al obtener el historial de transacciones.");
            }
        }

        /// <summary>
        /// Procesa una transacción de venta validando el stock disponible.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <param name="quantity">Cantidad a vender</param>
        /// <param name="unitPrice">Precio unitario de la venta</param>
        /// <param name="detail">Detalles adicionales de la venta</param>
        /// <returns>Transacción de venta creada o 400 si no hay stock suficiente</returns>
        [HttpPost("sale")]
        [ProducesResponseType(typeof(Transaction), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ProcessSale([FromBody] SaleRequest request)
        {
            if (request == null)
            {
                return BadRequest("Los datos de la venta son requeridos.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation("Procesando venta para producto ID: {ProductId}, Cantidad: {Quantity}", 
                    request.ProductId, request.Quantity);

                var transaction = await _transactionService.ProcessSaleAsync(request.ProductId, request.Quantity, request.UnitPrice, request.Detail);
                
                if (transaction == null)
                {
                    return BadRequest("No se pudo procesar la venta. Verifique que el producto existe y que hay stock suficiente.");
                }
                
                _logger.LogInformation("Venta procesada exitosamente con ID: {TransactionId}", transaction.Id);
                
                return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, transaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar venta para producto ID: {ProductId}", request.ProductId);
                return StatusCode(500, "Error interno del servidor al procesar la venta.");
            }
        }

        /// <summary>
        /// Procesa una transacción de compra actualizando el stock.
        /// </summary>
        /// <param name="request">Datos de la compra</param>
        /// <returns>Transacción de compra creada</returns>
        [HttpPost("purchase")]
        [ProducesResponseType(typeof(Transaction), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ProcessPurchase([FromBody] PurchaseRequest request)
        {
            if (request == null)
            {
                return BadRequest("Los datos de la compra son requeridos.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation("Procesando compra para producto ID: {ProductId}, Cantidad: {Quantity}", 
                    request.ProductId, request.Quantity);

                var transaction = await _transactionService.ProcessPurchaseAsync(request.ProductId, request.Quantity, request.UnitPrice, request.Detail);
                
                if (transaction == null)
                {
                    return BadRequest("No se pudo procesar la compra. Verifique que el producto existe.");
                }
                
                _logger.LogInformation("Compra procesada exitosamente con ID: {TransactionId}", transaction.Id);
                
                return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, transaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar compra para producto ID: {ProductId}", request.ProductId);
                return StatusCode(500, "Error interno del servidor al procesar la compra.");
            }
        }
    }

    /// <summary>
    /// Clase que representa una solicitud de venta.
    /// </summary>
    public class SaleRequest
    {
        /// <summary>
        /// ID del producto a vender.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Cantidad a vender.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Precio unitario de la venta.
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Detalles adicionales de la venta.
        /// </summary>
        public string? Detail { get; set; }
    }

    /// <summary>
    /// Clase que representa una solicitud de compra.
    /// </summary>
    public class PurchaseRequest
    {
        /// <summary>
        /// ID del producto a comprar.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Cantidad a comprar.
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Precio unitario de la compra.
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Detalles adicionales de la compra.
        /// </summary>
        public string? Detail { get; set; }
    }
}
