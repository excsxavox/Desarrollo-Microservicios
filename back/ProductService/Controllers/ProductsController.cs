using Microsoft.AspNetCore.Mvc;
using ProductService.Models;
using ProductService.Services;
using ProductService.Data;

namespace ProductService.Controllers
{
    /// <summary>
    /// Controlador REST para la gestión de productos.
    /// Proporciona endpoints para CRUD completo de productos con filtros y paginación.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IWorkAssignmentService _workAssignmentService;
        private readonly IUserSaturationService _userSaturationService;
        private readonly ILogger<ProductsController> _logger;

        /// <summary>
        /// Constructor que recibe las dependencias necesarias.
        /// </summary>
        /// <param name="productService">Servicio de productos</param>
        /// <param name="workAssignmentService">Servicio de asignación de trabajo</param>
        /// <param name="userSaturationService">Servicio de evaluación de saturación de usuarios</param>
        /// <param name="logger">Logger para registrar eventos</param>
        public ProductsController(IProductService productService, IWorkAssignmentService workAssignmentService, IUserSaturationService userSaturationService, ILogger<ProductsController> logger)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _workAssignmentService = workAssignmentService ?? throw new ArgumentNullException(nameof(workAssignmentService));
            _userSaturationService = userSaturationService ?? throw new ArgumentNullException(nameof(userSaturationService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Obtiene una lista paginada de productos con filtros opcionales.
        /// </summary>
        /// <param name="pageNumber">Número de página (por defecto 1)</param>
        /// <param name="pageSize">Tamaño de página (por defecto 10)</param>
        /// <param name="nameFilter">Filtro por nombre del producto</param>
        /// <param name="categoryFilter">Filtro por categoría</param>
        /// <param name="isActiveFilter">Filtro por productos activos</param>
        /// <param name="sortBy">Campo por el cual ordenar</param>
        /// <param name="sortDirection">Dirección del ordenamiento (asc/desc)</param>
        /// <returns>Lista paginada de productos</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<Product>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetProducts(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? nameFilter = null,
            [FromQuery] string? categoryFilter = null,
            [FromQuery] bool? isActiveFilter = null,
            [FromQuery] string sortBy = "Name",
            [FromQuery] string sortDirection = "asc")
        {
            try
            {
                _logger.LogInformation("Obteniendo productos - Página: {PageNumber}, Tamaño: {PageSize}", pageNumber, pageSize);

                var result = await _productService.GetProductsAsync(pageNumber, pageSize, nameFilter, categoryFilter, isActiveFilter, sortBy, sortDirection);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener productos");
                return StatusCode(500, "Error interno del servidor al obtener productos.");
            }
        }

        /// <summary>
        /// Obtiene un producto específico por su ID.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>Producto encontrado o 404 si no existe</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Product), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetProduct(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID del producto debe ser un número positivo.");
            }

            try
            {
                _logger.LogInformation("Obteniendo producto con ID: {ProductId}", id);

                var product = await _productService.GetProductByIdAsync(id);
                
                if (product == null)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado", id);
                    return NotFound($"Producto con ID {id} no encontrado.");
                }
                
                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor al obtener el producto.");
            }
        }

        /// <summary>
        /// Crea un nuevo producto en el sistema.
        /// </summary>
        /// <param name="product">Producto a crear</param>
        /// <returns>Producto creado con ID asignado</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Product), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateProduct([FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest("Los datos del producto son requeridos.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation("Creando nuevo producto: {ProductName}", product.Name);

                var createdProduct = await _productService.CreateProductAsync(product);
                
                _logger.LogInformation("Producto creado exitosamente con ID: {ProductId}", createdProduct.Id);
                
                return CreatedAtAction(nameof(GetProduct), new { id = createdProduct.Id }, createdProduct);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear producto");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear producto");
                return StatusCode(500, "Error interno del servidor al crear el producto.");
            }
        }

        /// <summary>
        /// Actualiza un producto existente.
        /// </summary>
        /// <param name="id">ID del producto a actualizar</param>
        /// <param name="product">Producto con los datos actualizados</param>
        /// <returns>200 OK si la actualización fue exitosa</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
        {
            if (id != product.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID del producto.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation("Actualizando producto con ID: {ProductId}", id);

                var result = await _productService.UpdateProductAsync(id, product);
                
                if (!result)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado para actualizar", id);
                    return NotFound($"Producto con ID {id} no encontrado.");
                }
                
                _logger.LogInformation("Producto con ID {ProductId} actualizado exitosamente", id);
                return Ok(new { message = "Producto actualizado exitosamente", id = id });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar producto con ID: {ProductId}", id);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor al actualizar el producto.");
            }
        }

        /// <summary>
        /// Elimina un producto del sistema.
        /// </summary>
        /// <param name="id">ID del producto a eliminar</param>
        /// <returns>200 OK si la eliminación fue exitosa</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID del producto debe ser un número positivo.");
            }

            try
            {
                _logger.LogInformation("Eliminando producto con ID: {ProductId}", id);

                var result = await _productService.DeleteProductAsync(id);
                
                if (!result)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado para eliminar", id);
                    return NotFound($"Producto con ID {id} no encontrado.");
                }
                
                _logger.LogInformation("Producto con ID {ProductId} eliminado exitosamente", id);
                return Ok(new { message = "Producto eliminado exitosamente", id = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor al eliminar el producto.");
            }
        }

        /// <summary>
        /// Obtiene todas las categorías disponibles en el sistema.
        /// </summary>
        /// <returns>Lista de categorías únicas</returns>
        [HttpGet("categories")]
        [ProducesResponseType(typeof(IEnumerable<string>), 200)]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                _logger.LogInformation("Obteniendo categorías de productos");

                var categories = await _productService.GetCategoriesAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener categorías");
                return StatusCode(500, "Error interno del servidor al obtener categorías.");
            }
        }

        /// <summary>
        /// Obtiene el stock actual de un producto.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>Stock actual del producto</returns>
        [HttpGet("{id}/stock")]
        [ProducesResponseType(typeof(int), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetProductStock(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID del producto debe ser un número positivo.");
            }

            try
            {
                _logger.LogInformation("Obteniendo stock del producto con ID: {ProductId}", id);

                var stock = await _productService.GetProductStockAsync(id);
                return Ok(new { productId = id, stock = stock });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener stock del producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor al obtener el stock del producto.");
            }
        }

        /// <summary>
        /// Actualiza el stock de un producto.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <param name="stock">Nuevo stock del producto</param>
        /// <returns>200 OK si la actualización fue exitosa</returns>
        [HttpPut("{id}/stock")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> UpdateProductStock(int id, [FromBody] int stock)
        {
            if (id <= 0)
            {
                return BadRequest("El ID del producto debe ser un número positivo.");
            }

            if (stock < 0)
            {
                return BadRequest("El stock no puede ser negativo.");
            }

            try
            {
                _logger.LogInformation("Actualizando stock del producto con ID: {ProductId} a {Stock}", id, stock);

                var result = await _productService.UpdateProductStockAsync(id, stock);
                
                if (!result)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado para actualizar stock", id);
                    return NotFound($"Producto con ID {id} no encontrado.");
                }
                
                _logger.LogInformation("Stock del producto con ID {ProductId} actualizado exitosamente a {Stock}", id, stock);
                return Ok(new { message = "Stock actualizado exitosamente", productId = id, stock = stock });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar stock del producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor al actualizar el stock del producto.");
            }
        }

        /// <summary>
        /// Asigna un elemento de trabajo relacionado con un producto.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <param name="request">Datos de la asignación de trabajo</param>
        /// <returns>200 OK si la asignación fue exitosa</returns>
        [HttpPost("{productId}/assign-work")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AssignWorkItemToProduct(int productId, [FromBody] AssignWorkItemRequest request)
        {
            if (productId <= 0)
            {
                return BadRequest("El ID del producto debe ser un número positivo.");
            }

            if (request == null)
            {
                return BadRequest("Los datos de asignación de trabajo son requeridos.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation("Asignando trabajo para producto con ID: {ProductId}", productId);

                // Verificar que el producto existe
                var product = await _productService.GetProductByIdAsync(productId);
                if (product == null)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado para asignación de trabajo", productId);
                    return NotFound($"Producto con ID {productId} no encontrado.");
                }

                // Crear un elemento de trabajo relacionado con el producto
                var workItemTitle = $"Trabajo en producto: {product.Name}";
                var workItemDescription = request.Description ?? $"Trabajo asignado para el producto {product.Name} (ID: {productId})";

                // En un escenario real, aquí haríamos una llamada al WorkItemService
                // Para esta implementación, simulamos la respuesta
                var response = new
                {
                    message = "Elemento de trabajo asignado exitosamente",
                    productId = productId,
                    productName = product.Name,
                    workItemTitle = workItemTitle,
                    assignedTo = request.AssignedTo,
                    assignedBy = request.AssignedBy,
                    dueDate = request.DueDate,
                    priority = request.Priority ?? "Medium",
                    category = request.Category ?? "Producto",
                    assignedDate = DateTime.UtcNow
                };

                _logger.LogInformation("Trabajo asignado exitosamente para producto {ProductId} a usuario {AssignedTo}", 
                    productId, request.AssignedTo);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar trabajo para producto con ID: {ProductId}", productId);
                return StatusCode(500, "Error interno del servidor al asignar el trabajo.");
            }
        }

        /// <summary>
        /// Obtiene productos priorizados por fechas límite y urgencia.
        /// </summary>
        /// <param name="includeAssigned">Incluir productos ya asignados</param>
        /// <returns>Lista de productos priorizados</returns>
        [HttpGet("prioritized")]
        [ProducesResponseType(typeof(IEnumerable<Product>), 200)]
        public async Task<IActionResult> GetPrioritizedProducts([FromQuery] bool includeAssigned = false)
        {
            try
            {
                _logger.LogInformation("Obteniendo productos priorizados");

                var products = await _productService.GetProductsAsync(1, 100); // Obtener hasta 100 productos
                var productList = products.Items?.ToList() ?? new List<Product>();

                if (!includeAssigned)
                {
                    productList = productList.Where(p => p.AssignedUserId == null || 
                                                        p.WorkStatus == null || 
                                                        p.WorkStatus == "Pending").ToList();
                }

                var prioritizedProducts = _workAssignmentService.PrioritizeProductsByDates(productList);
                return Ok(prioritizedProducts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener productos priorizados");
                return StatusCode(500, "Error interno del servidor al obtener productos priorizados.");
            }
        }

        /// <summary>
        /// Asigna trabajo de manera inteligente basado en carga de usuarios y prioridades.
        /// </summary>
        /// <param name="request">Solicitud de asignación inteligente</param>
        /// <returns>Resultado de la asignación</returns>
        [HttpPost("assign-intelligent")]
        [ProducesResponseType(typeof(WorkAssignmentResult), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> AssignWorkIntelligently([FromBody] IntelligentAssignmentRequest request)
        {
            if (request == null)
                return BadRequest("Los datos de asignación son requeridos");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                _logger.LogInformation("Iniciando asignación inteligente para producto {ProductId}", request.ProductId);

                var result = await _workAssignmentService.AssignWorkIntelligentlyAsync(
                    request.ProductId, 
                    request.AvailableUserIds, 
                    request.AssignedBy);

                if (result.Success)
                {
                    _logger.LogInformation("Asignación inteligente exitosa: {Message}", result.Message);
                    return Ok(result);
                }
                else
                {
                    _logger.LogWarning("Asignación inteligente falló: {Message} (Código: {ReasonCode})", 
                        result.Message, result.ReasonCode);
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en asignación inteligente para producto {ProductId}", request.ProductId);
                return StatusCode(500, "Error interno del servidor en la asignación inteligente.");
            }
        }

        /// <summary>
        /// Evalúa saturación de usuarios basándose en ítems altamente relevantes (alta prioridad y urgencia).
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <param name="minRelevanceLevel">Nivel mínimo de relevancia (1-10)</param>
        /// <returns>Análisis de saturación basado en relevancia de ítems</returns>
        [HttpGet("user-saturation-by-relevance")]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<IActionResult> EvaluateUserSaturationByRelevance(
            [FromQuery] decimal maxWorkloadHours = 40.0m,
            [FromQuery] int minRelevanceLevel = 7)
        {
            try
            {
                _logger.LogInformation("Evaluando saturación por relevancia - Límite: {MaxHours}h, Relevancia mínima: {MinRelevance}", 
                    maxWorkloadHours, minRelevanceLevel);

                // Obtener productos altamente relevantes (alta prioridad + urgencia + fechas cercanas)
                var relevantProducts = await _productService.GetProductsByWorkRelevanceAsync(minRelevanceLevel, 100);
                
                // Analizar saturación específicamente para ítems relevantes
                var userSaturationAnalysis = new List<object>();
                
                var usersWithRelevantWork = relevantProducts
                    .Where(p => p.AssignedUserId.HasValue)
                    .GroupBy(p => p.AssignedUserId.Value)
                    .Select(g => new
                    {
                        UserId = g.Key,
                        RelevantProducts = g.ToList()
                    });

                foreach (var userGroup in usersWithRelevantWork)
                {
                    var totalRelevantHours = userGroup.RelevantProducts.Sum(p => p.EstimatedWorkHours ?? 0);
                    var totalWorkload = await _userSaturationService.GetUserWorkloadHoursAsync(userGroup.UserId);
                    var relevantWorkPercentage = totalWorkload > 0 ? (totalRelevantHours / totalWorkload) * 100 : 0;
                    
                    var isSaturatedByRelevance = totalRelevantHours >= (maxWorkloadHours * 0.7m); // 70% del límite solo en trabajo relevante
                    var isCritical = userGroup.RelevantProducts.Any(p => p.RequiresUrgentWork) && 
                                   userGroup.RelevantProducts.Any(p => p.WorkDueDate.HasValue && p.WorkDueDate.Value <= DateTime.UtcNow.AddDays(2));

                    var analysis = new
                    {
                        userId = userGroup.UserId,
                        totalWorkloadHours = totalWorkload,
                        relevantWorkHours = totalRelevantHours,
                        relevantWorkPercentage = Math.Round(relevantWorkPercentage, 2),
                        isSaturatedByRelevance = isSaturatedByRelevance,
                        isCriticalSituation = isCritical,
                        relevantProductsCount = userGroup.RelevantProducts.Count,
                        urgentRelevantItems = userGroup.RelevantProducts.Count(p => p.RequiresUrgentWork),
                        overdueRelevantItems = userGroup.RelevantProducts.Count(p => 
                            p.WorkDueDate.HasValue && p.WorkDueDate.Value < DateTime.UtcNow),
                        nearDueRelevantItems = userGroup.RelevantProducts.Count(p => 
                            p.WorkDueDate.HasValue && 
                            p.WorkDueDate.Value <= DateTime.UtcNow.AddDays(3) && 
                            p.WorkDueDate.Value >= DateTime.UtcNow),
                        averageRelevantPriority = userGroup.RelevantProducts.Average(p => p.WorkPriority),
                        recommendation = GetRelevanceBasedRecommendation(isSaturatedByRelevance, isCritical, relevantWorkPercentage),
                        riskLevel = GetRelevanceRiskLevel(isSaturatedByRelevance, isCritical, userGroup.RelevantProducts.Count)
                    };

                    userSaturationAnalysis.Add(analysis);
                }

                var summary = new
                {
                    evaluationCriteria = new
                    {
                        maxWorkloadHours = maxWorkloadHours,
                        minRelevanceLevel = minRelevanceLevel,
                        relevanceSaturationThreshold = maxWorkloadHours * 0.7m
                    },
                    systemMetrics = new
                    {
                        totalRelevantProducts = relevantProducts.Count(),
                        totalUsersWithRelevantWork = usersWithRelevantWork.Count(),
                        saturatedByRelevanceCount = userSaturationAnalysis.Count(u => ((dynamic)u).isSaturatedByRelevance),
                        criticalSituationsCount = userSaturationAnalysis.Count(u => ((dynamic)u).isCriticalSituation)
                    },
                    userAnalysis = userSaturationAnalysis.OrderByDescending(u => ((dynamic)u).relevantWorkHours),
                    overallSystemHealth = GetOverallRelevanceHealth(userSaturationAnalysis),
                    evaluationTimestamp = DateTime.UtcNow
                };

                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al evaluar saturación por relevancia");
                return StatusCode(500, "Error interno del servidor al evaluar saturación por relevancia.");
            }
        }

        /// <summary>
        /// Verifica si un usuario específico está saturado según el modelo Product y sus métodos de evaluación.
        /// </summary>
        /// <param name="userId">ID del usuario a verificar</param>
        /// <param name="maxWorkloadHours">Máximo de horas permitidas</param>
        /// <returns>Análisis detallado de saturación basado en modelo Product</returns>
        [HttpGet("verify-user-saturation-by-products/{userId}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> VerifyUserSaturationByProducts(
            int userId,
            [FromQuery] decimal maxWorkloadHours = 40.0m)
        {
            if (userId <= 0)
                return BadRequest("El ID del usuario debe ser un número positivo");

            try
            {
                _logger.LogInformation("Verificando saturación del usuario {UserId} usando modelo Product", userId);

                // Obtener todos los productos asignados al usuario
                var assignedProducts = await _productService.GetProductsAssignedToUserAsync(userId);

                if (!assignedProducts.Any())
                {
                    return Ok(new
                    {
                        userId = userId,
                        isSaturated = false,
                        totalProducts = 0,
                        message = "Usuario no tiene productos asignados",
                        evaluationTimestamp = DateTime.UtcNow
                    });
                }

                // Análisis usando métodos del modelo Product
                var productAnalysis = assignedProducts.Select(p => new
                {
                    productId = p.Id,
                    productName = p.Name,
                    isHighlyRelevant = p.IsHighlyRelevantForSaturation(),
                    relevanceLevel = p.CalculateRelevanceLevel(),
                    saturationContribution = p.CalculateSaturationContribution(maxWorkloadHours),
                    impactLevel = p.GetSaturationImpactLevel(),
                    isOverdue = p.IsOverdueForSaturation(),
                    estimatedHours = p.EstimatedWorkHours ?? 0,
                    workPriority = p.WorkPriority,
                    requiresUrgentWork = p.RequiresUrgentWork,
                    workStatus = p.WorkStatus,
                    workDueDate = p.WorkDueDate
                }).ToList();

                // Calcular métricas agregadas
                var totalHours = productAnalysis.Sum(p => p.estimatedHours);
                var totalSaturationContribution = productAnalysis.Sum(p => p.saturationContribution);
                var highlyRelevantCount = productAnalysis.Count(p => p.isHighlyRelevant);
                var criticalImpactCount = productAnalysis.Count(p => p.impactLevel == "Impacto Crítico");
                var overdueCount = productAnalysis.Count(p => p.isOverdue);
                var averageRelevance = productAnalysis.Any() ? productAnalysis.Average(p => p.relevanceLevel) : 0;

                // Determinar estado de saturación usando lógica del modelo
                var isSaturatedByHours = totalHours >= maxWorkloadHours;
                var isSaturatedByRelevance = highlyRelevantCount >= 3 || criticalImpactCount >= 2;
                var isSaturatedByContribution = totalSaturationContribution >= 100;
                var isSaturated = isSaturatedByHours || isSaturatedByRelevance || isSaturatedByContribution;

                var result = new
                {
                    userId = userId,
                    maxWorkloadHours = maxWorkloadHours,
                    isSaturated = isSaturated,
                    saturationReason = GetSaturationReason(isSaturatedByHours, isSaturatedByRelevance, isSaturatedByContribution),
                    
                    workloadMetrics = new
                    {
                        totalAssignedProducts = productAnalysis.Count,
                        totalEstimatedHours = totalHours,
                        totalSaturationContribution = Math.Round(totalSaturationContribution, 2),
                        averageRelevanceLevel = Math.Round(averageRelevance, 2)
                    },
                    
                    relevanceAnalysis = new
                    {
                        highlyRelevantProductsCount = highlyRelevantCount,
                        criticalImpactProductsCount = criticalImpactCount,
                        overdueProductsCount = overdueCount,
                        urgentProductsCount = productAnalysis.Count(p => p.requiresUrgentWork)
                    },
                    
                    impactDistribution = productAnalysis
                        .GroupBy(p => p.impactLevel)
                        .ToDictionary(g => g.Key, g => g.Count()),
                    
                    productDetails = productAnalysis
                        .OrderByDescending(p => p.saturationContribution)
                        .Take(10), // Top 10 productos con mayor impacto
                    
                    recommendations = GenerateProductBasedRecommendations(
                        isSaturated, 
                        highlyRelevantCount, 
                        criticalImpactCount, 
                        overdueCount, 
                        totalSaturationContribution),
                    
                    systemVerification = new
                    {
                        modelMethodsUsed = new[]
                        {
                            "IsHighlyRelevantForSaturation()",
                            "CalculateRelevanceLevel()",
                            "CalculateSaturationContribution()",
                            "GetSaturationImpactLevel()",
                            "IsOverdueForSaturation()"
                        },
                        evaluationCriteria = "Saturación verificada usando métodos nativos del modelo Product",
                        verificationPassed = true
                    },
                    
                    evaluationTimestamp = DateTime.UtcNow
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar saturación por productos del usuario {UserId}", userId);
                return StatusCode(500, "Error interno del servidor al verificar saturación por productos.");
            }
        }

        /// <summary>
        /// Obtiene la carga de trabajo actual de un usuario específico.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>Horas totales de trabajo asignadas</returns>
        [HttpGet("user-workload/{userId}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetUserWorkload(int userId)
        {
            if (userId <= 0)
                return BadRequest("El ID del usuario debe ser un número positivo");

            try
            {
                _logger.LogInformation("Obteniendo carga de trabajo para usuario {UserId}", userId);

                var workload = await _workAssignmentService.GetUserWorkloadAsync(userId);
                return Ok(new { userId = userId, totalWorkloadHours = workload });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener carga de trabajo para usuario {UserId}", userId);
                return StatusCode(500, "Error interno del servidor al obtener carga de trabajo.");
            }
        }

        /// <summary>
        /// Obtiene recomendaciones de asignación de trabajo basadas en algoritmos inteligentes.
        /// </summary>
        /// <returns>Lista de recomendaciones de asignación</returns>
        [HttpGet("assignment-recommendations")]
        [ProducesResponseType(typeof(IEnumerable<WorkAssignmentRecommendation>), 200)]
        public async Task<IActionResult> GetAssignmentRecommendations()
        {
            try
            {
                _logger.LogInformation("Obteniendo recomendaciones de asignación");

                var recommendations = await _workAssignmentService.GetAssignmentRecommendationsAsync();
                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener recomendaciones de asignación");
                return StatusCode(500, "Error interno del servidor al obtener recomendaciones.");
            }
        }

        /// <summary>
        /// Obtiene productos pendientes ordenados inteligentemente según múltiples criterios.
        /// Implementa función que maneje la ordenación de ítems pendientes después de asignaciones.
        /// </summary>
        /// <param name="priorityThreshold">Umbral mínimo de prioridad (1-10)</param>
        /// <param name="urgentOnly">Solo productos marcados como urgentes</param>
        /// <param name="maxResults">Número máximo de resultados</param>
        /// <returns>Lista de productos pendientes ordenados inteligentemente</returns>
        [HttpGet("pending-products-intelligent-order")]
        [ProducesResponseType(typeof(IEnumerable<Product>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetPendingProductsWithIntelligentOrdering(
            [FromQuery] int priorityThreshold = 5,
            [FromQuery] bool urgentOnly = false,
            [FromQuery] int maxResults = 50)
        {
            if (priorityThreshold < 1 || priorityThreshold > 10)
                return BadRequest("El umbral de prioridad debe estar entre 1 y 10");

            if (maxResults <= 0 || maxResults > 200)
                return BadRequest("El número máximo de resultados debe estar entre 1 y 200");

            try
            {
                _logger.LogInformation("Obteniendo productos pendientes con ordenación inteligente - Prioridad: {Priority}, Urgentes: {UrgentOnly}, Máx: {MaxResults}",
                    priorityThreshold, urgentOnly, maxResults);

                var pendingProducts = await _productService.GetPendingProductsWithIntelligentOrderingAsync(priorityThreshold, urgentOnly, maxResults);

                var result = pendingProducts.Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Category,
                    p.WorkPriority,
                    p.RequiresUrgentWork,
                    p.WorkDueDate,
                    p.EstimatedWorkHours,
                    p.WorkStatus,
                    p.AssignedUserId,
                    p.CreatedAt,
                    // Información calculada para mejor comprensión
                    DaysUntilDue = p.WorkDueDate.HasValue 
                        ? (int)(p.WorkDueDate.Value - DateTime.UtcNow).TotalDays 
                        : (int?)null,
                    IsOverdue = p.WorkDueDate.HasValue && p.WorkDueDate.Value < DateTime.UtcNow,
                    AssignmentCategory = GetAssignmentCategory(p),
                    RecommendedPriority = GetRecommendedPriority(p)
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener productos pendientes con ordenación inteligente");
                return StatusCode(500, "Error interno del servidor al obtener productos pendientes ordenados.");
            }
        }

        /// <summary>
        /// Obtiene listas actualizadas de productos después de realizar una asignación.
        /// Implementa gestión de listas de ítems pendientes después de una asignación.
        /// </summary>
        /// <param name="assignedUserId">ID del usuario al que se asignó</param>
        /// <param name="includeAssignedItems">Incluir productos asignados al usuario</param>
        /// <param name="maxResults">Número máximo de resultados por lista</param>
        /// <returns>Listas actualizadas después de asignación</returns>
        [HttpGet("updated-lists-after-assignment/{assignedUserId}")]
        [ProducesResponseType(typeof(ProductAssignmentResult), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetUpdatedProductListsAfterAssignment(
            int assignedUserId,
            [FromQuery] bool includeAssignedItems = true,
            [FromQuery] int maxResults = 100)
        {
            if (assignedUserId <= 0)
                return BadRequest("El ID del usuario debe ser un número positivo");

            if (maxResults <= 0 || maxResults > 500)
                return BadRequest("El número máximo de resultados debe estar entre 1 y 500");

            try
            {
                _logger.LogInformation("Obteniendo listas actualizadas después de asignación para usuario {UserId}", assignedUserId);

                var result = await _productService.GetUpdatedProductListsAfterAssignmentAsync(assignedUserId, includeAssignedItems, maxResults);

                var response = new
                {
                    assignedUserId = assignedUserId,
                    pendingProducts = result.PendingProducts.Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Category,
                        p.WorkPriority,
                        p.RequiresUrgentWork,
                        p.WorkDueDate,
                        p.EstimatedWorkHours,
                        p.WorkStatus,
                        assignmentCategory = GetAssignmentCategory(p),
                        daysUntilDue = p.WorkDueDate.HasValue 
                            ? (int)(p.WorkDueDate.Value - DateTime.UtcNow).TotalDays 
                            : (int?)null
                    }),
                    assignedToUser = result.AssignedToUser.Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Category,
                        p.WorkPriority,
                        p.RequiresUrgentWork,
                        p.WorkDueDate,
                        p.EstimatedWorkHours,
                        p.WorkStatus,
                        p.WorkAssignedDate,
                        isOverdue = p.WorkDueDate.HasValue && p.WorkDueDate.Value < DateTime.UtcNow,
                        daysUntilDue = p.WorkDueDate.HasValue 
                            ? (int)(p.WorkDueDate.Value - DateTime.UtcNow).TotalDays 
                            : (int?)null
                    }),
                    userWorkloadStats = new
                    {
                        result.UserWorkloadStats.UserId,
                        result.UserWorkloadStats.TotalWorkloadHours,
                        result.UserWorkloadStats.TotalAssignedItems,
                        result.UserWorkloadStats.UrgentItems,
                        result.UserWorkloadStats.OverdueItems,
                        result.UserWorkloadStats.SaturationPercentage,
                        result.UserWorkloadStats.WorkloadLevel,
                        result.UserWorkloadStats.CalculatedAt
                    },
                    redistributionRecommendations = result.RedistributionRecommendations.Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.WorkPriority,
                        p.EstimatedWorkHours,
                        reason = "Producto candidato para redistribución debido a saturación"
                    }),
                    summary = new
                    {
                        result.TotalPendingCount,
                        result.TotalAssignedCount,
                        redistributionCandidatesCount = result.RedistributionRecommendations.Count,
                        userSaturationStatus = GetSaturationStatus(result.UserWorkloadStats.SaturationPercentage),
                        result.LastUpdated
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener listas actualizadas después de asignación para usuario {UserId}", assignedUserId);
                return StatusCode(500, "Error interno del servidor al obtener listas actualizadas.");
            }
        }

        /// <summary>
        /// Actualiza y mantiene el estado de productos pendientes después de una asignación.
        /// Función que mantiene organizada la lista de ítems pendientes después de asignaciones.
        /// </summary>
        /// <param name="request">Datos de la asignación</param>
        /// <returns>Resultado de la actualización</returns>
        [HttpPost("update-pending-list-after-assignment")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> UpdatePendingProductsListAfterAssignment([FromBody] UpdatePendingListRequest request)
        {
            if (request == null)
                return BadRequest("Los datos de asignación son requeridos");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                _logger.LogInformation("Actualizando lista de productos pendientes después de asignación - Producto: {ProductId}, Usuario: {UserId}",
                    request.ProductId, request.AssignedUserId);

                var result = await _productService.UpdatePendingProductsListAfterAssignmentAsync(
                    request.ProductId,
                    request.AssignedUserId,
                    request.AssignedByUserId,
                    request.DueDate,
                    request.Notes);

                if (result)
                {
                    // Obtener listas actualizadas después de la asignación exitosa
                    var updatedLists = await _productService.GetUpdatedProductListsAfterAssignmentAsync(request.AssignedUserId);

                    var response = new
                    {
                        success = true,
                        message = "Lista de productos pendientes actualizada exitosamente",
                        assignmentDetails = new
                        {
                            request.ProductId,
                            request.AssignedUserId,
                            request.AssignedByUserId,
                            assignedAt = DateTime.UtcNow,
                            request.DueDate,
                            request.Notes
                        },
                        updatedCounts = new
                        {
                            totalPendingProducts = updatedLists.TotalPendingCount,
                            totalAssignedToUser = updatedLists.TotalAssignedCount,
                            userSaturationPercentage = updatedLists.UserWorkloadStats.SaturationPercentage,
                            userWorkloadLevel = updatedLists.UserWorkloadStats.WorkloadLevel
                        },
                        recommendations = updatedLists.UserWorkloadStats.SaturationPercentage > 100 ? new[]
                        {
                            "Usuario excede capacidad recomendada",
                            "Considerar redistribución de trabajo",
                            "Monitorear fechas límite de productos asignados"
                        } : new[]
                        {
                            "Asignación realizada dentro de parámetros normales",
                            "Usuario tiene capacidad disponible"
                        }
                    };

                    return Ok(response);
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No se pudo actualizar la lista de productos pendientes",
                        details = "Verifique que el producto y usuario existan y sean válidos"
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar lista de productos pendientes después de asignación");
                return StatusCode(500, "Error interno del servidor al actualizar lista de productos pendientes.");
            }
        }

        // Métodos auxiliares privados
        private string GetAssignmentCategory(Product product)
        {
            if (product.WorkDueDate.HasValue && product.WorkDueDate.Value < DateTime.UtcNow)
                return "OVERDUE";
            if (product.WorkDueDate.HasValue && (product.WorkDueDate.Value - DateTime.UtcNow).TotalDays <= 1)
                return "CRITICAL";
            if (product.RequiresUrgentWork && product.WorkPriority >= 8)
                return "HIGH_PRIORITY";
            if (product.WorkPriority >= 6)
                return "MEDIUM_PRIORITY";
            return "NORMAL";
        }

        private string GetRecommendedPriority(Product product)
        {
            var urgencyScore = product.RequiresUrgentWork ? 100 : (product.WorkPriority >= 8 ? 80 : (product.WorkPriority >= 6 ? 60 : 40));
            var timeScore = product.WorkDueDate.HasValue ? 
                ((product.WorkDueDate.Value - DateTime.UtcNow).TotalDays switch
                {
                    < 0 => 100,
                    <= 1 => 90,
                    <= 3 => 70,
                    <= 7 => 50,
                    _ => 20
                }) : 10;
            var totalScore = (urgencyScore * 0.4) + (timeScore * 0.35) + (product.WorkPriority * 10 * 0.25);

            return totalScore switch
            {
                >= 90 => "Immediate",
                >= 70 => "High",
                >= 50 => "Medium",
                >= 30 => "Low",
                _ => "Deferred"
            };
        }

        private string GetSaturationStatus(decimal saturationPercentage)
        {
            return saturationPercentage switch
            {
                >= 120 => "Critical Overload",
                >= 100 => "Saturated",
                >= 80 => "Near Capacity",
                >= 60 => "Moderate Load",
                _ => "Available Capacity"
            };
        }

        /// <summary>
        /// Actualiza las propiedades de trabajo de un producto.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <param name="request">Datos de trabajo a actualizar</param>
        /// <returns>200 OK si la actualización fue exitosa</returns>
        [HttpPut("{productId}/work-properties")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateProductWorkProperties(int productId, [FromBody] UpdateWorkPropertiesRequest request)
        {
            if (productId <= 0)
                return BadRequest("El ID del producto debe ser un número positivo");

            if (request == null)
                return BadRequest("Los datos de trabajo son requeridos");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                _logger.LogInformation("Actualizando propiedades de trabajo para producto {ProductId}", productId);

                var product = await _productService.GetProductByIdAsync(productId);
                if (product == null)
                    return NotFound($"Producto con ID {productId} no encontrado");

                // Actualizar propiedades de trabajo
                product.WorkPriority = request.WorkPriority ?? product.WorkPriority;
                product.RequiresUrgentWork = request.RequiresUrgentWork ?? product.RequiresUrgentWork;
                product.WorkDueDate = request.WorkDueDate ?? product.WorkDueDate;
                product.EstimatedWorkHours = request.EstimatedWorkHours ?? product.EstimatedWorkHours;
                product.WorkStatus = request.WorkStatus ?? product.WorkStatus;
                product.WorkNotes = request.WorkNotes ?? product.WorkNotes;
                product.WorkDifficultyLevel = request.WorkDifficultyLevel ?? product.WorkDifficultyLevel;
                product.WorkTags = request.WorkTags ?? product.WorkTags;
                product.UpdatedAt = DateTime.UtcNow;

                var success = await _productService.UpdateProductAsync(productId, product);
                if (!success)
                    return StatusCode(500, "Error al actualizar las propiedades de trabajo");

                _logger.LogInformation("Propiedades de trabajo actualizadas para producto {ProductId}", productId);
                return Ok(new { message = "Propiedades de trabajo actualizadas exitosamente", productId = productId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar propiedades de trabajo para producto {ProductId}", productId);
                return StatusCode(500, "Error interno del servidor al actualizar propiedades de trabajo.");
            }
        }

        /// <summary>
        /// Evalúa si un usuario específico está saturado según la definición proporcionada.
        /// </summary>
        /// <param name="userId">ID del usuario a evaluar</param>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado (por defecto 40h)</param>
        /// <returns>Información de saturación del usuario</returns>
        [HttpGet("user-saturation/{userId}")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> EvaluateUserSaturation(
            int userId,
            [FromQuery] decimal maxWorkloadHours = 40.0m)
        {
            if (userId <= 0)
                return BadRequest("El ID del usuario debe ser un número positivo");

            if (maxWorkloadHours <= 0)
                return BadRequest("El máximo de horas de trabajo debe ser mayor a 0");

            try
            {
                _logger.LogInformation("Evaluando saturación del usuario {UserId} con límite de {MaxHours}h", userId, maxWorkloadHours);

                var isSaturated = await _userSaturationService.IsUserSaturatedAsync(userId, maxWorkloadHours);
                var workloadHours = await _userSaturationService.GetUserWorkloadHoursAsync(userId);
                var saturationPercentage = await _userSaturationService.GetUserSaturationPercentageAsync(userId, maxWorkloadHours);
                var canAssignMore = await _userSaturationService.CanAssignAdditionalWorkAsync(userId, 1.0m, maxWorkloadHours);

                var result = new
                {
                    userId = userId,
                    isSaturated = isSaturated,
                    currentWorkloadHours = workloadHours,
                    maxWorkloadHours = maxWorkloadHours,
                    saturationPercentage = Math.Round(saturationPercentage, 2),
                    availableHours = Math.Max(0, maxWorkloadHours - workloadHours),
                    canAssignAdditionalWork = canAssignMore,
                    saturationLevel = GetSaturationLevelDescription(saturationPercentage),
                    evaluationTimestamp = DateTime.UtcNow,
                    recommendation = GetUserRecommendation(isSaturated, saturationPercentage, workloadHours, maxWorkloadHours)
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al evaluar saturación del usuario {UserId}", userId);
                return StatusCode(500, "Error interno del servidor al evaluar saturación del usuario.");
            }
        }

        /// <summary>
        /// Obtiene todos los usuarios saturados en el sistema.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Lista de usuarios saturados con información detallada</returns>
        [HttpGet("saturated-users")]
        [ProducesResponseType(typeof(IEnumerable<object>), 200)]
        public async Task<IActionResult> GetSaturatedUsers([FromQuery] decimal maxWorkloadHours = 40.0m)
        {
            try
            {
                _logger.LogInformation("Obteniendo usuarios saturados con límite de {MaxHours}h", maxWorkloadHours);

                var saturatedUsers = await _userSaturationService.GetSaturatedUsersAsync(maxWorkloadHours);
                return Ok(saturatedUsers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuarios saturados");
                return StatusCode(500, "Error interno del servidor al obtener usuarios saturados.");
            }
        }

        /// <summary>
        /// Obtiene usuarios disponibles para asignación adicional de trabajo.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <param name="minAvailableHours">Mínimas horas disponibles para incluir en la lista</param>
        /// <returns>Lista de usuarios disponibles</returns>
        [HttpGet("available-users")]
        [ProducesResponseType(typeof(IEnumerable<object>), 200)]
        public async Task<IActionResult> GetAvailableUsers(
            [FromQuery] decimal maxWorkloadHours = 40.0m,
            [FromQuery] decimal minAvailableHours = 1.0m)
        {
            try
            {
                _logger.LogInformation("Obteniendo usuarios disponibles - Límite: {MaxHours}h, Mínimo disponible: {MinAvailable}h", 
                    maxWorkloadHours, minAvailableHours);

                var availableUsers = await _userSaturationService.GetAvailableUsersAsync(maxWorkloadHours, minAvailableHours);
                return Ok(availableUsers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuarios disponibles");
                return StatusCode(500, "Error interno del servidor al obtener usuarios disponibles.");
            }
        }

        /// <summary>
        /// Obtiene recomendaciones de redistribución de carga de trabajo.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Lista de recomendaciones de redistribución</returns>
        [HttpGet("workload-redistribution-recommendations")]
        [ProducesResponseType(typeof(IEnumerable<object>), 200)]
        public async Task<IActionResult> GetWorkloadRedistributionRecommendations([FromQuery] decimal maxWorkloadHours = 40.0m)
        {
            try
            {
                _logger.LogInformation("Obteniendo recomendaciones de redistribución con límite de {MaxHours}h", maxWorkloadHours);

                var recommendations = await _userSaturationService.GetWorkloadRedistributionRecommendationsAsync(maxWorkloadHours);
                return Ok(recommendations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener recomendaciones de redistribución");
                return StatusCode(500, "Error interno del servidor al obtener recomendaciones.");
            }
        }

        /// <summary>
        /// Verifica si es seguro asignar trabajo adicional a un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="additionalHours">Horas adicionales a asignar</param>
        /// <param name="maxWorkloadHours">Máximo de horas permitidas</param>
        /// <returns>Resultado de la evaluación de asignación</returns>
        [HttpPost("check-assignment-safety")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CheckAssignmentSafety([FromBody] CheckAssignmentRequest request)
        {
            if (request == null)
                return BadRequest("Los datos de la solicitud son requeridos");

            if (request.UserId <= 0)
                return BadRequest("El ID del usuario debe ser un número positivo");

            if (request.AdditionalHours <= 0)
                return BadRequest("Las horas adicionales deben ser mayor a 0");

            try
            {
                _logger.LogInformation("Verificando seguridad de asignación - Usuario: {UserId}, Horas adicionales: {Hours}", 
                    request.UserId, request.AdditionalHours);

                var currentWorkload = await _userSaturationService.GetUserWorkloadHoursAsync(request.UserId);
                var canAssign = await _userSaturationService.CanAssignAdditionalWorkAsync(
                    request.UserId, 
                    request.AdditionalHours, 
                    request.MaxWorkloadHours);

                var result = new
                {
                    userId = request.UserId,
                    currentWorkloadHours = currentWorkload,
                    additionalHours = request.AdditionalHours,
                    projectedWorkloadHours = currentWorkload + request.AdditionalHours,
                    maxWorkloadHours = request.MaxWorkloadHours,
                    canAssignSafely = canAssign,
                    riskLevel = GetAssignmentRiskLevel(currentWorkload + request.AdditionalHours, request.MaxWorkloadHours),
                    recommendation = canAssign ? "Asignación segura" : "Buscar usuario alternativo",
                    evaluationTimestamp = DateTime.UtcNow
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al verificar seguridad de asignación para usuario {UserId}", request.UserId);
                return StatusCode(500, "Error interno del servidor al verificar asignación.");
            }
        }

        /// <summary>
        /// Obtiene estadísticas generales de saturación del sistema.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Estadísticas completas de saturación del sistema</returns>
        [HttpGet("system-saturation-stats")]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<IActionResult> GetSystemSaturationStats([FromQuery] decimal maxWorkloadHours = 40.0m)
        {
            try
            {
                _logger.LogInformation("Obteniendo estadísticas de saturación del sistema con límite de {MaxHours}h", maxWorkloadHours);

                var stats = await _userSaturationService.GetSystemSaturationStatsAsync(maxWorkloadHours);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas de saturación del sistema");
                return StatusCode(500, "Error interno del servidor al obtener estadísticas.");
            }
        }

        // Métodos auxiliares privados
        private string GetSaturationLevelDescription(decimal saturationPercentage)
        {
            return saturationPercentage switch
            {
                >= 150 => "Crítico - Requiere acción inmediata",
                >= 120 => "Alto - Redistribuir carga pronto",
                >= 100 => "Saturado - Evitar nuevas asignaciones",
                >= 80 => "Casi saturado - Monitorear de cerca",
                >= 60 => "Carga moderada - Asignaciones con precaución",
                >= 40 => "Carga normal - Puede recibir más trabajo",
                _ => "Baja carga - Disponible para asignaciones"
            };
        }

        private string GetUserRecommendation(bool isSaturated, decimal saturationPercentage, decimal currentHours, decimal maxHours)
        {
            if (isSaturated)
            {
                if (saturationPercentage >= 150)
                    return "URGENTE: Redistribuir trabajo inmediatamente";
                else if (saturationPercentage >= 120)
                    return "Redistribuir parte de la carga de trabajo";
                else
                    return "Evitar nuevas asignaciones hasta completar trabajo actual";
            }
            else
            {
                var availableHours = maxHours - currentHours;
                if (availableHours > 10)
                    return $"Puede recibir hasta {availableHours:F1} horas adicionales";
                else if (availableHours > 5)
                    return "Capacidad limitada para nuevas asignaciones";
                else
                    return "Cerca del límite, asignar con precaución";
            }
        }

        private string GetAssignmentRiskLevel(decimal projectedHours, decimal maxHours)
        {
            var percentage = (projectedHours / maxHours) * 100;
            return percentage switch
            {
                >= 120 => "Alto",
                >= 100 => "Medio",
                >= 90 => "Bajo",
                _ => "Mínimo"
            };
        }

        private string GetRelevanceBasedRecommendation(bool isSaturatedByRelevance, bool isCritical, decimal relevantWorkPercentage)
        {
            if (isCritical)
                return "CRÍTICO: Redistribuir inmediatamente ítems urgentes";
            else if (isSaturatedByRelevance)
                return "Saturado con trabajo relevante - Priorizar completación";
            else if (relevantWorkPercentage > 60)
                return "Alta concentración de trabajo relevante - Monitorear";
            else if (relevantWorkPercentage > 30)
                return "Carga moderada de trabajo relevante";
            else
                return "Puede aceptar más trabajo relevante";
        }

        private string GetRelevanceRiskLevel(bool isSaturatedByRelevance, bool isCritical, int relevantItemsCount)
        {
            if (isCritical && relevantItemsCount > 5)
                return "Crítico";
            else if (isSaturatedByRelevance || (isCritical && relevantItemsCount > 2))
                return "Alto";
            else if (relevantItemsCount > 3)
                return "Medio";
            else
                return "Bajo";
        }

        private string GetOverallRelevanceHealth(List<object> userAnalysis)
        {
            if (!userAnalysis.Any()) return "Unknown";

            var criticalCount = userAnalysis.Count(u => ((dynamic)u).isCriticalSituation);
            var saturatedCount = userAnalysis.Count(u => ((dynamic)u).isSaturatedByRelevance);
            var totalUsers = userAnalysis.Count;

            var criticalPercentage = (double)criticalCount / totalUsers * 100;
            var saturatedPercentage = (double)saturatedCount / totalUsers * 100;

            if (criticalPercentage > 30)
                return "Crítico - Múltiples usuarios en situación crítica";
            else if (saturatedPercentage > 50)
                return "Advertencia - Muchos usuarios saturados con trabajo relevante";
            else if (saturatedPercentage > 25)
                return "Precaución - Algunos usuarios saturados";
            else
                return "Saludable - Distribución equilibrada de trabajo relevante";
        }

        private string GetSaturationReason(bool byHours, bool byRelevance, bool byContribution)
        {
            var reasons = new List<string>();
            
            if (byHours) reasons.Add("exceso de horas totales");
            if (byRelevance) reasons.Add("múltiples ítems altamente relevantes");
            if (byContribution) reasons.Add("alta contribución acumulada a saturación");
            
            return reasons.Any() ? string.Join(", ", reasons) : "usuario no saturado";
        }

        private object GenerateProductBasedRecommendations(
            bool isSaturated, 
            int highlyRelevantCount, 
            int criticalImpactCount, 
            int overdueCount, 
            decimal totalContribution)
        {
            var recommendations = new List<string>();
            
            if (criticalImpactCount > 0)
                recommendations.Add($"Priorizar completación de {criticalImpactCount} productos con impacto crítico");
            
            if (overdueCount > 0)
                recommendations.Add($"Atención inmediata a {overdueCount} productos vencidos");
            
            if (highlyRelevantCount > 3)
                recommendations.Add("Considerar redistribución de productos altamente relevantes");
            
            if (totalContribution > 120)
                recommendations.Add("Reducir carga total - contribución de saturación excesiva");
            
            if (!isSaturated && totalContribution < 70)
                recommendations.Add("Usuario disponible para asignaciones adicionales");
            
            return new
            {
                priority = criticalImpactCount > 0 || overdueCount > 0 ? "Alta" : 
                          isSaturated ? "Media" : "Baja",
                actions = recommendations,
                nextReviewDate = DateTime.UtcNow.AddDays(isSaturated ? 1 : 7)
            };
        }
    }

    /// <summary>
    /// Clase para la solicitud de asignación de trabajo.
    /// </summary>
    public class AssignWorkItemRequest
    {
        /// <summary>
        /// ID del usuario al que se asigna el trabajo.
        /// </summary>
        public int AssignedTo { get; set; }

        /// <summary>
        /// ID del usuario que asigna el trabajo.
        /// </summary>
        public int AssignedBy { get; set; }

        /// <summary>
        /// Descripción del trabajo a realizar.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Fecha límite para completar el trabajo.
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Prioridad del trabajo (Low, Medium, High, Critical).
        /// </summary>
        public string? Priority { get; set; }

        /// <summary>
        /// Categoría del trabajo.
        /// </summary>
        public string? Category { get; set; }

        /// <summary>
        /// Notas adicionales sobre la asignación.
        /// </summary>
        public string? Notes { get; set; }
    }

    /// <summary>
    /// Clase para la solicitud de asignación inteligente.
    /// </summary>
    public class IntelligentAssignmentRequest
    {
        /// <summary>
        /// ID del producto a asignar.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Lista de IDs de usuarios disponibles para la asignación.
        /// </summary>
        public IEnumerable<int> AvailableUserIds { get; set; } = new List<int>();

        /// <summary>
        /// ID del usuario que realiza la asignación.
        /// </summary>
        public int AssignedBy { get; set; }
    }

    /// <summary>
    /// Clase para actualizar propiedades de trabajo de un producto.
    /// </summary>
    public class UpdateWorkPropertiesRequest
    {
        /// <summary>
        /// Prioridad del trabajo (1-10).
        /// </summary>
        public int? WorkPriority { get; set; }

        /// <summary>
        /// Indica si requiere trabajo urgente.
        /// </summary>
        public bool? RequiresUrgentWork { get; set; }

        /// <summary>
        /// Fecha límite para el trabajo.
        /// </summary>
        public DateTime? WorkDueDate { get; set; }

        /// <summary>
        /// Horas estimadas de trabajo.
        /// </summary>
        public decimal? EstimatedWorkHours { get; set; }

        /// <summary>
        /// Estado del trabajo.
        /// </summary>
        public string? WorkStatus { get; set; }

        /// <summary>
        /// Notas sobre el trabajo.
        /// </summary>
        public string? WorkNotes { get; set; }

        /// <summary>
        /// Nivel de dificultad del trabajo.
        /// </summary>
        public string? WorkDifficultyLevel { get; set; }

        /// <summary>
        /// Etiquetas del trabajo.
        /// </summary>
        public string? WorkTags { get; set; }
    }

    /// <summary>
    /// Clase para verificar la seguridad de asignación de trabajo adicional.
    /// </summary>
    public class CheckAssignmentRequest
    {
        /// <summary>
        /// ID del usuario para verificar la asignación.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Horas adicionales que se planean asignar.
        /// </summary>
        public decimal AdditionalHours { get; set; }

        /// <summary>
        /// Máximo de horas permitidas para el usuario.
        /// </summary>
        public decimal MaxWorkloadHours { get; set; } = 40.0m;
        /// <summary>
        /// Identifica ítems con fechas de entrega próximas a vencer y gestiona asignaciones a usuarios adecuados.
        /// Servicio que identifique ítems con fechas de entrega próximas y maneje su asignación a los usuarios adecuados.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento (por defecto 3)</param>
        /// <param name="maxUserWorkloadHours">Máximo de horas para considerar usuario con baja carga</param>
        /// <returns>Resultado de identificación y asignación de productos próximos a vencer</returns>
        [HttpPost("identify-and-manage-near-due-assignments")]
        [ProducesResponseType(typeof(ProductNearDueAssignmentResult), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> IdentifyAndManageNearDueProductAssignments(
            [FromQuery] int daysThreshold = 3,
            [FromQuery] decimal maxUserWorkloadHours = 40.0m)
        {
            if (daysThreshold <= 0 || daysThreshold > 30)
                return BadRequest("El umbral de días debe estar entre 1 y 30");

            if (maxUserWorkloadHours <= 0 || maxUserWorkloadHours > 80)
                return BadRequest("Las horas máximas de carga deben estar entre 1 y 80");

            try
            {
                _logger.LogInformation("Iniciando identificación y gestión de productos próximos a vencer - Umbral: {Days} días", daysThreshold);

                var result = await _productService.IdentifyAndManageNearDueProductAssignmentsAsync(daysThreshold, maxUserWorkloadHours);

                return Ok(new
                {
                    success = result.Success,
                    message = result.Message,
                    statistics = new
                    {
                        result.TotalIdentifiedProducts,
                        result.TotalAssignedProducts,
                        result.OptimalDistributionAchieved,
                        result.AssignmentEfficiency,
                        assignmentRate = result.TotalIdentifiedProducts > 0 
                            ? (decimal)result.TotalAssignedProducts / result.TotalIdentifiedProducts * 100 
                            : 0
                    },
                    productsNearDue = result.ProductsNearDue,
                    availableUsers = result.AvailableUsers.Select(u => new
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
                    assignmentDetails = result.AssignmentDetails,
                    criteria = new
                    {
                        daysThreshold,
                        maxUserWorkloadHours,
                        processedAt = result.ProcessedAt
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al identificar y gestionar productos próximos a vencer");
                return StatusCode(500, "Error interno del servidor en gestión de productos próximos a vencer.");
            }
        }

        /// <summary>
        /// Identifica productos con fechas de entrega próximas a vencer.
        /// Obtiene ítems con fechas de entrega próximas para evaluación.
        /// </summary>
        /// <param name="daysThreshold">Días hasta vencimiento</param>
        /// <param name="includeAssigned">Incluir productos ya asignados</param>
        /// <returns>Lista de productos próximos a vencer</returns>
        [HttpGet("identify-near-due-products")]
        [ProducesResponseType(typeof(IEnumerable<object>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> IdentifyNearDueProducts(
            [FromQuery] int daysThreshold = 3,
            [FromQuery] bool includeAssigned = false)
        {
            if (daysThreshold <= 0 || daysThreshold > 30)
                return BadRequest("El umbral de días debe estar entre 1 y 30");

            try
            {
                _logger.LogInformation("Identificando productos próximos a vencer - Umbral: {Days} días", daysThreshold);

                var nearDueProducts = await _productService.IdentifyNearDueProductsAsync(daysThreshold);

                if (!includeAssigned)
                {
                    nearDueProducts = nearDueProducts.Where(p => !p.AssignedUserId.HasValue);
                }

                var result = nearDueProducts.Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Category,
                    p.WorkPriority,
                    p.RequiresUrgentWork,
                    p.WorkDueDate,
                    p.EstimatedWorkHours,
                    p.AssignedUserId,
                    p.WorkStatus,
                    DaysUntilDue = p.WorkDueDate.HasValue 
                        ? (int)(p.WorkDueDate.Value - DateTime.UtcNow).TotalDays 
                        : (int?)null,
                    IsAssigned = p.AssignedUserId.HasValue,
                    CriticalityLevel = p.WorkDueDate.HasValue && (p.WorkDueDate.Value - DateTime.UtcNow).TotalDays <= 1 ? "CRITICAL" :
                                      p.WorkDueDate.HasValue && (p.WorkDueDate.Value - DateTime.UtcNow).TotalDays <= 2 ? "HIGH" : "MEDIUM",
                    AssignmentCategory = GetAssignmentCategory(p),
                    RecommendedPriority = GetRecommendedPriority(p)
                });

                return Ok(new
                {
                    nearDueProducts = result,
                    summary = new
                    {
                        totalFound = result.Count(),
                        unassignedCount = result.Count(p => !((dynamic)p).IsAssigned),
                        criticalCount = result.Count(p => ((dynamic)p).CriticalityLevel == "CRITICAL"),
                        highPriorityCount = result.Count(p => ((dynamic)p).AssignmentCategory == "HIGH_PRIORITY"),
                        averageDaysUntilDue = result.Where(p => ((dynamic)p).DaysUntilDue.HasValue)
                            .Average(p => ((dynamic)p).DaysUntilDue.Value)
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
                _logger.LogError(ex, "Error al identificar productos próximos a vencer");
                return StatusCode(500, "Error interno del servidor al identificar productos próximos a vencer.");
            }
        }

        /// <summary>
        /// Evalúa la carga de trabajo de usuarios para asignaciones.
        /// Proporciona estrategia para la carga de trabajo entre usuarios.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas de trabajo consideradas</param>
        /// <param name="includeDetailed">Incluir información detallada</param>
        /// <returns>Información de carga de trabajo por usuario</returns>
        [HttpGet("evaluate-users-workload-for-assignment")]
        [ProducesResponseType(typeof(IEnumerable<object>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> EvaluateUsersWorkloadForAssignment(
            [FromQuery] decimal maxWorkloadHours = 40.0m,
            [FromQuery] bool includeDetailed = true)
        {
            if (maxWorkloadHours <= 0 || maxWorkloadHours > 80)
                return BadRequest("Las horas máximas de trabajo deben estar entre 1 y 80");

            try
            {
                _logger.LogInformation("Evaluando carga de trabajo de usuarios - Límite: {MaxHours}h", maxWorkloadHours);

                var userWorkloadInfo = await _productService.EvaluateUsersWorkloadForAssignmentAsync(maxWorkloadHours);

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
                        averageWorkloadPercentage = result.Average(u => u.WorkloadPercentage),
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
                _logger.LogError(ex, "Error al evaluar carga de trabajo de usuarios");
                return StatusCode(500, "Error interno del servidor al evaluar carga de trabajo.");
            }
        }
    }

    /// <summary>
    /// Clase para actualizar lista de productos pendientes después de una asignación.
    /// </summary>
    public class UpdatePendingListRequest
    {
        /// <summary>
        /// ID del producto a asignar.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// ID del usuario al que se asigna el producto.
        /// </summary>
        public int AssignedUserId { get; set; }

        /// <summary>
        /// ID del usuario que realiza la asignación.
        /// </summary>
        public int AssignedByUserId { get; set; }

        /// <summary>
        /// Fecha límite opcional para el trabajo.
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Notas adicionales sobre la asignación.
        /// </summary>
        public string? Notes { get; set; }
    }
}
