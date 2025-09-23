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

        /// <summary>
        /// Obtiene transacciones que requieren asignación de procesamiento basándose en fechas límite y prioridad.
        /// </summary>
        /// <param name="urgentOnly">Solo transacciones marcadas como urgentes</param>
        /// <param name="dueDateThreshold">Días límite para considerar fechas cercanas</param>
        /// <returns>Lista de transacciones que requieren atención</returns>
        [HttpGet("requiring-assignment")]
        [ProducesResponseType(typeof(IEnumerable<Transaction>), 200)]
        public async Task<IActionResult> GetTransactionsRequiringAssignment(
            [FromQuery] bool urgentOnly = false,
            [FromQuery] int dueDateThreshold = 7)
        {
            try
            {
                _logger.LogInformation("Obteniendo transacciones que requieren asignación - Urgentes: {UrgentOnly}, Umbral días: {Threshold}", 
                    urgentOnly, dueDateThreshold);

                var transactions = await _transactionService.GetTransactionsRequiringAssignmentAsync(urgentOnly, dueDateThreshold);
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener transacciones que requieren asignación");
                return StatusCode(500, "Error interno del servidor al obtener transacciones.");
            }
        }

        /// <summary>
        /// Obtiene transacciones ordenadas por relevancia y prioridad de procesamiento.
        /// </summary>
        /// <param name="minPriority">Prioridad mínima (1-10)</param>
        /// <param name="maxResults">Número máximo de resultados</param>
        /// <returns>Lista de transacciones ordenadas por relevancia</returns>
        [HttpGet("by-relevance")]
        [ProducesResponseType(typeof(IEnumerable<Transaction>), 200)]
        public async Task<IActionResult> GetTransactionsByRelevance(
            [FromQuery] int minPriority = 1,
            [FromQuery] int maxResults = 50)
        {
            try
            {
                _logger.LogInformation("Obteniendo transacciones por relevancia - Prioridad mín: {MinPriority}, Máx resultados: {MaxResults}", 
                    minPriority, maxResults);

                var transactions = await _transactionService.GetTransactionsByRelevanceAsync(minPriority, maxResults);
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener transacciones por relevancia");
                return StatusCode(500, "Error interno del servidor al obtener transacciones.");
            }
        }

        /// <summary>
        /// Obtiene transacciones pendientes de asignación ordenadas por fechas límite.
        /// </summary>
        /// <returns>Lista de transacciones ordenadas por urgencia temporal</returns>
        [HttpGet("pending-assignment")]
        [ProducesResponseType(typeof(IEnumerable<Transaction>), 200)]
        public async Task<IActionResult> GetTransactionsPendingAssignment()
        {
            try
            {
                _logger.LogInformation("Obteniendo transacciones pendientes de asignación");

                var transactions = await _transactionService.GetTransactionsPendingAssignmentAsync();
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener transacciones pendientes de asignación");
                return StatusCode(500, "Error interno del servidor al obtener transacciones.");
            }
        }

        /// <summary>
        /// Obtiene transacciones asignadas a un usuario específico con filtros de procesamiento.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="processingStatus">Estado del procesamiento (opcional)</param>
        /// <param name="includeCompleted">Incluir procesamiento completado</param>
        /// <returns>Lista de transacciones asignadas al usuario</returns>
        [HttpGet("assigned-to/{userId}")]
        [ProducesResponseType(typeof(IEnumerable<Transaction>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetTransactionsAssignedToUser(
            int userId,
            [FromQuery] string? processingStatus = null,
            [FromQuery] bool includeCompleted = false)
        {
            if (userId <= 0)
                return BadRequest("El ID del usuario debe ser un número positivo");

            try
            {
                _logger.LogInformation("Obteniendo transacciones asignadas a usuario {UserId}", userId);

                var transactions = await _transactionService.GetTransactionsAssignedToUserAsync(userId, processingStatus, includeCompleted);
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener transacciones asignadas a usuario {UserId}", userId);
                return StatusCode(500, "Error interno del servidor al obtener transacciones.");
            }
        }

        /// <summary>
        /// Obtiene transacciones que requieren escalamiento basado en fechas vencidas.
        /// </summary>
        /// <returns>Lista de transacciones con fechas vencidas</returns>
        [HttpGet("overdue")]
        [ProducesResponseType(typeof(IEnumerable<Transaction>), 200)]
        public async Task<IActionResult> GetOverdueTransactions()
        {
            try
            {
                _logger.LogInformation("Obteniendo transacciones vencidas");

                var transactions = await _transactionService.GetOverdueTransactionsAsync();
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener transacciones vencidas");
                return StatusCode(500, "Error interno del servidor al obtener transacciones.");
            }
        }

        /// <summary>
        /// Asigna procesamiento de transacción a un usuario de manera inteligente.
        /// </summary>
        /// <param name="transactionId">ID de la transacción</param>
        /// <param name="request">Datos de la asignación</param>
        /// <returns>200 OK si la asignación fue exitosa</returns>
        [HttpPost("{transactionId}/assign-processing")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AssignTransactionProcessing(
            int transactionId,
            [FromBody] AssignProcessingRequest request)
        {
            if (transactionId <= 0)
                return BadRequest("El ID de la transacción debe ser un número positivo");

            if (request == null)
                return BadRequest("Los datos de asignación son requeridos");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                _logger.LogInformation("Asignando procesamiento de transacción {TransactionId} a usuario {UserId}", 
                    transactionId, request.AssignedUserId);

                var result = await _transactionService.AssignTransactionProcessingAsync(
                    transactionId, 
                    request.AssignedUserId, 
                    request.AssignedBy,
                    request.ProcessingDueDate,
                    request.ProcessingNotes);

                if (!result)
                    return NotFound($"Transacción con ID {transactionId} no encontrada");

                _logger.LogInformation("Procesamiento de transacción {TransactionId} asignado exitosamente", transactionId);
                return Ok(new { message = "Procesamiento asignado exitosamente", transactionId = transactionId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar procesamiento de transacción {TransactionId}", transactionId);
                return StatusCode(500, "Error interno del servidor al asignar procesamiento.");
            }
        }

        /// <summary>
        /// Actualiza el estado de procesamiento de una transacción.
        /// </summary>
        /// <param name="transactionId">ID de la transacción</param>
        /// <param name="request">Datos de actualización de estado</param>
        /// <returns>200 OK si la actualización fue exitosa</returns>
        [HttpPut("{transactionId}/processing-status")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateTransactionProcessingStatus(
            int transactionId,
            [FromBody] UpdateProcessingStatusRequest request)
        {
            if (transactionId <= 0)
                return BadRequest("El ID de la transacción debe ser un número positivo");

            if (request == null)
                return BadRequest("Los datos de actualización son requeridos");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                _logger.LogInformation("Actualizando estado de procesamiento de transacción {TransactionId} a {NewStatus}", 
                    transactionId, request.NewStatus);

                var result = await _transactionService.UpdateTransactionProcessingStatusAsync(
                    transactionId, 
                    request.NewStatus, 
                    request.UpdatedBy,
                    request.ProcessingNotes);

                if (!result)
                    return NotFound($"Transacción con ID {transactionId} no encontrada");

                return Ok(new { message = "Estado de procesamiento actualizado exitosamente", transactionId = transactionId, status = request.NewStatus });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado de procesamiento de transacción {TransactionId}", transactionId);
                return StatusCode(500, "Error interno del servidor al actualizar estado.");
            }
        }

        /// <summary>
        /// Obtiene estadísticas de carga de trabajo por transacciones.
        /// </summary>
        /// <returns>Estadísticas de procesamiento</returns>
        [HttpGet("processing-statistics")]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<IActionResult> GetProcessingStatistics()
        {
            try
            {
                _logger.LogInformation("Obteniendo estadísticas de procesamiento de transacciones");

                var statistics = await _transactionService.GetProcessingStatisticsAsync();
                return Ok(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas de procesamiento");
                return StatusCode(500, "Error interno del servidor al obtener estadísticas.");
            }
        }

        /// <summary>
        /// Analiza la carga de trabajo por usuario y fechas.
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha de fin</param>
        /// <returns>Análisis de carga de trabajo</returns>
        [HttpGet("workload-analysis")]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<IActionResult> GetWorkloadAnalysis(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var start = startDate ?? DateTime.UtcNow.AddDays(-30);
                var end = endDate ?? DateTime.UtcNow;

                _logger.LogInformation("Obteniendo análisis de carga de trabajo desde {StartDate} hasta {EndDate}", start, end);

                var analysis = await _transactionService.GetWorkloadAnalysisAsync(start, end);
                return Ok(analysis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener análisis de carga de trabajo");
                return StatusCode(500, "Error interno del servidor al obtener análisis.");
            }
        }

        /// <summary>
        /// Evalúa si un usuario está saturado basado en la cantidad de ítems relevantes asignados.
        /// Implementa el servicio que evalúa saturación por cantidad de ítems relevantes.
        /// </summary>
        /// <param name="userId">ID del usuario a evaluar</param>
        /// <param name="maxRelevantItems">Máximo número de ítems relevantes antes de considerar saturado</param>
        /// <param name="minPriority">Prioridad mínima para considerar relevante</param>
        /// <param name="onlyUrgent">Solo transacciones urgentes</param>
        /// <param name="daysUntilDueDate">Días hasta fecha límite</param>
        /// <param name="includeOverdue">Incluir transacciones vencidas</param>
        /// <param name="minProcessingHours">Horas mínimas de procesamiento</param>
        /// <returns>Información detallada de saturación por ítems relevantes</returns>
        [HttpGet("evaluate-user-saturation-by-relevant-items/{userId}")]
        [ProducesResponseType(typeof(TransactionRelevanceSaturationInfo), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> EvaluateUserSaturationByRelevantItems(
            int userId,
            [FromQuery] int maxRelevantItems = 5,
            [FromQuery] int minPriority = 7,
            [FromQuery] bool onlyUrgent = false,
            [FromQuery] int daysUntilDueDate = 7,
            [FromQuery] bool includeOverdue = true,
            [FromQuery] decimal minProcessingHours = 2.0m)
        {
            if (userId <= 0)
                return BadRequest("El ID del usuario debe ser un número positivo");

            try
            {
                _logger.LogInformation("Evaluando saturación por ítems relevantes del usuario {UserId} - Límite: {MaxItems}, Prioridad mín: {MinPriority}", 
                    userId, maxRelevantItems, minPriority);

                var relevanceCriteria = new RelevanceCriteria
                {
                    MinPriority = minPriority,
                    OnlyUrgent = onlyUrgent,
                    DaysUntilDueDate = daysUntilDueDate,
                    IncludeOverdue = includeOverdue,
                    MinProcessingHours = minProcessingHours,
                    RelevantComplexityLevels = new[] { "Complex", "Expert" }
                };

                var saturationInfo = await _transactionService.EvaluateUserSaturationByRelevantItemsAsync(
                    userId, maxRelevantItems, relevanceCriteria);

                return Ok(saturationInfo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al evaluar saturación por ítems relevantes del usuario {UserId}", userId);
                return StatusCode(500, "Error interno del servidor al evaluar saturación por ítems relevantes.");
            }
        }

        /// <summary>
        /// Obtiene transacciones altamente relevantes para evaluación de saturación.
        /// Define el criterio para identificar y contar ítems altamente relevantes.
        /// </summary>
        /// <param name="userId">ID del usuario (opcional)</param>
        /// <param name="minPriority">Prioridad mínima para considerar relevante</param>
        /// <param name="onlyUrgent">Solo transacciones urgentes</param>
        /// <param name="daysUntilDueDate">Días hasta fecha límite</param>
        /// <param name="includeOverdue">Incluir transacciones vencidas</param>
        /// <param name="minProcessingHours">Horas mínimas de procesamiento</param>
        /// <returns>Lista de transacciones consideradas altamente relevantes</returns>
        [HttpGet("highly-relevant-transactions")]
        [ProducesResponseType(typeof(IEnumerable<Transaction>), 200)]
        public async Task<IActionResult> GetHighlyRelevantTransactions(
            [FromQuery] int? userId = null,
            [FromQuery] int minPriority = 7,
            [FromQuery] bool onlyUrgent = false,
            [FromQuery] int daysUntilDueDate = 7,
            [FromQuery] bool includeOverdue = true,
            [FromQuery] decimal minProcessingHours = 2.0m)
        {
            try
            {
                _logger.LogInformation("Obteniendo transacciones altamente relevantes - Usuario: {UserId}, Prioridad mín: {MinPriority}", 
                    userId, minPriority);

                var relevanceCriteria = new RelevanceCriteria
                {
                    MinPriority = minPriority,
                    OnlyUrgent = onlyUrgent,
                    DaysUntilDueDate = daysUntilDueDate,
                    IncludeOverdue = includeOverdue,
                    MinProcessingHours = minProcessingHours,
                    RelevantComplexityLevels = new[] { "Complex", "Expert" }
                };

                var relevantTransactions = await _transactionService.GetHighlyRelevantTransactionsAsync(userId, relevanceCriteria);
                return Ok(relevantTransactions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener transacciones altamente relevantes");
                return StatusCode(500, "Error interno del servidor al obtener transacciones relevantes.");
            }
        }

        /// <summary>
        /// Analiza la saturación de un usuario según criterios establecidos para contar ítems relevantes.
        /// Proporciona análisis detallado basado en cantidad y características de ítems relevantes.
        /// </summary>
        /// <param name="userId">ID del usuario a analizar</param>
        /// <param name="maxRelevantItems">Máximo número de ítems relevantes</param>
        /// <param name="maxProcessingHours">Máximo de horas de procesamiento</param>
        /// <param name="itemCountWeight">Peso de la cantidad de ítems vs horas</param>
        /// <param name="includeTemporalAnalysis">Incluir análisis temporal</param>
        /// <param name="minPriority">Prioridad mínima para criterios de relevancia</param>
        /// <returns>Análisis completo de saturación por ítems relevantes</returns>
        [HttpGet("analyze-user-saturation-by-relevant-items/{userId}")]
        [ProducesResponseType(typeof(UserRelevanceAnalysis), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AnalyzeUserSaturationByRelevantItems(
            int userId,
            [FromQuery] int maxRelevantItems = 5,
            [FromQuery] decimal maxProcessingHours = 40.0m,
            [FromQuery] decimal itemCountWeight = 0.6m,
            [FromQuery] bool includeTemporalAnalysis = true,
            [FromQuery] int minPriority = 7)
        {
            if (userId <= 0)
                return BadRequest("El ID del usuario debe ser un número positivo");

            try
            {
                _logger.LogInformation("Analizando saturación por ítems relevantes del usuario {UserId} - Análisis completo", userId);

                var analysisParameters = new SaturationAnalysisParameters
                {
                    RelevanceCriteria = new RelevanceCriteria
                    {
                        MinPriority = minPriority,
                        OnlyUrgent = false,
                        DaysUntilDueDate = 7,
                        IncludeOverdue = true,
                        MinProcessingHours = 2.0m,
                        RelevantComplexityLevels = new[] { "Complex", "Expert" }
                    },
                    MaxRelevantItems = maxRelevantItems,
                    MaxProcessingHours = maxProcessingHours,
                    ItemCountWeight = itemCountWeight,
                    IncludeTemporalAnalysis = includeTemporalAnalysis
                };

                var analysis = await _transactionService.AnalyzeUserSaturationByRelevantItemsAsync(userId, analysisParameters);
                return Ok(analysis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al analizar saturación por ítems relevantes del usuario {UserId}", userId);
                return StatusCode(500, "Error interno del servidor al analizar saturación por ítems relevantes.");
            }
        }

        /// <summary>
        /// Obtiene estadísticas del sistema sobre saturación por ítems relevantes.
        /// Analiza la saturación de usuarios y establece criterios para contar ítems altamente relevantes.
        /// </summary>
        /// <param name="minPriority">Prioridad mínima para considerar relevante</param>
        /// <param name="onlyUrgent">Solo transacciones urgentes</param>
        /// <param name="daysUntilDueDate">Días hasta fecha límite</param>
        /// <param name="includeOverdue">Incluir transacciones vencidas</param>
        /// <param name="minProcessingHours">Horas mínimas de procesamiento</param>
        /// <returns>Estadísticas del sistema sobre saturación por relevancia</returns>
        [HttpGet("system-relevance-saturation-stats")]
        [ProducesResponseType(typeof(SystemRelevanceSaturationStats), 200)]
        public async Task<IActionResult> GetSystemRelevanceSaturationStats(
            [FromQuery] int minPriority = 7,
            [FromQuery] bool onlyUrgent = false,
            [FromQuery] int daysUntilDueDate = 7,
            [FromQuery] bool includeOverdue = true,
            [FromQuery] decimal minProcessingHours = 2.0m)
        {
            try
            {
                _logger.LogInformation("Obteniendo estadísticas de saturación por relevancia del sistema - Prioridad mín: {MinPriority}", minPriority);

                var relevanceCriteria = new RelevanceCriteria
                {
                    MinPriority = minPriority,
                    OnlyUrgent = onlyUrgent,
                    DaysUntilDueDate = daysUntilDueDate,
                    IncludeOverdue = includeOverdue,
                    MinProcessingHours = minProcessingHours,
                    RelevantComplexityLevels = new[] { "Complex", "Expert" }
                };

                var stats = await _transactionService.GetSystemRelevanceSaturationStatsAsync(relevanceCriteria);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas de saturación por relevancia del sistema");
                return StatusCode(500, "Error interno del servidor al obtener estadísticas de saturación por relevancia.");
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
        /// <summary>
        /// Mantiene ordenada una lista de ítems pendientes según relevancia y fechas.
        /// Implementa función para mantener ordenados los ítems pendientes de los usuarios.
        /// </summary>
        /// <param name="prioritizeByDueDate">Priorizar por fechas de vencimiento</param>
        /// <param name="prioritizeByRelevance">Priorizar por relevancia</param>
        /// <param name="maxResults">Número máximo de resultados</param>
        /// <returns>Lista ordenada de transacciones pendientes</returns>
        [HttpGet("maintain-ordered-pending-items")]
        [ProducesResponseType(typeof(IEnumerable<object>), 200)]
        public async Task<IActionResult> MaintainOrderedPendingItemsList(
            [FromQuery] bool prioritizeByDueDate = true,
            [FromQuery] bool prioritizeByRelevance = true,
            [FromQuery] int maxResults = 50)
        {
            try
            {
                _logger.LogInformation("Manteniendo lista ordenada de ítems pendientes - Fechas: {ByDate}, Relevancia: {ByRelevance}",
                    prioritizeByDueDate, prioritizeByRelevance);

                var orderedPendingItems = await _transactionService.MaintainOrderedPendingItemsListAsync(
                    null, prioritizeByDueDate, prioritizeByRelevance);

                var result = orderedPendingItems.Take(maxResults).Select(t => new
                {
                    t.Id,
                    t.ProductId,
                    t.Type,
                    t.ProcessingPriority,
                    t.RequiresUrgentProcessing,
                    t.ProcessingDueDate,
                    t.EstimatedProcessingHours,
                    t.ProcessingStatus,
                    t.AssignedUserId,
                    DaysUntilDue = t.ProcessingDueDate.HasValue 
                        ? (int)(t.ProcessingDueDate.Value - DateTime.UtcNow).TotalDays 
                        : (int?)null,
                    IsOverdue = t.ProcessingDueDate.HasValue && t.ProcessingDueDate.Value < DateTime.UtcNow,
                    AssignmentCategory = GetAssignmentCategory(t),
                    RecommendedPriority = GetRecommendedPriority(t)
                });

                return Ok(new
                {
                    orderedPendingItems = result,
                    orderingCriteria = new
                    {
                        prioritizeByDueDate,
                        prioritizeByRelevance,
                        maxResults
                    },
                    summary = new
                    {
                        totalItems = result.Count(),
                        urgentItems = result.Count(i => ((dynamic)i).RequiresUrgentProcessing),
                        overdueItems = result.Count(i => ((dynamic)i).IsOverdue),
                        criticalItems = result.Count(i => ((dynamic)i).AssignmentCategory == "CRITICAL")
                    },
                    lastUpdated = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al mantener lista ordenada de ítems pendientes");
                return StatusCode(500, "Error interno del servidor al ordenar ítems pendientes.");
            }
        }

        /// <summary>
        /// Identifica ítems cuya fecha de entrega esté próxima a vencer (menos de tres días)
        /// y los asigne prioritariamente a usuarios con menor carga de trabajo.
        /// Cumple con el criterio de aceptación especificado.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento (por defecto 3)</param>
        /// <param name="maxUserWorkloadHours">Máximo de horas para considerar baja carga</param>
        /// <returns>Resultado de asignaciones automáticas</returns>
        [HttpPost("identify-and-assign-near-due-items")]
        [ProducesResponseType(typeof(TransactionAssignmentResult), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> IdentifyAndAssignNearDueItemsToLowWorkloadUsers(
            [FromQuery] int daysThreshold = 3,
            [FromQuery] decimal maxUserWorkloadHours = 40.0m)
        {
            if (daysThreshold <= 0 || daysThreshold > 30)
                return BadRequest("El umbral de días debe estar entre 1 y 30");

            if (maxUserWorkloadHours <= 0 || maxUserWorkloadHours > 80)
                return BadRequest("Las horas máximas de carga deben estar entre 1 y 80");

            try
            {
                _logger.LogInformation("Iniciando identificación y asignación automática de ítems próximos a vencer - Umbral: {Days} días",
                    daysThreshold);

                var assignmentResult = await _transactionService.IdentifyAndAssignNearDueItemsToLowWorkloadUsersAsync(
                    daysThreshold, maxUserWorkloadHours);

                if (assignmentResult.Success)
                {
                    return Ok(new
                    {
                        success = assignmentResult.Success,
                        message = assignmentResult.Message,
                        statistics = new
                        {
                            assignmentResult.TotalIdentifiedItems,
                            assignmentResult.TotalAssignedItems,
                            assignmentResult.OptimalDistributionAchieved,
                            assignmentEfficiency = assignmentResult.TotalIdentifiedItems > 0 
                                ? (decimal)assignmentResult.TotalAssignedItems / assignmentResult.TotalIdentifiedItems * 100 
                                : 0
                        },
                        assignmentDetails = assignmentResult.AssignmentDetails,
                        criteria = new
                        {
                            daysThreshold,
                            maxUserWorkloadHours,
                            appliedAt = assignmentResult.AssignmentTimestamp
                        }
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = assignmentResult.Message,
                        details = "No se pudieron realizar asignaciones automáticas"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al identificar y asignar ítems próximos a vencer");
                return StatusCode(500, "Error interno del servidor en asignación automática.");
            }
        }

        /// <summary>
        /// Gestiona la ordenación de ítems pendientes tras una asignación.
        /// Establece criterios de ordenación después de asignaciones.
        /// </summary>
        /// <param name="assignedTransactionId">ID de transacción recién asignada</param>
        /// <param name="assignedUserId">ID del usuario asignado</param>
        /// <returns>Lista actualizada de transacciones pendientes ordenada</returns>
        [HttpPost("manage-pending-items-ordering-after-assignment")]
        [ProducesResponseType(typeof(TransactionListManagementResult), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> ManagePendingItemsOrderingAfterAssignment([FromBody] ManageOrderingAfterAssignmentRequest request)
        {
            if (request == null)
                return BadRequest("Los datos de la solicitud son requeridos");

            if (request.AssignedTransactionId <= 0)
                return BadRequest("El ID de transacción debe ser un número positivo");

            if (request.AssignedUserId <= 0)
                return BadRequest("El ID del usuario debe ser un número positivo");

            try
            {
                _logger.LogInformation("Gestionando ordenación después de asignación - Transacción: {TransactionId}, Usuario: {UserId}",
                    request.AssignedTransactionId, request.AssignedUserId);

                var managementResult = await _transactionService.ManagePendingItemsOrderingAfterAssignmentAsync(
                    request.AssignedTransactionId, request.AssignedUserId);

                if (managementResult.Success)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Ordenación de ítems pendientes gestionada exitosamente",
                        assignmentInfo = new
                        {
                            managementResult.AssignedTransactionId,
                            managementResult.AssignedUserId,
                            managementResult.LastUpdated
                        },
                        updatedLists = new
                        {
                            pendingTransactions = managementResult.UpdatedPendingTransactions,
                            userAssignedTransactions = managementResult.UserAssignedTransactions
                        },
                        managementStats = managementResult.ManagementStats,
                        redistributionRecommendations = managementResult.RedistributionRecommendations.Any() 
                            ? managementResult.RedistributionRecommendations 
                            : new[] { new { message = "No se requiere redistribución en este momento" } }
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = managementResult.Message,
                        assignedTransactionId = request.AssignedTransactionId,
                        assignedUserId = request.AssignedUserId
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al gestionar ordenación después de asignación");
                return StatusCode(500, "Error interno del servidor en gestión de ordenación.");
            }
        }

        // Métodos auxiliares privados
        private string GetAssignmentCategory(Transaction transaction)
        {
            if (transaction.ProcessingDueDate.HasValue && transaction.ProcessingDueDate.Value < DateTime.UtcNow)
                return "OVERDUE";
            
            if (transaction.ProcessingDueDate.HasValue && (transaction.ProcessingDueDate.Value - DateTime.UtcNow).TotalDays <= 1)
                return "CRITICAL";
            
            if (transaction.RequiresUrgentProcessing && transaction.ProcessingPriority >= 8)
                return "HIGH_PRIORITY";
            
            if (transaction.ProcessingPriority >= 6)
                return "MEDIUM_PRIORITY";
            
            return "NORMAL";
        }

        private string GetRecommendedPriority(Transaction transaction)
        {
            var urgencyScore = transaction.RequiresUrgentProcessing ? 100 : 
                (transaction.ProcessingPriority >= 8 ? 80 : 
                (transaction.ProcessingPriority >= 6 ? 60 : 40));
            
            var timeScore = 10;
            if (transaction.ProcessingDueDate.HasValue)
            {
                var daysUntilDue = (transaction.ProcessingDueDate.Value - DateTime.UtcNow).TotalDays;
                timeScore = daysUntilDue switch
                {
                    < 0 => 100,
                    <= 1 => 90,
                    <= 3 => 70,
                    <= 7 => 50,
                    _ => 20
                };
            }
            
            var relevanceScore = transaction.ProcessingPriority * 10;
            var totalScore = (urgencyScore * 0.4) + (timeScore * 0.35) + (relevanceScore * 0.25);

            return totalScore switch
            {
                >= 90 => "Immediate",
                >= 70 => "High",
                >= 50 => "Medium",
                >= 30 => "Low",
                _ => "Deferred"
            };
        /// <summary>
        /// Identifica transacciones con fechas cercanas de entrega (próximas a vencer).
        /// Servicio que identifique ítems con fechas de entrega próximas.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento (por defecto 3)</param>
        /// <param name="includeAssigned">Incluir transacciones ya asignadas</param>
        /// <returns>Lista de transacciones próximas a vencer</returns>
        [HttpGet("identify-near-due-transactions")]
        [ProducesResponseType(typeof(IEnumerable<object>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> IdentifyNearDueTransactions(
            [FromQuery] int daysThreshold = 3,
            [FromQuery] bool includeAssigned = false)
        {
            if (daysThreshold <= 0 || daysThreshold > 30)
                return BadRequest("El umbral de días debe estar entre 1 y 30");

            try
            {
                _logger.LogInformation("Identificando transacciones próximas a vencer - Umbral: {Days} días", daysThreshold);

                var nearDueTransactions = await _transactionService.IdentifyNearDueTransactionsAsync(daysThreshold, includeAssigned);

                var result = nearDueTransactions.Select(t => new
                {
                    t.Id,
                    t.ProductId,
                    t.Type,
                    t.ProcessingPriority,
                    t.RequiresUrgentProcessing,
                    t.ProcessingDueDate,
                    t.EstimatedProcessingHours,
                    t.AssignedUserId,
                    t.ProcessingStatus,
                    DaysUntilDue = t.ProcessingDueDate.HasValue 
                        ? (int)(t.ProcessingDueDate.Value - DateTime.UtcNow).TotalDays 
                        : (int?)null,
                    IsAssigned = t.AssignedUserId.HasValue,
                    CriticalityLevel = t.GetPendingAssignmentCategory(),
                    UrgencyScore = t.CalculatePendingOrderingScore(),
                    AssignmentCategory = GetAssignmentCategory(t),
                    RecommendedPriority = GetRecommendedPriority(t)
                });

                return Ok(new
                {
                    nearDueTransactions = result,
                    summary = new
                    {
                        totalFound = result.Count(),
                        unassignedCount = result.Count(t => !((dynamic)t).IsAssigned),
                        criticalCount = result.Count(t => ((dynamic)t).CriticalityLevel == "CRITICAL"),
                        urgentCount = result.Count(t => ((dynamic)t).RequiresUrgentProcessing),
                        averageDaysUntilDue = result.Where(t => ((dynamic)t).DaysUntilDue.HasValue)
                            .DefaultIfEmpty()
                            .Average(t => ((dynamic)t).DaysUntilDue ?? 0),
                        averageUrgencyScore = result.Any() ? result.Average(t => ((dynamic)t).UrgencyScore) : 0
                    },
                    criteria = new
                    {
                        daysThreshold,
                        includeAssigned,
                        evaluatedAt = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al identificar transacciones próximas a vencer");
                return StatusCode(500, "Error interno del servidor al identificar transacciones próximas a vencer.");
            }
        }

        /// <summary>
        /// Implementa mecanismo de asignación a usuarios basado en su carga de trabajo.
        /// Asigna ítems con fechas de entrega próximas evaluando la carga de trabajo de los usuarios.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento</param>
        /// <param name="maxUserWorkloadHours">Máximo de horas para considerar usuario con baja carga</param>
        /// <returns>Resultado de asignaciones automáticas</returns>
        [HttpPost("assign-near-due-by-workload")]
        [ProducesResponseType(typeof(TransactionWorkloadAssignmentResult), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AssignNearDueTransactionsByWorkload(
            [FromQuery] int daysThreshold = 3,
            [FromQuery] decimal maxUserWorkloadHours = 40.0m)
        {
            if (daysThreshold <= 0 || daysThreshold > 30)
                return BadRequest("El umbral de días debe estar entre 1 y 30");

            if (maxUserWorkloadHours <= 0 || maxUserWorkloadHours > 80)
                return BadRequest("Las horas máximas de carga deben estar entre 1 y 80");

            try
            {
                _logger.LogInformation("Iniciando asignación por carga de trabajo de transacciones próximas a vencer - Umbral: {Days} días",
                    daysThreshold);

                var assignmentResult = await _transactionService.AssignNearDueTransactionsByWorkloadAsync(
                    daysThreshold, maxUserWorkloadHours);

                if (assignmentResult.Success)
                {
                    return Ok(new
                    {
                        success = assignmentResult.Success,
                        message = assignmentResult.Message,
                        statistics = new
                        {
                            assignmentResult.TotalIdentifiedTransactions,
                            assignmentResult.TotalAssignedTransactions,
                            assignmentResult.OptimalDistributionAchieved,
                            assignmentResult.AssignmentEfficiency,
                            assignmentRate = assignmentResult.TotalIdentifiedTransactions > 0 
                                ? (decimal)assignmentResult.TotalAssignedTransactions / assignmentResult.TotalIdentifiedTransactions * 100 
                                : 0
                        },
                        transactionsNearDue = assignmentResult.TransactionsNearDue,
                        availableUsers = assignmentResult.AvailableUsers.Select(u => new
                        {
                            u.UserId,
                            u.UserName,
                            u.TotalWorkloadHours,
                            u.WorkloadPercentage,
                            u.WorkloadCategory,
                            u.AssignmentRecommendation,
                            u.TotalNearDueItems,
                            u.AvailableCapacityHours
                        }),
                        assignmentDetails = assignmentResult.AssignmentDetails,
                        criteria = new
                        {
                            daysThreshold,
                            maxUserWorkloadHours,
                            processedAt = assignmentResult.ProcessedAt
                        }
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = assignmentResult.Message,
                        details = "No se pudieron realizar asignaciones automáticas por carga de trabajo"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar transacciones por carga de trabajo");
                return StatusCode(500, "Error interno del servidor en asignación por carga de trabajo.");
            }
        }

        /// <summary>
        /// Evalúa la carga de trabajo de usuarios para asignación de transacciones.
        /// Proporciona análisis de carga de trabajo de usuarios para estrategia de asignación.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas de trabajo consideradas</param>
        /// <param name="includeDetailed">Incluir información detallada</param>
        /// <returns>Información de carga de trabajo por usuario</returns>
        [HttpGet("evaluate-users-workload-for-assignment")]
        [ProducesResponseType(typeof(IEnumerable<object>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> EvaluateUsersWorkloadForTransactionAssignment(
            [FromQuery] decimal maxWorkloadHours = 40.0m,
            [FromQuery] bool includeDetailed = true)
        {
            if (maxWorkloadHours <= 0 || maxWorkloadHours > 80)
                return BadRequest("Las horas máximas de trabajo deben estar entre 1 y 80");

            try
            {
                _logger.LogInformation("Evaluando carga de trabajo de usuarios para transacciones - Límite: {MaxHours}h", maxWorkloadHours);

                var userWorkloadInfo = await _transactionService.EvaluateUsersWorkloadForTransactionAssignmentAsync(maxWorkloadHours);

                var result = userWorkloadInfo.Select(u => new
                {
                    u.UserId,
                    u.UserName,
                    u.TotalWorkloadHours,
                    u.MaxCapacityHours,
                    u.AvailableCapacityHours,
                    u.WorkloadPercentage,
                    u.WorkloadCategory,
                    u.TimePressureLevel,
                    u.AssignmentRecommendation,
                    summary = includeDetailed ? new
                    {
                        u.TotalAssignedItems,
                        u.UrgentProductsCount,
                        u.TotalNearDueItems,
                        u.ProductWorkloadHours,
                        u.AssignedProductsCount
                    } : null
                });

                var availableUsers = result.Where(u => u.AssignmentRecommendation == "AVAILABLE_FOR_ASSIGNMENT");
                var limitedAvailability = result.Where(u => u.AssignmentRecommendation == "LIMITED_AVAILABILITY");
                var notAvailable = result.Where(u => u.AssignmentRecommendation == "NOT_AVAILABLE");

                return Ok(new
                {
                    userWorkloadEvaluation = result.OrderBy(u => u.WorkloadPercentage),
                    capacityAnalysis = new
                    {
                        totalUsers = result.Count(),
                        availableForAssignment = availableUsers.Count(),
                        limitedAvailability = limitedAvailability.Count(),
                        notAvailable = notAvailable.Count(),
                        averageWorkloadPercentage = result.Any() ? result.Average(u => u.WorkloadPercentage) : 0,
                        totalSystemCapacity = result.Sum(u => u.MaxCapacityHours),
                        totalSystemWorkload = result.Sum(u => u.TotalWorkloadHours),
                        systemUtilizationPercentage = result.Sum(u => u.MaxCapacityHours) > 0 
                            ? result.Sum(u => u.TotalWorkloadHours) / result.Sum(u => u.MaxCapacityHours) * 100 
                            : 0
                    },
                    recommendations = new
                    {
                        bestCandidatesForAssignment = availableUsers
                            .OrderBy(u => u.WorkloadPercentage)
                            .ThenBy(u => u.TotalNearDueItems)
                            .Take(3)
                            .Select(u => new { u.UserId, u.UserName, u.WorkloadPercentage, u.AvailableCapacityHours }),
                        overloadedUsers = notAvailable
                            .Where(u => u.WorkloadCategory == "OVERLOADED")
                            .Select(u => new { u.UserId, u.UserName, u.WorkloadPercentage, u.WorkloadCategory }),
                        redistributionNeeded = notAvailable.Count() > result.Count() * 0.3 // Más del 30% no disponible
                    },
                    criteria = new
                    {
                        maxWorkloadHours,
                        includeDetailed,
                        evaluatedAt = DateTime.UtcNow
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al evaluar carga de trabajo de usuarios para transacciones");
                return StatusCode(500, "Error interno del servidor al evaluar carga de trabajo.");
            }
        }
    }

    /// <summary>
    /// Clase que representa una solicitud de gestión de ordenación después de asignación.
    /// </summary>
    public class ManageOrderingAfterAssignmentRequest
    {
        /// <summary>
        /// ID de la transacción recién asignada.
        /// </summary>
        public int AssignedTransactionId { get; set; }

        /// <summary>
        /// ID del usuario al que se asignó la transacción.
        /// </summary>
        public int AssignedUserId { get; set; }
    }

    /// <summary>
    /// Clase que representa una solicitud de asignación de procesamiento.
    /// </summary>
    public class AssignProcessingRequest
    {
        /// <summary>
        /// ID del usuario al que se asigna el procesamiento.
        /// </summary>
        public int AssignedUserId { get; set; }

        /// <summary>
        /// ID del usuario que realiza la asignación.
        /// </summary>
        public int AssignedBy { get; set; }

        /// <summary>
        /// Fecha límite para completar el procesamiento.
        /// </summary>
        public DateTime? ProcessingDueDate { get; set; }

        /// <summary>
        /// Notas adicionales sobre la asignación.
        /// </summary>
        public string? ProcessingNotes { get; set; }
    }

    /// <summary>
    /// Clase que representa una solicitud de actualización de estado de procesamiento.
    /// </summary>
    public class UpdateProcessingStatusRequest
    {
        /// <summary>
        /// Nuevo estado de procesamiento.
        /// </summary>
        public string NewStatus { get; set; } = string.Empty;

        /// <summary>
        /// ID del usuario que actualiza el estado.
        /// </summary>
        public int UpdatedBy { get; set; }

        /// <summary>
        /// Notas adicionales sobre la actualización.
        /// </summary>
        public string? ProcessingNotes { get; set; }
    }
}
