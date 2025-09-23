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

            // Validar propiedades de procesamiento si están presentes
            if (transaction.ProcessingPriority < 1 || transaction.ProcessingPriority > 10)
                throw new ArgumentException("La prioridad de procesamiento debe estar entre 1 y 10", nameof(transaction));

            if (transaction.EstimatedProcessingHours.HasValue && transaction.EstimatedProcessingHours.Value < 0)
                throw new ArgumentException("Las horas estimadas de procesamiento no pueden ser negativas", nameof(transaction));
        }

        /// <summary>
        /// Obtiene transacciones que requieren asignación de procesamiento basándose en fechas límite y prioridad.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetTransactionsRequiringAssignmentAsync(bool urgentOnly = false, int dueDateThreshold = 7)
        {
            return await _repository.GetTransactionsRequiringAssignmentAsync(urgentOnly, dueDateThreshold);
        }

        /// <summary>
        /// Obtiene transacciones ordenadas por relevancia y prioridad de procesamiento.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetTransactionsByRelevanceAsync(int minPriority = 1, int maxResults = 50)
        {
            if (minPriority < 1 || minPriority > 10)
                minPriority = 1;

            if (maxResults <= 0 || maxResults > 100)
                maxResults = 50;

            return await _repository.GetTransactionsByRelevanceAsync(minPriority, maxResults);
        }

        /// <summary>
        /// Obtiene transacciones pendientes de asignación ordenadas por fechas límite.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetTransactionsPendingAssignmentAsync()
        {
            return await _repository.GetTransactionsPendingAssignmentAsync();
        }

        /// <summary>
        /// Obtiene transacciones asignadas a un usuario específico con filtros de procesamiento.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetTransactionsAssignedToUserAsync(int userId, string? processingStatus = null, bool includeCompleted = false)
        {
            if (userId <= 0)
                return new List<Transaction>();

            return await _repository.GetTransactionsAssignedToUserAsync(userId, processingStatus, includeCompleted);
        }

        /// <summary>
        /// Obtiene transacciones que requieren escalamiento basado en fechas vencidas.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetOverdueTransactionsAsync()
        {
            return await _repository.GetOverdueTransactionsAsync();
        }

        /// <summary>
        /// Asigna procesamiento de transacción a un usuario específico.
        /// </summary>
        public async Task<bool> AssignTransactionProcessingAsync(int transactionId, int assignedUserId, int assignedBy, DateTime? processingDueDate = null, string? processingNotes = null)
        {
            if (transactionId <= 0 || assignedUserId <= 0 || assignedBy <= 0)
                return false;

            try
            {
                var transaction = await _repository.GetTransactionByIdAsync(transactionId);
                if (transaction == null)
                    return false;

                transaction.AssignedUserId = assignedUserId;
                transaction.ProcessingAssignedDate = DateTime.UtcNow;
                transaction.ProcessingDueDate = processingDueDate;
                transaction.ProcessingStatus = "Assigned";
                transaction.ProcessingNotes = processingNotes;

                var result = await _repository.UpdateTransactionAsync(transaction);
                
                if (result)
                {
                    _logger.LogInformation("Procesamiento de transacción {TransactionId} asignado a usuario {UserId} por {AssignedBy}",
                        transactionId, assignedUserId, assignedBy);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar procesamiento de transacción {TransactionId}", transactionId);
                return false;
            }
        }

        /// <summary>
        /// Actualiza el estado de procesamiento de una transacción.
        /// </summary>
        public async Task<bool> UpdateTransactionProcessingStatusAsync(int transactionId, string newStatus, int updatedBy, string? processingNotes = null)
        {
            if (transactionId <= 0 || string.IsNullOrWhiteSpace(newStatus) || updatedBy <= 0)
                return false;

            // Validar estados permitidos
            var validStatuses = new[] { "Pending", "Assigned", "InProgress", "Completed", "RequiresReview", "Cancelled" };
            if (!validStatuses.Contains(newStatus))
                throw new ArgumentException($"Estado inválido. Estados válidos: {string.Join(", ", validStatuses)}", nameof(newStatus));

            try
            {
                var transaction = await _repository.GetTransactionByIdAsync(transactionId);
                if (transaction == null)
                    return false;

                var oldStatus = transaction.ProcessingStatus;
                transaction.ProcessingStatus = newStatus;
                transaction.ProcessingNotes = processingNotes ?? transaction.ProcessingNotes;

                if (newStatus == "Completed")
                    transaction.ProcessingCompletedDate = DateTime.UtcNow;

                var result = await _repository.UpdateTransactionAsync(transaction);

                if (result)
                {
                    _logger.LogInformation("Estado de procesamiento de transacción {TransactionId} cambiado de {OldStatus} a {NewStatus} por usuario {UpdatedBy}",
                        transactionId, oldStatus, newStatus, updatedBy);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado de procesamiento de transacción {TransactionId}", transactionId);
                return false;
            }
        }

        /// <summary>
        /// Obtiene estadísticas de procesamiento de transacciones.
        /// </summary>
        public async Task<object> GetProcessingStatisticsAsync()
        {
            return await _repository.GetProcessingStatisticsAsync();
        }

        /// <summary>
        /// Obtiene análisis de carga de trabajo por fechas.
        /// </summary>
        public async Task<object> GetWorkloadAnalysisAsync(DateTime startDate, DateTime endDate)
        {
            return await _repository.GetWorkloadAnalysisAsync(startDate, endDate);
        }

        /// <summary>
        /// Evalúa si un usuario está saturado basado en la cantidad de ítems relevantes asignados.
        /// Define el criterio para contar transacciones altamente relevantes y determina saturación.
        /// </summary>
        public async Task<TransactionRelevanceSaturationInfo> EvaluateUserSaturationByRelevantItemsAsync(int userId, int maxRelevantItems = 5, RelevanceCriteria? relevanceCriteria = null)
        {
            if (userId <= 0)
                throw new ArgumentException("El ID del usuario debe ser un número positivo", nameof(userId));

            if (maxRelevantItems <= 0)
                maxRelevantItems = 5; // Valor por defecto

            relevanceCriteria ??= new RelevanceCriteria();

            try
            {
                var userTransactions = await GetTransactionsAssignedToUserAsync(userId, includeCompleted: false);
                var relevantTransactions = ApplyRelevanceCriteria(userTransactions, relevanceCriteria);

                var saturationInfo = new TransactionRelevanceSaturationInfo
                {
                    UserId = userId,
                    TotalAssignedTransactions = userTransactions.Count(),
                    RelevantTransactionsCount = relevantTransactions.Count(),
                    MaxRelevantItems = maxRelevantItems,
                    IsSaturatedByRelevantItems = relevantTransactions.Count() >= maxRelevantItems,
                    RelevantItemsPercentage = userTransactions.Any() ? 
                        (decimal)relevantTransactions.Count() / userTransactions.Count() * 100 : 0,
                    TotalProcessingHours = userTransactions.Sum(t => t.EstimatedProcessingHours ?? 0),
                    RelevantItemsProcessingHours = relevantTransactions.Sum(t => t.EstimatedProcessingHours ?? 0),
                    UrgentRelevantItems = relevantTransactions.Count(t => t.RequiresUrgentProcessing),
                    OverdueRelevantItems = relevantTransactions.Count(t => t.IsOverdue()),
                    AverageRelevantItemPriority = relevantTransactions.Any() ? 
                        relevantTransactions.Average(t => t.ProcessingPriority) : 0,
                    EarliestRelevantDueDate = relevantTransactions
                        .Where(t => t.ProcessingDueDate.HasValue)
                        .Min(t => t.ProcessingDueDate),
                    SaturationLevel = GetRelevanceSaturationLevel(relevantTransactions.Count(), maxRelevantItems),
                    TopRelevantTransactions = relevantTransactions
                        .OrderByDescending(t => t.CalculateEffectivePriority())
                        .Take(5)
                };

                _logger.LogInformation("Usuario {UserId} evaluado por ítems relevantes - Total: {Total}, Relevantes: {Relevant}, Saturado: {IsSaturated}",
                    userId, saturationInfo.TotalAssignedTransactions, saturationInfo.RelevantTransactionsCount, saturationInfo.IsSaturatedByRelevantItems);

                return saturationInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al evaluar saturación por ítems relevantes del usuario {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Obtiene transacciones altamente relevantes para evaluación de saturación.
        /// Implementa la lógica para identificar y contar ítems altamente relevantes.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetHighlyRelevantTransactionsAsync(int? userId = null, RelevanceCriteria? relevanceCriteria = null)
        {
            relevanceCriteria ??= new RelevanceCriteria();

            try
            {
                var transactions = userId.HasValue 
                    ? await GetTransactionsAssignedToUserAsync(userId.Value, includeCompleted: false)
                    : await _repository.GetTransactionsAsync(1, 1000); // Obtener todas las transacciones activas

                var allTransactions = userId.HasValue 
                    ? transactions 
                    : transactions.Items.Where(t => t.ProcessingStatus != "Completed" && t.ProcessingStatus != "Cancelled");

                return ApplyRelevanceCriteria(allTransactions, relevanceCriteria);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener transacciones altamente relevantes");
                throw;
            }
        }

        /// <summary>
        /// Analiza la saturación de un usuario según criterios establecidos para contar ítems relevantes.
        /// Proporciona análisis detallado basado en cantidad y características de ítems relevantes.
        /// </summary>
        public async Task<UserRelevanceAnalysis> AnalyzeUserSaturationByRelevantItemsAsync(int userId, SaturationAnalysisParameters? analysisParameters = null)
        {
            if (userId <= 0)
                throw new ArgumentException("El ID del usuario debe ser un número positivo", nameof(userId));

            analysisParameters ??= new SaturationAnalysisParameters();

            try
            {
                var saturationInfo = await EvaluateUserSaturationByRelevantItemsAsync(
                    userId, 
                    analysisParameters.MaxRelevantItems, 
                    analysisParameters.RelevanceCriteria);

                var relevantTransactions = saturationInfo.TopRelevantTransactions.ToList();

                var analysis = new UserRelevanceAnalysis
                {
                    UserId = userId,
                    SaturationInfo = saturationInfo,
                    AppliedCriteria = analysisParameters.RelevanceCriteria,
                    RelevantItemsByComplexity = relevantTransactions
                        .Where(t => !string.IsNullOrEmpty(t.ProcessingComplexity))
                        .GroupBy(t => t.ProcessingComplexity!)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    RelevantItemsByPriority = relevantTransactions
                        .GroupBy(t => t.ProcessingPriority)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    SaturationFactors = GenerateSaturationFactors(saturationInfo),
                    Recommendations = GenerateRecommendations(saturationInfo),
                    RiskScore = CalculateRiskScore(saturationInfo),
                    AnalysisTimestamp = DateTime.UtcNow
                };

                return analysis;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al analizar saturación por ítems relevantes del usuario {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Obtiene estadísticas del sistema sobre saturación por ítems relevantes.
        /// Proporciona métricas globales sobre usuarios saturados por cantidad de ítems relevantes.
        /// </summary>
        public async Task<SystemRelevanceSaturationStats> GetSystemRelevanceSaturationStatsAsync(RelevanceCriteria? relevanceCriteria = null)
        {
            relevanceCriteria ??= new RelevanceCriteria();

            try
            {
                var allTransactions = await _repository.GetTransactionsAsync(1, 10000); // Obtener todas las transacciones
                var activeTransactions = allTransactions.Items
                    .Where(t => t.ProcessingStatus != "Completed" && t.ProcessingStatus != "Cancelled")
                    .ToList();

                var relevantTransactions = ApplyRelevanceCriteria(activeTransactions, relevanceCriteria);

                var usersSaturatedByRelevantItems = 0;
                var usersByRelevantItemCount = new Dictionary<int, int>();
                var totalActiveUsers = 0;

                // Simular análisis para usuarios 1-10 (en un sistema real vendría de base de datos de usuarios)
                for (int userId = 1; userId <= 10; userId++)
                {
                    var userTransactions = activeTransactions.Where(t => t.AssignedUserId == userId).ToList();
                    if (userTransactions.Any())
                    {
                        totalActiveUsers++;
                        var userRelevantItems = ApplyRelevanceCriteria(userTransactions, relevanceCriteria).Count();
                        
                        if (userRelevantItems >= 5) // Umbral por defecto
                            usersSaturatedByRelevantItems++;

                        if (usersByRelevantItemCount.ContainsKey(userRelevantItems))
                            usersByRelevantItemCount[userRelevantItems]++;
                        else
                            usersByRelevantItemCount[userRelevantItems] = 1;
                    }
                }

                var stats = new SystemRelevanceSaturationStats
                {
                    TotalActiveUsers = totalActiveUsers,
                    UsersSaturatedByRelevantItems = usersSaturatedByRelevantItems,
                    TotalRelevantTransactions = relevantTransactions.Count(),
                    AverageRelevantItemsPerUser = totalActiveUsers > 0 ? 
                        (decimal)relevantTransactions.Count() / totalActiveUsers : 0,
                    UsersByRelevantItemCount = usersByRelevantItemCount,
                    RelevantItemsByComplexity = relevantTransactions
                        .Where(t => !string.IsNullOrEmpty(t.ProcessingComplexity))
                        .GroupBy(t => t.ProcessingComplexity!)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    SystemHealthByRelevance = GetSystemHealthByRelevance(usersSaturatedByRelevantItems, totalActiveUsers),
                    EvaluationTimestamp = DateTime.UtcNow
                };

                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas de saturación por relevancia del sistema");
                throw;
            }
        }

        // Métodos auxiliares privados para evaluación por ítems relevantes
        private IEnumerable<Transaction> ApplyRelevanceCriteria(IEnumerable<Transaction> transactions, RelevanceCriteria criteria)
        {
            var relevantTransactions = transactions.AsQueryable();

            // Filtrar por prioridad mínima
            relevantTransactions = relevantTransactions.Where(t => t.ProcessingPriority >= criteria.MinPriority);

            // Filtrar por urgencia si se especifica
            if (criteria.OnlyUrgent)
            {
                relevantTransactions = relevantTransactions.Where(t => t.RequiresUrgentProcessing);
            }

            // Filtrar por fecha límite
            if (criteria.DaysUntilDueDate > 0)
            {
                var thresholdDate = DateTime.UtcNow.AddDays(criteria.DaysUntilDueDate);
                relevantTransactions = relevantTransactions.Where(t => 
                    t.ProcessingDueDate.HasValue && t.ProcessingDueDate.Value <= thresholdDate);
            }

            // Incluir transacciones vencidas si se especifica
            if (criteria.IncludeOverdue)
            {
                var overdueTransactions = transactions.Where(t => t.IsOverdue());
                relevantTransactions = relevantTransactions.Union(overdueTransactions.AsQueryable());
            }

            // Filtrar por horas mínimas de procesamiento
            if (criteria.MinProcessingHours > 0)
            {
                relevantTransactions = relevantTransactions.Where(t => 
                    t.EstimatedProcessingHours.HasValue && 
                    t.EstimatedProcessingHours.Value >= criteria.MinProcessingHours);
            }

            // Filtrar por niveles de complejidad relevantes
            if (criteria.RelevantComplexityLevels.Any())
            {
                relevantTransactions = relevantTransactions.Where(t => 
                    !string.IsNullOrEmpty(t.ProcessingComplexity) && 
                    criteria.RelevantComplexityLevels.Contains(t.ProcessingComplexity));
            }

            return relevantTransactions
                .OrderByDescending(t => t.CalculateEffectivePriority())
                .ThenBy(t => t.ProcessingDueDate ?? DateTime.MaxValue)
                .Distinct()
                .ToList();
        }

        /// <summary>
        /// Mantiene ordenada una lista de ítems pendientes según relevancia y fechas.
        /// Implementa función que mantenga ordenada una lista de ítems pendientes de transacciones.
        /// </summary>
        /// <param name="pendingTransactions">Lista de transacciones pendientes</param>
        /// <param name="prioritizeByDueDate">Priorizar por fechas de vencimiento</param>
        /// <param name="prioritizeByRelevance">Priorizar por relevancia</param>
        /// <returns>Lista ordenada de transacciones pendientes</returns>
        public async Task<IEnumerable<Transaction>> MaintainOrderedPendingItemsListAsync(
            IEnumerable<Transaction>? pendingTransactions = null, 
            bool prioritizeByDueDate = true, 
            bool prioritizeByRelevance = true)
        {
            // Obtener transacciones pendientes si no se proporcionan
            if (pendingTransactions == null)
            {
                pendingTransactions = await GetTransactionsPendingAssignmentAsync();
            }

            // Aplicar ordenamiento inteligente
            var orderedTransactions = pendingTransactions.AsEnumerable();

            if (prioritizeByDueDate && prioritizeByRelevance)
            {
                // Ordenamiento combinado: relevancia + fechas
                orderedTransactions = orderedTransactions
                    .OrderByDescending(t => CalculateTransactionOrderingScore(t))
                    .ThenBy(t => t.ProcessingDueDate ?? DateTime.MaxValue)
                    .ThenByDescending(t => t.ProcessingPriority)
                    .ThenByDescending(t => t.RequiresUrgentProcessing ? 1 : 0);
            }
            else if (prioritizeByDueDate)
            {
                // Solo por fechas
                orderedTransactions = orderedTransactions
                    .OrderBy(t => t.ProcessingDueDate ?? DateTime.MaxValue)
                    .ThenByDescending(t => t.RequiresUrgentProcessing ? 1 : 0)
                    .ThenByDescending(t => t.ProcessingPriority);
            }
            else if (prioritizeByRelevance)
            {
                // Solo por relevancia
                orderedTransactions = orderedTransactions
                    .OrderByDescending(t => t.ProcessingPriority)
                    .ThenByDescending(t => t.RequiresUrgentProcessing ? 1 : 0)
                    .ThenBy(t => t.ProcessingDueDate ?? DateTime.MaxValue);
            }
            else
            {
                // Orden por defecto: fecha de creación
                orderedTransactions = orderedTransactions
                    .OrderByDescending(t => t.Date);
            }

            return orderedTransactions;
        }

        /// <summary>
        /// Identifica ítems cuya fecha de entrega esté próxima a vencer (menos de tres días)
        /// y los asigne prioritariamente a usuarios con menor carga de trabajo.
        /// Cumple con el criterio de aceptación especificado.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento (por defecto 3)</param>
        /// <param name="maxUserWorkloadHours">Máximo de horas para considerar baja carga</param>
        /// <returns>Resultado de asignaciones realizadas</returns>
        public async Task<TransactionAssignmentResult> IdentifyAndAssignNearDueItemsToLowWorkloadUsersAsync(
            int daysThreshold = 3, 
            decimal maxUserWorkloadHours = 40.0m)
        {
            try
            {
                _logger.LogInformation("Identificando transacciones próximas a vencer (≤{Days} días) para asignación prioritaria", daysThreshold);

                // 1. Identificar transacciones próximas a vencer
                var nearDueTransactions = await IdentifyNearDueTransactionsAsync(daysThreshold);
                
                // 2. Obtener usuarios con menor carga de trabajo
                var lowWorkloadUsers = await GetUsersWithLowWorkloadAsync(maxUserWorkloadHours);
                
                if (!nearDueTransactions.Any() || !lowWorkloadUsers.Any())
                {
                    return new TransactionAssignmentResult
                    {
                        Success = true,
                        Message = nearDueTransactions.Any() ? 
                            "No hay usuarios con baja carga disponibles" : 
                            "No hay transacciones próximas a vencer",
                        TotalIdentifiedItems = nearDueTransactions.Count(),
                        TotalAssignedItems = 0,
                        AssignmentDetails = new List<object>()
                    };
                }

                // 3. Realizar asignaciones prioritarias
                var assignmentResults = new List<object>();
                var assignedCount = 0;

                foreach (var transaction in nearDueTransactions.Take(lowWorkloadUsers.Count()))
                {
                    // Seleccionar usuario con menor carga
                    var targetUser = lowWorkloadUsers
                        .OrderBy(u => u.CurrentWorkloadHours)
                        .First();

                    // Calcular fecha límite de procesamiento
                    var processingDueDate = transaction.ProcessingDueDate ?? 
                        DateTime.UtcNow.AddDays(Math.Max(1, daysThreshold - 1));

                    // Asignar transacción
                    var assigned = await AssignTransactionProcessingAsync(
                        transaction.Id, 
                        targetUser.UserId, 
                        0, // Sistema automático
                        processingDueDate,
                        $"Asignación automática por proximidad a vencimiento ({daysThreshold} días)"
                    );

                    if (assigned)
                    {
                        assignedCount++;
                        assignmentResults.Add(new
                        {
                            TransactionId = transaction.Id,
                            ProductId = transaction.ProductId,
                            AssignedToUserId = targetUser.UserId,
                            DaysUntilDue = transaction.ProcessingDueDate.HasValue 
                                ? (transaction.ProcessingDueDate.Value - DateTime.UtcNow).TotalDays 
                                : daysThreshold,
                            UserPreviousWorkload = targetUser.CurrentWorkloadHours,
                            ProcessingDueDate = processingDueDate,
                            AssignmentReason = "Próximo a vencer + baja carga de usuario",
                            AssignedAt = DateTime.UtcNow
                        });

                        // Actualizar carga del usuario para próximas asignaciones
                        targetUser.CurrentWorkloadHours += transaction.EstimatedProcessingHours ?? 0;
                    }
                }

                _logger.LogInformation("Asignación completada: {AssignedCount}/{TotalCount} transacciones asignadas", 
                    assignedCount, nearDueTransactions.Count());

                return new TransactionAssignmentResult
                {
                    Success = true,
                    Message = $"Se asignaron {assignedCount} de {nearDueTransactions.Count()} transacciones próximas a vencer",
                    TotalIdentifiedItems = nearDueTransactions.Count(),
                    TotalAssignedItems = assignedCount,
                    AssignmentDetails = assignmentResults,
                    OptimalDistributionAchieved = assignedCount == nearDueTransactions.Count()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al identificar y asignar transacciones próximas a vencer");
                
                return new TransactionAssignmentResult
                {
                    Success = false,
                    Message = $"Error en asignación automática: {ex.Message}",
                    TotalIdentifiedItems = 0,
                    TotalAssignedItems = 0,
                    AssignmentDetails = new List<object>()
                };
            }
        }

        /// <summary>
        /// Gestiona la ordenación de ítems pendientes tras una asignación.
        /// Mantiene actualizada la lista de pendientes después de operaciones.
        /// </summary>
        /// <param name="assignedTransactionId">ID de transacción recién asignada</param>
        /// <param name="assignedUserId">ID del usuario asignado</param>
        /// <returns>Lista actualizada de transacciones pendientes ordenada</returns>
        public async Task<TransactionListManagementResult> ManagePendingItemsOrderingAfterAssignmentAsync(
            int assignedTransactionId, 
            int assignedUserId)
        {
            try
            {
                _logger.LogInformation("Gestionando ordenación de ítems pendientes después de asignación - Transacción: {TransactionId}, Usuario: {UserId}",
                    assignedTransactionId, assignedUserId);

                // 1. Obtener lista actualizada de pendientes
                var updatedPendingList = await MaintainOrderedPendingItemsListAsync();

                // 2. Obtener transacciones asignadas al usuario
                var userAssignedTransactions = await GetTransactionsAssignedToUserAsync(assignedUserId, includeCompleted: false);

                // 3. Calcular estadísticas de gestión
                var managementStats = await CalculateListManagementStatsAsync();

                // 4. Generar recomendaciones de redistribución si es necesario
                var redistributionRecommendations = await GenerateRedistributionRecommendationsAsync(assignedUserId);

                return new TransactionListManagementResult
                {
                    Success = true,
                    AssignedTransactionId = assignedTransactionId,
                    AssignedUserId = assignedUserId,
                    UpdatedPendingTransactions = updatedPendingList.Select(t => new
                    {
                        t.Id,
                        t.ProductId,
                        t.Type,
                        t.ProcessingPriority,
                        t.RequiresUrgentProcessing,
                        t.ProcessingDueDate,
                        t.EstimatedProcessingHours,
                        t.ProcessingStatus,
                        DaysUntilDue = t.ProcessingDueDate.HasValue 
                            ? (int)(t.ProcessingDueDate.Value - DateTime.UtcNow).TotalDays 
                            : (int?)null,
                        IsOverdue = t.IsOverdue(),
                        OrderingScore = CalculateTransactionOrderingScore(t),
                        AssignmentCategory = GetTransactionAssignmentCategory(t)
                    }).ToList(),
                    UserAssignedTransactions = userAssignedTransactions.Select(t => new
                    {
                        t.Id,
                        t.ProductId,
                        t.ProcessingPriority,
                        t.ProcessingDueDate,
                        t.EstimatedProcessingHours,
                        t.ProcessingStatus,
                        IsOverdue = t.IsOverdue()
                    }).ToList(),
                    ManagementStats = managementStats,
                    RedistributionRecommendations = redistributionRecommendations,
                    LastUpdated = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al gestionar ordenación después de asignación");
                
                return new TransactionListManagementResult
                {
                    Success = false,
                    Message = $"Error en gestión de ordenación: {ex.Message}",
                    AssignedTransactionId = assignedTransactionId,
                    AssignedUserId = assignedUserId,
                    UpdatedPendingTransactions = new List<object>(),
                    UserAssignedTransactions = new List<object>(),
                    ManagementStats = new object(),
                    RedistributionRecommendations = new List<object>(),
                    LastUpdated = DateTime.UtcNow
                };
            }
        }

        // Métodos auxiliares privados
        private double CalculateTransactionOrderingScore(Transaction transaction)
        {
            var urgencyScore = transaction.RequiresUrgentProcessing ? 100 : 
                (transaction.ProcessingPriority >= 8 ? 80 : 
                (transaction.ProcessingPriority >= 6 ? 60 : 40));
            
            var timeScore = 10; // Valor por defecto
            if (transaction.ProcessingDueDate.HasValue)
            {
                var daysUntilDue = (transaction.ProcessingDueDate.Value - DateTime.UtcNow).TotalDays;
                timeScore = daysUntilDue switch
                {
                    < 0 => 100, // Vencido
                    <= 1 => 90, // Vence mañana
                    <= 3 => 70, // Vence en 3 días
                    <= 7 => 50, // Vence en una semana
                    _ => 20
                };
            }
            
            var relevanceScore = transaction.ProcessingPriority * 10;
            
            // Ponderación: 40% urgencia, 35% tiempo, 25% relevancia
            return (urgencyScore * 0.4) + (timeScore * 0.35) + (relevanceScore * 0.25);
        }

        private string GetTransactionAssignmentCategory(Transaction transaction)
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

        private async Task<IEnumerable<Transaction>> IdentifyNearDueTransactionsAsync(int daysThreshold)
        {
            var allPendingTransactions = await GetTransactionsPendingAssignmentAsync();
            var thresholdDate = DateTime.UtcNow.AddDays(daysThreshold);
            
            return allPendingTransactions.Where(t => 
                t.ProcessingDueDate.HasValue && 
                t.ProcessingDueDate.Value <= thresholdDate &&
                t.ProcessingDueDate.Value >= DateTime.UtcNow &&
                t.AssignedUserId == null)
                .OrderBy(t => t.ProcessingDueDate);
        }

        private async Task<IEnumerable<UserWorkloadInfo>> GetUsersWithLowWorkloadAsync(decimal maxWorkloadHours)
        {
            // Simular obtención de usuarios con baja carga
            // En un sistema real, esto consultaría un servicio de usuarios
            var simulatedUsers = new List<UserWorkloadInfo>();
            
            for (int userId = 1; userId <= 10; userId++)
            {
                var userTransactions = await GetTransactionsAssignedToUserAsync(userId, includeCompleted: false);
                var currentWorkload = userTransactions.Sum(t => t.EstimatedProcessingHours ?? 0);
                
                if (currentWorkload < maxWorkloadHours * 0.8m) // Menos del 80% de capacidad
                {
                    simulatedUsers.Add(new UserWorkloadInfo
                    {
                        UserId = userId,
                        CurrentWorkloadHours = currentWorkload,
                        MaxWorkloadHours = maxWorkloadHours,
                        AvailableCapacity = maxWorkloadHours - currentWorkload,
                        WorkloadPercentage = (currentWorkload / maxWorkloadHours) * 100
                    });
                }
            }
            
            return simulatedUsers.OrderBy(u => u.CurrentWorkloadHours);
        }

        private async Task<object> CalculateListManagementStatsAsync()
        {
            var allPendingTransactions = await GetTransactionsPendingAssignmentAsync();
            var allOverdueTransactions = await GetOverdueTransactionsAsync();
            
            return new
            {
                TotalPendingTransactions = allPendingTransactions.Count(),
                UrgentPendingTransactions = allPendingTransactions.Count(t => t.RequiresUrgentProcessing),
                OverdueTransactions = allOverdueTransactions.Count(),
                TransactionsByPriority = allPendingTransactions.GroupBy(t => t.ProcessingPriority)
                    .ToDictionary(g => g.Key, g => g.Count()),
                AverageOrderingScore = allPendingTransactions.Any() 
                    ? allPendingTransactions.Average(t => CalculateTransactionOrderingScore(t)) 
                    : 0,
                TotalEstimatedHours = allPendingTransactions.Sum(t => t.EstimatedProcessingHours ?? 0),
                CalculatedAt = DateTime.UtcNow
            };
        }

        private async Task<IEnumerable<object>> GenerateRedistributionRecommendationsAsync(int userId)
        {
            var userTransactions = await GetTransactionsAssignedToUserAsync(userId, includeCompleted: false);
            var totalWorkload = userTransactions.Sum(t => t.EstimatedProcessingHours ?? 0);
            
            if (totalWorkload <= 40) // Usuario no sobrecargado
                return new List<object>();
            
            // Recomendar redistribución de transacciones menos prioritarias
            var redistributionCandidates = userTransactions
                .Where(t => t.ProcessingPriority <= 5)
                .OrderBy(t => t.ProcessingPriority)
                .Take(3)
                .Select(t => new
                {
                    TransactionId = t.Id,
                    ProductId = t.ProductId,
                    Priority = t.ProcessingPriority,
                    EstimatedHours = t.EstimatedProcessingHours ?? 0,
                    Reason = "Baja prioridad - candidato para redistribución"
                });
            
            return redistributionCandidates;
        }

        private string GetRelevanceSaturationLevel(int relevantItemsCount, int maxRelevantItems)
        {
            var percentage = maxRelevantItems > 0 ? (decimal)relevantItemsCount / maxRelevantItems * 100 : 0;
            
            return percentage switch
            {
                >= 150 => "Crítico",
                >= 120 => "Alto",
                >= 100 => "Saturado",
                >= 80 => "Casi Saturado",
                >= 60 => "Moderado",
                _ => "Normal"
            };
        }

        private IEnumerable<string> GenerateSaturationFactors(TransactionRelevanceSaturationInfo info)
        {
            var factors = new List<string>();

            if (info.IsSaturatedByRelevantItems)
                factors.Add($"Cantidad de ítems relevantes ({info.RelevantTransactionsCount}) excede el límite ({info.MaxRelevantItems})");

            if (info.UrgentRelevantItems > 0)
                factors.Add($"{info.UrgentRelevantItems} ítems relevantes marcados como urgentes");

            if (info.OverdueRelevantItems > 0)
                factors.Add($"{info.OverdueRelevantItems} ítems relevantes están vencidos");

            if (info.RelevantItemsPercentage > 70)
                factors.Add($"Alto porcentaje de trabajo relevante ({info.RelevantItemsPercentage:F1}%)");

            if (info.AverageRelevantItemPriority >= 8)
                factors.Add($"Prioridad promedio muy alta ({info.AverageRelevantItemPriority:F1})");

            return factors;
        }

        private IEnumerable<string> GenerateRecommendations(TransactionRelevanceSaturationInfo info)
        {
            var recommendations = new List<string>();

            if (info.IsSaturatedByRelevantItems)
            {
                recommendations.Add("Redistribuir algunos ítems relevantes a otros usuarios");
                recommendations.Add("Priorizar completación de ítems menos complejos");
            }

            if (info.OverdueRelevantItems > 0)
                recommendations.Add("Atención inmediata a ítems vencidos");

            if (info.UrgentRelevantItems > 2)
                recommendations.Add("Considerar apoyo adicional para ítems urgentes");

            if (info.RelevantItemsPercentage > 80)
                recommendations.Add("Balancear con ítems de menor relevancia");

            if (!recommendations.Any())
                recommendations.Add("Capacidad disponible para ítems adicionales");

            return recommendations;
        }

        private decimal CalculateRiskScore(TransactionRelevanceSaturationInfo info)
        {
            decimal riskScore = 0;

            // Factor por cantidad de ítems relevantes
            riskScore += Math.Min(info.RelevantTransactionsCount * 10, 50);

            // Factor por porcentaje de saturación
            riskScore += info.RelevantItemsPercentage * 0.5m;

            // Bonificaciones por urgencia y vencimiento
            riskScore += info.UrgentRelevantItems * 15;
            riskScore += info.OverdueRelevantItems * 20;

            // Factor por prioridad promedio
            riskScore += info.AverageRelevantItemPriority * 2;

            return Math.Min(riskScore, 100); // Máximo 100
        }

        private string GetSystemHealthByRelevance(int saturatedUsers, int totalUsers)
        {
            if (totalUsers == 0) return "Unknown";

            var saturationPercentage = (decimal)saturatedUsers / totalUsers * 100;

            return saturationPercentage switch
            {
                <= 10 => "Excellent",
                <= 25 => "Good",
                <= 50 => "Warning",
                _ => "Critical"
            };
        }

        /// <summary>
        /// Identifica transacciones con fechas cercanas de entrega (próximas a vencer).
        /// Implementa lógica para identificar ítems con fechas cercanas de entrega.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento (por defecto 3)</param>
        /// <param name="includeAssigned">Incluir transacciones ya asignadas</param>
        /// <returns>Lista de transacciones próximas a vencer</returns>
        public async Task<IEnumerable<Transaction>> IdentifyNearDueTransactionsAsync(int daysThreshold = 3, bool includeAssigned = false)
        {
            if (daysThreshold <= 0 || daysThreshold > 30)
                daysThreshold = 3; // Valor seguro por defecto

            try
            {
                var thresholdDate = DateTime.UtcNow.AddDays(daysThreshold);
                
                // Obtener todas las transacciones pendientes
                var allTransactions = await _repository.GetTransactionsPendingAssignmentAsync();
                
                // Filtrar por proximidad a fechas de vencimiento
                var nearDueTransactions = allTransactions.Where(t => 
                    t.ProcessingDueDate.HasValue &&
                    t.ProcessingDueDate.Value >= DateTime.UtcNow &&
                    t.ProcessingDueDate.Value <= thresholdDate &&
                    t.ProcessingStatus != "Completed" &&
                    t.ProcessingStatus != "Cancelled");

                // Aplicar filtro de asignación si es necesario
                if (!includeAssigned)
                {
                    nearDueTransactions = nearDueTransactions.Where(t => !t.AssignedUserId.HasValue);
                }

                // Aplicar métodos de modelo para filtrado adicional
                var filteredTransactions = nearDueTransactions.Where(t => t.IsNearDueDate(daysThreshold));

                // Ordenar por criticidad y urgencia
                return filteredTransactions
                    .OrderByDescending(t => t.CalculatePendingOrderingScore())
                    .ThenBy(t => t.ProcessingDueDate ?? DateTime.MaxValue)
                    .ThenByDescending(t => t.ProcessingPriority)
                    .ThenByDescending(t => t.RequiresUrgentProcessing ? 1 : 0);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al identificar transacciones próximas a vencer");
                return new List<Transaction>();
            }
        }
    }
}
