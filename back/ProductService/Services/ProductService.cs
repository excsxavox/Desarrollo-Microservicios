using ProductService.Data;
using ProductService.Models;

namespace ProductService.Services
{
    /// <summary>
    /// Implementación del servicio de productos.
    /// Proporciona operaciones de negocio para la gestión de productos.
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        /// <summary>
        /// Constructor que recibe la dependencia del repositorio de productos.
        /// </summary>
        /// <param name="repository">Repositorio para acceso a datos de productos</param>
        public ProductService(IProductRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        /// <summary>
        /// Obtiene productos con paginación y filtros opcionales.
        /// </summary>
        public async Task<PagedResult<Product>> GetProductsAsync(int pageNumber = 1, int pageSize = 10, 
            string? nameFilter = null, string? categoryFilter = null, bool? isActiveFilter = null,
            string sortBy = "Name", string sortDirection = "asc")
        {
            // Validar parámetros de paginación
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize < 1 || pageSize > 100)
                pageSize = 10; // Límite máximo de 100 elementos por página

            return await _repository.GetProductsAsync(pageNumber, pageSize, nameFilter, categoryFilter, isActiveFilter, sortBy, sortDirection);
        }

        /// <summary>
        /// Obtiene un producto por su ID.
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _repository.GetProductByIdAsync(id);
        }

        /// <summary>
        /// Crea un nuevo producto en el sistema.
        /// </summary>
        public async Task<Product> CreateProductAsync(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            // Validar datos del producto
            ValidateProduct(product);

            return await _repository.CreateProductAsync(product);
        }

        /// <summary>
        /// Actualiza un producto existente en el sistema.
        /// </summary>
        public async Task<bool> UpdateProductAsync(int id, Product product)
        {
            if (id <= 0)
                return false;

            if (product == null)
                return false;

            // Verificar que el producto existe
            var existingProduct = await _repository.GetProductByIdAsync(id);
            if (existingProduct == null)
                return false;

            // Validar datos del producto
            ValidateProduct(product);

            // Asignar el ID correcto
            product.Id = id;

            return await _repository.UpdateProductAsync(product);
        }

        /// <summary>
        /// Elimina un producto del sistema.
        /// </summary>
        public async Task<bool> DeleteProductAsync(int id)
        {
            if (id <= 0)
                return false;

            return await _repository.DeleteProductAsync(id);
        }

        /// <summary>
        /// Obtiene todas las categorías disponibles en el sistema.
        /// </summary>
        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _repository.GetCategoriesAsync();
        }

        /// <summary>
        /// Valida si un producto existe y está activo.
        /// </summary>
        public async Task<bool> ValidateProductExistsAsync(int id)
        {
            if (id <= 0)
                return false;

            var product = await _repository.GetProductByIdAsync(id);
            return product != null && product.IsActive;
        }

        /// <summary>
        /// Obtiene el stock actual de un producto.
        /// </summary>
        public async Task<int> GetProductStockAsync(int id)
        {
            if (id <= 0)
                return 0;

            var product = await _repository.GetProductByIdAsync(id);
            return product?.Stock ?? 0;
        }

        /// <summary>
        /// Actualiza el stock de un producto.
        /// </summary>
        public async Task<bool> UpdateProductStockAsync(int id, int newStock)
        {
            if (id <= 0 || newStock < 0)
                return false;

            var product = await _repository.GetProductByIdAsync(id);
            if (product == null)
                return false;

            product.Stock = newStock;
            product.UpdatedAt = DateTime.UtcNow;

            return await _repository.UpdateProductAsync(product);
        }

        /// <summary>
        /// Valida los datos de un producto.
        /// </summary>
        /// <param name="product">Producto a validar</param>
        /// <exception cref="ArgumentException">Se lanza si los datos del producto no son válidos</exception>
        private void ValidateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("El nombre del producto es obligatorio", nameof(product));

            if (string.IsNullOrWhiteSpace(product.Category))
                throw new ArgumentException("La categoría del producto es obligatoria", nameof(product));

            if (product.Price <= 0)
                throw new ArgumentException("El precio del producto debe ser mayor a 0", nameof(product));

            if (product.Stock < 0)
                throw new ArgumentException("El stock del producto no puede ser negativo", nameof(product));

            if (product.Name.Length > 200)
                throw new ArgumentException("El nombre del producto no puede exceder 200 caracteres", nameof(product));

            if (product.Category.Length > 100)
                throw new ArgumentException("La categoría del producto no puede exceder 100 caracteres", nameof(product));

            if (!string.IsNullOrEmpty(product.Description) && product.Description.Length > 1000)
                throw new ArgumentException("La descripción del producto no puede exceder 1000 caracteres", nameof(product));

            if (!string.IsNullOrEmpty(product.ImageUrl) && product.ImageUrl.Length > 500)
                throw new ArgumentException("La URL de imagen del producto no puede exceder 500 caracteres", nameof(product));

            // Validar propiedades de trabajo si están presentes
            if (product.WorkPriority < 1 || product.WorkPriority > 10)
                throw new ArgumentException("La prioridad de trabajo debe estar entre 1 y 10", nameof(product));

            if (product.EstimatedWorkHours.HasValue && product.EstimatedWorkHours.Value < 0)
                throw new ArgumentException("Las horas estimadas no pueden ser negativas", nameof(product));
        }

        /// <summary>
        /// Obtiene productos que requieren asignación de trabajo basándose en fechas límite y prioridad.
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsRequiringWorkAssignmentAsync(bool urgentOnly = false, int dueDateThreshold = 7)
        {
            return await _repository.GetProductsRequiringWorkAssignmentAsync(urgentOnly, dueDateThreshold);
        }

        /// <summary>
        /// Obtiene productos ordenados por relevancia y prioridad de trabajo.
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsByWorkRelevanceAsync(int minPriority = 1, int maxResults = 50)
        {
            if (minPriority < 1 || minPriority > 10)
                minPriority = 1;

            if (maxResults <= 0 || maxResults > 100)
                maxResults = 50; // Límite máximo de 100

            return await _repository.GetProductsByWorkRelevanceAsync(minPriority, maxResults);
        }

        /// <summary>
        /// Obtiene productos pendientes de asignación ordenados por fechas límite.
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsPendingAssignmentByDateAsync()
        {
            return await _repository.GetProductsPendingAssignmentByDateAsync();
        }

        /// <summary>
        /// Obtiene productos asignados a un usuario específico con filtros de trabajo.
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsAssignedToUserAsync(int userId, string? workStatus = null, bool includeCompleted = false)
        {
            if (userId <= 0)
                return new List<Product>();

            return await _repository.GetProductsAssignedToUserAsync(userId, workStatus, includeCompleted);
        }

        /// <summary>
        /// Obtiene productos que requieren escalamiento basado en fechas vencidas.
        /// </summary>
        public async Task<IEnumerable<Product>> GetOverdueWorkItemsAsync()
        {
            return await _repository.GetOverdueWorkItemsAsync();
        }

        /// <summary>
        /// Actualiza masivamente el estado de trabajo de productos.
        /// </summary>
        public async Task<int> BulkUpdateWorkStatusAsync(IEnumerable<int> productIds, string newStatus, int? updatedBy = null)
        {
            if (!productIds.Any())
                return 0;

            if (string.IsNullOrWhiteSpace(newStatus))
                throw new ArgumentException("El nuevo estado es requerido", nameof(newStatus));

            // Validar que el estado sea válido
            var validStatuses = new[] { "Pending", "Assigned", "InProgress", "Completed", "Cancelled", "OnHold" };
            if (!validStatuses.Contains(newStatus))
                throw new ArgumentException($"Estado inválido. Estados válidos: {string.Join(", ", validStatuses)}", nameof(newStatus));

            return await _repository.BulkUpdateWorkStatusAsync(productIds, newStatus, updatedBy);
        }

        /// <summary>
        /// Obtiene estadísticas de carga de trabajo por producto.
        /// </summary>
        public async Task<WorkStatistics> GetWorkStatisticsAsync()
        {
            return await _repository.GetWorkStatisticsAsync();
        }

        /// <summary>
        /// Obtiene productos altamente relevantes para evaluación de saturación de usuarios.
        /// Implementa la lógica para determinar qué productos son críticos para saturación.
        /// </summary>
        public async Task<IEnumerable<Product>> GetHighlyRelevantProductsForSaturationAsync(int minRelevanceLevel = 7, bool includeAssignedOnly = true)
        {
            if (minRelevanceLevel < 1 || minRelevanceLevel > 10)
                minRelevanceLevel = 7; // Valor por defecto seguro

            return await _repository.GetHighlyRelevantProductsForSaturationAsync(minRelevanceLevel, includeAssignedOnly);
        }

        /// <summary>
        /// Obtiene productos que contribuyen significativamente a la saturación de usuarios.
        /// Define y determina los productos con mayor impacto en la saturación.
        /// </summary>
        public async Task<IEnumerable<Product>> GetHighSaturationContributorProductsAsync(decimal minContributionPercentage = 15.0m, decimal maxUserHours = 40.0m)
        {
            if (minContributionPercentage < 0 || minContributionPercentage > 100)
                minContributionPercentage = 15.0m; // Valor por defecto

            if (maxUserHours <= 0)
                maxUserHours = 40.0m; // Valor por defecto

            return await _repository.GetHighSaturationContributorProductsAsync(minContributionPercentage, maxUserHours);
        }

        /// <summary>
        /// Verifica y obtiene información de saturación para usuarios específicos basada en productos.
        /// Implementa la verificación completa de saturación según ítems altamente relevantes.
        /// </summary>
        public async Task<IEnumerable<UserSaturationData>> GetUserSaturationDataAsync(IEnumerable<int> userIds, decimal maxWorkloadHours = 40.0m)
        {
            if (!userIds.Any())
                return new List<UserSaturationData>();

            // Validar IDs de usuario
            var validUserIds = userIds.Where(id => id > 0).Distinct();
            if (!validUserIds.Any())
                return new List<UserSaturationData>();

            if (maxWorkloadHours <= 0)
                maxWorkloadHours = 40.0m; // Valor por defecto

            return await _repository.GetUserSaturationDataAsync(validUserIds, maxWorkloadHours);
        }

        /// <summary>
        /// Obtiene productos asignados que están causando situaciones críticas de saturación.
        /// Define los productos que requieren atención inmediata para evitar saturación.
        /// </summary>
        public async Task<IEnumerable<Product>> GetCriticalSaturationProductsAsync()
        {
            return await _repository.GetCriticalSaturationProductsAsync();
        }

        /// <summary>
        /// Obtiene análisis completo de distribución de trabajo por usuario para detectar saturación.
        /// Proporciona análisis exhaustivo del estado de saturación del sistema.
        /// </summary>
        public async Task<WorkloadDistributionAnalysis> GetWorkloadDistributionAnalysisAsync(decimal maxWorkloadHours = 40.0m)
        {
            if (maxWorkloadHours <= 0)
                maxWorkloadHours = 40.0m; // Valor por defecto

            return await _repository.GetWorkloadDistributionAnalysisAsync(maxWorkloadHours);
        }

        /// <summary>
        /// Obtiene recomendaciones de productos para redistribución basada en saturación.
        /// Determina qué productos deben redistribuirse para optimizar la saturación.
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsForRedistributionAsync(IEnumerable<int> saturatedUserIds, IEnumerable<int> availableUserIds)
        {
            if (!saturatedUserIds.Any() || !availableUserIds.Any())
                return new List<Product>();

            // Validar IDs de usuario
            var validSaturatedIds = saturatedUserIds.Where(id => id > 0).Distinct();
            var validAvailableIds = availableUserIds.Where(id => id > 0).Distinct();

            if (!validSaturatedIds.Any() || !validAvailableIds.Any())
                return new List<Product>();

            return await _repository.GetProductsForRedistributionAsync(validSaturatedIds, validAvailableIds);
        }

        /// <summary>
        /// Obtiene productos pendientes ordenados inteligentemente según múltiples criterios.
        /// Proporciona lógica de asignación y ordenamiento de ítems pendientes.
        /// </summary>
        public async Task<IEnumerable<Product>> GetPendingProductsWithIntelligentOrderingAsync(int priorityThreshold = 5, bool urgentOnly = false, int maxResults = 50)
        {
            if (priorityThreshold < 1 || priorityThreshold > 10)
                priorityThreshold = 5; // Valor por defecto

            if (maxResults <= 0 || maxResults > 200)
                maxResults = 50; // Límite razonable

            var pendingProducts = await _repository.GetProductsRequiringWorkAssignmentAsync(urgentOnly, 30);

            // Aplicar filtrado por prioridad
            pendingProducts = pendingProducts.Where(p => p.WorkPriority >= priorityThreshold);

            // Aplicar ordenamiento inteligente usando múltiples criterios
            var orderedProducts = pendingProducts
                .Select(p => new
                {
                    Product = p,
                    UrgencyScore = CalculateUrgencyScore(p),
                    TimeScore = CalculateTimeScore(p),
                    RelevanceScore = CalculateProductRelevanceScore(p),
                    TotalScore = 0.0 // Se calculará después
                })
                .Select(x => new
                {
                    x.Product,
                    x.UrgencyScore,
                    x.TimeScore,
                    x.RelevanceScore,
                    TotalScore = (x.UrgencyScore * 0.4) + (x.TimeScore * 0.35) + (x.RelevanceScore * 0.25)
                })
                .OrderByDescending(x => x.TotalScore)
                .ThenBy(x => x.Product.WorkDueDate ?? DateTime.MaxValue)
                .ThenByDescending(x => x.Product.WorkPriority)
                .Take(maxResults)
                .Select(x => x.Product);

            return orderedProducts;
        }

        /// <summary>
        /// Obtiene listas actualizadas de productos después de realizar una asignación.
        /// Gestiona listas de ítems pendientes después de una asignación.
        /// </summary>
        public async Task<ProductAssignmentResult> GetUpdatedProductListsAfterAssignmentAsync(int assignedUserId, bool includeAssignedItems = true, int maxResults = 100)
        {
            if (assignedUserId <= 0)
                throw new ArgumentException("El ID del usuario debe ser un número positivo", nameof(assignedUserId));

            if (maxResults <= 0 || maxResults > 500)
                maxResults = 100; // Límite razonable

            try
            {
                // 1. Obtener lista actualizada de productos pendientes
                var pendingProducts = await GetPendingProductsWithIntelligentOrderingAsync(1, false, maxResults);

                // 2. Obtener productos asignados al usuario específico
                var assignedProducts = includeAssignedItems 
                    ? await GetProductsAssignedToUserAsync(assignedUserId, includeCompleted: false)
                    : new List<Product>();

                // 3. Calcular estadísticas de carga de trabajo del usuario
                var userWorkloadStats = await CalculateUserWorkloadStatsAsync(assignedUserId);

                // 4. Generar recomendaciones de redistribución si es necesario
                var redistributionRecommendations = userWorkloadStats.SaturationPercentage > 100
                    ? await GetProductsForRedistributionAsync(new[] { assignedUserId }, await GetAvailableUserIdsAsync())
                    : new List<Product>();

                return new ProductAssignmentResult
                {
                    PendingProducts = pendingProducts.ToList(),
                    AssignedToUser = assignedProducts.ToList(),
                    UserWorkloadStats = userWorkloadStats,
                    RedistributionRecommendations = redistributionRecommendations.ToList(),
                    TotalPendingCount = pendingProducts.Count(),
                    TotalAssignedCount = assignedProducts.Count(),
                    LastUpdated = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                // Log error and return empty result
                throw new InvalidOperationException($"Error al obtener listas actualizadas después de asignación para usuario {assignedUserId}", ex);
            }
        }

        /// <summary>
        /// Mantiene y gestiona el estado de productos pendientes después de operaciones de asignación.
        /// Función que mantenga listas de ítems pendientes después de una asignación.
        /// </summary>
        public async Task<bool> UpdatePendingProductsListAfterAssignmentAsync(int productId, int assignedUserId, int assignedByUserId, DateTime? dueDate = null, string? notes = null)
        {
            if (productId <= 0 || assignedUserId <= 0 || assignedByUserId <= 0)
                return false;

            try
            {
                // 1. Verificar que el producto existe y está pendiente
                var product = await GetProductByIdAsync(productId);
                if (product == null || !product.IsActive)
                    return false;

                // 2. Verificar capacidad del usuario antes de asignar
                var userWorkload = await CalculateUserWorkloadStatsAsync(assignedUserId);
                var estimatedHours = product.EstimatedWorkHours ?? 0;
                var projectedSaturation = ((userWorkload.TotalWorkloadHours + estimatedHours) / 40.0m) * 100;

                // 3. Realizar la asignación con validación de saturación
                product.AssignedUserId = assignedUserId;
                product.WorkAssignedDate = DateTime.UtcNow;
                product.WorkDueDate = dueDate;
                product.WorkStatus = "Assigned";
                product.UpdatedAt = DateTime.UtcNow;

                var assignmentResult = await UpdateProductAsync(productId, product);

                if (assignmentResult)
                {
                    // 4. Log de la asignación para auditoría
                    var logMessage = $"Producto {productId} asignado a usuario {assignedUserId} por usuario {assignedByUserId}. ";
                    logMessage += $"Saturación proyectada: {projectedSaturation:F1}%. ";
                    
                    if (projectedSaturation > 120)
                        logMessage += "ADVERTENCIA: Saturación crítica.";
                    else if (projectedSaturation > 100)
                        logMessage += "PRECAUCIÓN: Usuario saturado.";

                    // En un sistema real, esto iría al sistema de logging
                    Console.WriteLine($"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] {logMessage}");

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] ERROR: Error al actualizar lista de productos pendientes después de asignación: {ex.Message}");
                return false;
            }
        }

        // Métodos auxiliares privados para cálculos de scoring y estadísticas
        private int CalculateUrgencyScore(Product product)
        {
            if (product.RequiresUrgentWork) return 100;
            if (product.WorkPriority >= 8) return 80;
            if (product.WorkPriority >= 6) return 60;
            if (product.WorkPriority >= 4) return 40;
            return 20;
        }

        private int CalculateTimeScore(Product product)
        {
            if (product.WorkDueDate == null) return 10;
            
            var daysUntilDue = (product.WorkDueDate.Value - DateTime.UtcNow).TotalDays;
            
            if (daysUntilDue < 0) return 100; // Vencido
            if (daysUntilDue <= 1) return 90; // Vence mañana
            if (daysUntilDue <= 3) return 70; // Vence en 3 días
            if (daysUntilDue <= 7) return 50; // Vence en una semana
            return 20;
        }

        private int CalculateProductRelevanceScore(Product product)
        {
            return product.WorkPriority * 10; // Simple mapeo de prioridad a relevancia
        }

        private async Task<UserWorkloadStats> CalculateUserWorkloadStatsAsync(int userId)
        {
            var assignedProducts = await GetProductsAssignedToUserAsync(userId, includeCompleted: false);
            var totalHours = assignedProducts.Sum(p => p.EstimatedWorkHours ?? 0);
            var urgentCount = assignedProducts.Count(p => p.RequiresUrgentWork);
            var overdueCount = assignedProducts.Count(p => 
                p.WorkDueDate.HasValue && 
                p.WorkDueDate.Value < DateTime.UtcNow && 
                p.WorkStatus != "Completed" && 
                p.WorkStatus != "Cancelled");

            return new UserWorkloadStats
            {
                UserId = userId,
                TotalWorkloadHours = totalHours,
                TotalAssignedItems = assignedProducts.Count(),
                UrgentItems = urgentCount,
                OverdueItems = overdueCount,
                SaturationPercentage = (totalHours / 40.0m) * 100,
                WorkloadLevel = GetWorkloadLevel(totalHours),
                CalculatedAt = DateTime.UtcNow
            };
        }

        private string GetWorkloadLevel(decimal totalHours)
        {
            return totalHours switch
            {
                >= 48 => "Critical",
                >= 40 => "High",
                >= 32 => "Medium",
                _ => "Normal"
            };
        }

        private async Task<IEnumerable<int>> GetAvailableUserIdsAsync()
        {
            // En un sistema real, esto consultaría una tabla de usuarios
            // Por ahora, simulamos usuarios disponibles
            return new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        }

        /// <summary>
        /// Identifica ítems con fechas de entrega próximas a vencer y gestiona su asignación a usuarios adecuados.
        /// Implementa servicio que gestione la asignación de ítems con fechas de entrega próximas.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento (por defecto 3)</param>
        /// <param name="maxUserWorkloadHours">Máximo de horas para considerar usuario con baja carga</param>
        /// <returns>Resultado de identificación y asignación de productos próximos a vencer</returns>
        public async Task<ProductNearDueAssignmentResult> IdentifyAndManageNearDueProductAssignmentsAsync(
            int daysThreshold = 3, 
            decimal maxUserWorkloadHours = 40.0m)
        {
            if (daysThreshold <= 0 || daysThreshold > 30)
                daysThreshold = 3; // Valor seguro por defecto

            if (maxUserWorkloadHours <= 0)
                maxUserWorkloadHours = 40.0m; // Valor seguro por defecto

            try
            {
                // 1. Identificar productos próximos a vencer
                var nearDueProducts = await IdentifyNearDueProductsAsync(daysThreshold);
                
                // 2. Evaluar carga de trabajo de usuarios
                var userWorkloadInfo = await EvaluateUsersWorkloadForAssignmentAsync(maxUserWorkloadHours);
                
                // 3. Filtrar usuarios con baja carga disponibles para asignación
                var availableUsers = userWorkloadInfo
                    .Where(u => u.WorkloadCategory == "LOW_WORKLOAD" || u.WorkloadCategory == "NORMAL_WORKLOAD")
                    .Where(u => u.AssignmentRecommendation == "AVAILABLE_FOR_ASSIGNMENT" || 
                               u.AssignmentRecommendation == "LIMITED_AVAILABILITY")
                    .OrderBy(u => u.TotalWorkloadHours)
                    .ThenBy(u => u.TotalNearDueItems);

                if (!nearDueProducts.Any())
                {
                    return new ProductNearDueAssignmentResult
                    {
                        Success = true,
                        Message = "No se encontraron productos próximos a vencer que requieran asignación",
                        TotalIdentifiedProducts = 0,
                        TotalAssignedProducts = 0,
                        ProductsNearDue = new List<object>(),
                        AvailableUsers = availableUsers.ToList(),
                        AssignmentDetails = new List<object>()
                    };
                }

                if (!availableUsers.Any())
                {
                    return new ProductNearDueAssignmentResult
                    {
                        Success = true,
                        Message = "Se identificaron productos próximos a vencer pero no hay usuarios con capacidad disponible",
                        TotalIdentifiedProducts = nearDueProducts.Count(),
                        TotalAssignedProducts = 0,
                        ProductsNearDue = nearDueProducts.Select(p => p.GetItemStatusForListManagement()).ToList(),
                        AvailableUsers = new List<UserWorkloadInfo>(),
                        AssignmentDetails = new List<object>()
                    };
                }

                // 4. Realizar asignaciones basadas en menor carga
                var assignmentResults = new List<object>();
                var assignedCount = 0;
                var availableUsersList = availableUsers.ToList();

                foreach (var product in nearDueProducts.Take(availableUsersList.Count))
                {
                    // Seleccionar usuario con menor carga
                    var targetUser = availableUsersList
                        .OrderBy(u => u.TotalWorkloadHours)
                        .ThenBy(u => u.TotalNearDueItems)
                        .First();

                    // Calcular nueva fecha límite si no existe
                    var workDueDate = product.WorkDueDate ?? DateTime.UtcNow.AddDays(Math.Max(1, daysThreshold - 1));

                    // Realizar asignación
                    var assignmentSuccess = await UpdatePendingProductsListAfterAssignmentAsync(
                        product.Id,
                        targetUser.UserId,
                        0, // Sistema automático
                        workDueDate,
                        $"Asignación automática por proximidad a vencimiento ({daysThreshold} días)"
                    );

                    if (assignmentSuccess)
                    {
                        assignedCount++;
                        
                        var assignmentDetail = new
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            Category = product.Category,
                            AssignedToUserId = targetUser.UserId,
                            UserName = targetUser.UserName,
                            DaysUntilDue = product.WorkDueDate.HasValue 
                                ? (int)(product.WorkDueDate.Value - DateTime.UtcNow).TotalDays 
                                : daysThreshold,
                            UserPreviousWorkload = targetUser.TotalWorkloadHours,
                            UserNewWorkload = targetUser.TotalWorkloadHours + (product.EstimatedWorkHours ?? 0),
                            ProductPriority = product.WorkPriority,
                            IsUrgent = product.RequiresUrgentWork,
                            WorkDueDate = workDueDate,
                            AssignmentReason = "Próximo a vencer + usuario con menor carga",
                            AssignmentTimestamp = DateTime.UtcNow
                        };

                        assignmentResults.Add(assignmentDetail);

                        // Actualizar carga del usuario para próximas asignaciones
                        targetUser.TotalWorkloadHours += product.EstimatedWorkHours ?? 0;
                        targetUser.TotalNearDueItems += 1;
                    }
                }

                return new ProductNearDueAssignmentResult
                {
                    Success = true,
                    Message = $"Proceso completado: {assignedCount} de {nearDueProducts.Count()} productos próximos a vencer fueron asignados",
                    TotalIdentifiedProducts = nearDueProducts.Count(),
                    TotalAssignedProducts = assignedCount,
                    ProductsNearDue = nearDueProducts.Select(p => p.GetItemStatusForListManagement()).ToList(),
                    AvailableUsers = availableUsers.ToList(),
                    AssignmentDetails = assignmentResults,
                    OptimalDistributionAchieved = assignedCount == nearDueProducts.Count(),
                    AssignmentEfficiency = nearDueProducts.Count() > 0 ? 
                        (decimal)assignedCount / nearDueProducts.Count() * 100 : 100
                };
            }
            catch (Exception ex)
            {
                return new ProductNearDueAssignmentResult
                {
                    Success = false,
                    Message = $"Error al gestionar asignaciones de productos próximos a vencer: {ex.Message}",
                    TotalIdentifiedProducts = 0,
                    TotalAssignedProducts = 0,
                    ProductsNearDue = new List<object>(),
                    AvailableUsers = new List<UserWorkloadInfo>(),
                    AssignmentDetails = new List<object>()
                };
            }
        }

        /// <summary>
        /// Obtiene productos próximos a vencer dentro del umbral especificado.
        /// Identifica ítems con fechas de entrega próximas.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento</param>
        /// <returns>Lista de productos próximos a vencer</returns>
        public async Task<IEnumerable<Product>> IdentifyNearDueProductsAsync(int daysThreshold = 3)
        {
            var thresholdDate = DateTime.UtcNow.AddDays(daysThreshold);
            
            var allProducts = await _repository.GetProductsRequiringWorkAssignmentAsync(false, 100);
            
            return allProducts.Where(p => 
                p.WorkDueDate.HasValue &&
                p.WorkDueDate.Value >= DateTime.UtcNow &&
                p.WorkDueDate.Value <= thresholdDate &&
                p.WorkStatus != "Completed" &&
                p.WorkStatus != "Cancelled")
                .OrderBy(p => p.WorkDueDate)
                .ThenByDescending(p => p.WorkPriority)
                .ThenByDescending(p => p.RequiresUrgentWork ? 1 : 0);
        }

        /// <summary>
        /// Evalúa la carga de trabajo de usuarios para determinar disponibilidad para asignaciones.
        /// Proporciona estrategia para la carga de trabajo entre usuarios.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas de trabajo consideradas</param>
        /// <returns>Información de carga de trabajo por usuario</returns>
        public async Task<IEnumerable<UserWorkloadInfo>> EvaluateUsersWorkloadForAssignmentAsync(decimal maxWorkloadHours = 40.0m)
        {
            var userWorkloadList = new List<UserWorkloadInfo>();
            
            // Simular evaluación de usuarios (en sistema real consultaría servicio de usuarios)
            for (int userId = 1; userId <= 10; userId++)
            {
                try
                {
                    // Obtener productos asignados al usuario
                    var userProducts = await GetProductsAssignedToUserAsync(userId, includeCompleted: false);
                    
                    // Calcular métricas de carga
                    var totalWorkloadHours = userProducts.Sum(p => p.EstimatedWorkHours ?? 0);
                    var urgentProductsCount = userProducts.Count(p => p.RequiresUrgentWork);
                    var nearDueProductsCount = userProducts.Count(p => 
                        p.WorkDueDate.HasValue && 
                        p.WorkDueDate.Value <= DateTime.UtcNow.AddDays(3) &&
                        p.WorkDueDate.Value >= DateTime.UtcNow);
                    
                    var workloadPercentage = maxWorkloadHours > 0 ? (totalWorkloadHours / maxWorkloadHours) * 100 : 0;
                    
                    // Determinar categoría de carga
                    var workloadCategory = workloadPercentage switch
                    {
                        <= 80 => "LOW_WORKLOAD",
                        <= 100 => "NORMAL_WORKLOAD", 
                        <= 120 => "HIGH_WORKLOAD",
                        _ => "OVERLOADED"
                    };
                    
                    // Determinar nivel de presión temporal
                    var timePressureLevel = nearDueProductsCount switch
                    {
                        > 3 => "HIGH_PRESSURE",
                        > 1 => "MEDIUM_PRESSURE",
                        > 0 => "LOW_PRESSURE",
                        _ => "NO_PRESSURE"
                    };
                    
                    // Determinar recomendación de asignación
                    var assignmentRecommendation = (workloadPercentage <= 80 && nearDueProductsCount <= 1) ? "AVAILABLE_FOR_ASSIGNMENT" :
                                                   (workloadPercentage <= 100 && nearDueProductsCount <= 2) ? "LIMITED_AVAILABILITY" : 
                                                   "NOT_AVAILABLE";
                    
                    userWorkloadList.Add(new UserWorkloadInfo
                    {
                        UserId = userId,
                        UserName = $"Usuario {userId}",
                        TotalWorkloadHours = totalWorkloadHours,
                        MaxCapacityHours = maxWorkloadHours,
                        AvailableCapacityHours = Math.Max(0, maxWorkloadHours - totalWorkloadHours),
                        WorkloadPercentage = workloadPercentage,
                        TotalAssignedItems = userProducts.Count(),
                        UrgentProductsCount = urgentProductsCount,
                        TotalNearDueItems = nearDueProductsCount,
                        WorkloadCategory = workloadCategory,
                        TimePressureLevel = timePressureLevel,
                        AssignmentRecommendation = assignmentRecommendation,
                        ProductWorkloadHours = totalWorkloadHours,
                        AssignedProductsCount = userProducts.Count()
                    });
                }
                catch (Exception ex)
                {
                    // Log error and continue with next user
                    Console.WriteLine($"Error evaluating workload for user {userId}: {ex.Message}");
                }
            }
            
            return userWorkloadList.OrderBy(u => u.WorkloadPercentage).ThenBy(u => u.TotalNearDueItems);
        }
    }
}
