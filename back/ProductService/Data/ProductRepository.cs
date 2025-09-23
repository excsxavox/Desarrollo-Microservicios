using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data
{
    /// <summary>
    /// Implementación del repositorio de productos usando Entity Framework Core.
    /// Proporciona operaciones CRUD y consultas complejas para productos.
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _context;

        /// <summary>
        /// Constructor que recibe el contexto de base de datos.
        /// </summary>
        /// <param name="context">Contexto de Entity Framework</param>
        public ProductRepository(ProductDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Obtiene productos con paginación y filtros opcionales.
        /// </summary>
        public async Task<PagedResult<Product>> GetProductsAsync(int pageNumber = 1, int pageSize = 10, 
            string? nameFilter = null, string? categoryFilter = null, bool? isActiveFilter = null,
            string sortBy = "Name", string sortDirection = "asc")
        {
            var productsQuery = _context.Products.AsQueryable();

            // Aplicar filtros si están especificados
            if (!string.IsNullOrWhiteSpace(nameFilter))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(nameFilter));
            }

            if (!string.IsNullOrWhiteSpace(categoryFilter))
            {
                productsQuery = productsQuery.Where(p => p.Category == categoryFilter);
            }

            if (isActiveFilter.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.IsActive == isActiveFilter.Value);
            }

            // Aplicar ordenamiento
            productsQuery = ApplySorting(productsQuery, sortBy, sortDirection);

            // Contar el total de registros
            var totalCount = await productsQuery.CountAsync();

            // Aplicar paginación
            var items = await productsQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Product>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Obtiene un producto por su ID.
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// Crea un nuevo producto.
        /// </summary>
        public async Task<Product> CreateProductAsync(Product product)
        {
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        /// <summary>
        /// Actualiza un producto existente.
        /// </summary>
        public async Task<bool> UpdateProductAsync(Product product)
        {
            var existingProduct = await _context.Products.FindAsync(product.Id);
            if (existingProduct == null)
                return false;

            // Actualizar propiedades básicas
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Category = product.Category;
            existingProduct.ImageUrl = product.ImageUrl;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.IsActive = product.IsActive;
            
            // Actualizar propiedades de trabajo
            existingProduct.WorkPriority = product.WorkPriority;
            existingProduct.RequiresUrgentWork = product.RequiresUrgentWork;
            existingProduct.WorkDueDate = product.WorkDueDate;
            existingProduct.EstimatedWorkHours = product.EstimatedWorkHours;
            existingProduct.AssignedUserId = product.AssignedUserId;
            existingProduct.WorkAssignedDate = product.WorkAssignedDate;
            existingProduct.WorkStatus = product.WorkStatus;
            existingProduct.WorkNotes = product.WorkNotes;
            existingProduct.WorkDifficultyLevel = product.WorkDifficultyLevel;
            existingProduct.WorkTags = product.WorkTags;
            
            existingProduct.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Elimina un producto por su ID.
        /// </summary>
        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Verifica si un producto existe por su ID.
        /// </summary>
        public async Task<bool> ProductExistsAsync(int id)
        {
            return await _context.Products.AnyAsync(p => p.Id == id);
        }

        /// <summary>
        /// Obtiene todas las categorías disponibles.
        /// </summary>
        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _context.Products
                .Where(p => p.IsActive)
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        /// <summary>
        /// Guarda los cambios en la base de datos.
        /// </summary>
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Aplica el ordenamiento a la consulta según los parámetros especificados.
        /// </summary>
        private IQueryable<Product> ApplySorting(IQueryable<Product> query, string sortBy, string sortDirection)
        {
            var isDescending = sortDirection?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "name" => isDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                "category" => isDescending ? query.OrderByDescending(p => p.Category) : query.OrderBy(p => p.Category),
                "price" => isDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                "stock" => isDescending ? query.OrderByDescending(p => p.Stock) : query.OrderBy(p => p.Stock),
                "createdat" => isDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
                "workpriority" => isDescending ? query.OrderByDescending(p => p.WorkPriority) : query.OrderBy(p => p.WorkPriority),
                "workduedate" => isDescending ? query.OrderByDescending(p => p.WorkDueDate) : query.OrderBy(p => p.WorkDueDate),
                "workstatus" => isDescending ? query.OrderByDescending(p => p.WorkStatus) : query.OrderBy(p => p.WorkStatus),
                "estimatedworkhours" => isDescending ? query.OrderByDescending(p => p.EstimatedWorkHours) : query.OrderBy(p => p.EstimatedWorkHours),
                "workassigneddate" => isDescending ? query.OrderByDescending(p => p.WorkAssignedDate) : query.OrderBy(p => p.WorkAssignedDate),
                _ => query.OrderBy(p => p.Name) // Ordenamiento por defecto
            };
        }

        /// <summary>
        /// Obtiene productos que requieren asignación de trabajo basándose en fechas límite y prioridad.
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsRequiringWorkAssignmentAsync(bool urgentOnly = false, int dueDateThreshold = 7)
        {
            var query = _context.Products.Where(p => p.IsActive);

            if (urgentOnly)
            {
                query = query.Where(p => p.RequiresUrgentWork);
            }
            else
            {
                // Productos sin asignar O con fechas límite cercanas O marcados como urgentes
                var thresholdDate = DateTime.UtcNow.AddDays(dueDateThreshold);
                query = query.Where(p => 
                    p.AssignedUserId == null ||
                    p.WorkStatus == null ||
                    p.WorkStatus == "Pending" ||
                    (p.WorkDueDate.HasValue && p.WorkDueDate.Value <= thresholdDate) ||
                    p.RequiresUrgentWork);
            }

            return await query
                .OrderByDescending(p => p.RequiresUrgentWork)
                .ThenBy(p => p.WorkDueDate ?? DateTime.MaxValue)
                .ThenByDescending(p => p.WorkPriority)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene productos ordenados por relevancia y prioridad de trabajo.
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsByWorkRelevanceAsync(int minPriority = 1, int maxResults = 50)
        {
            return await _context.Products
                .Where(p => p.IsActive && p.WorkPriority >= minPriority)
                .OrderByDescending(p => p.WorkPriority)
                .ThenByDescending(p => p.RequiresUrgentWork)
                .ThenBy(p => p.WorkDueDate ?? DateTime.MaxValue)
                .ThenByDescending(p => p.EstimatedWorkHours ?? 0)
                .Take(maxResults)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene productos pendientes de asignación ordenados por fechas límite.
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsPendingAssignmentByDateAsync()
        {
            return await _context.Products
                .Where(p => p.IsActive && 
                           (p.AssignedUserId == null || 
                            p.WorkStatus == null || 
                            p.WorkStatus == "Pending"))
                .OrderBy(p => p.WorkDueDate ?? DateTime.MaxValue)
                .ThenByDescending(p => p.RequiresUrgentWork)
                .ThenByDescending(p => p.WorkPriority)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene productos asignados a un usuario específico con filtros de trabajo.
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsAssignedToUserAsync(int userId, string? workStatus = null, bool includeCompleted = false)
        {
            var query = _context.Products
                .Where(p => p.IsActive && p.AssignedUserId == userId);

            if (!string.IsNullOrEmpty(workStatus))
            {
                query = query.Where(p => p.WorkStatus == workStatus);
            }

            if (!includeCompleted)
            {
                query = query.Where(p => p.WorkStatus != "Completed" && p.WorkStatus != "Cancelled");
            }

            return await query
                .OrderByDescending(p => p.RequiresUrgentWork)
                .ThenBy(p => p.WorkDueDate ?? DateTime.MaxValue)
                .ThenByDescending(p => p.WorkPriority)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene productos que requieren escalamiento basado en fechas vencidas.
        /// </summary>
        public async Task<IEnumerable<Product>> GetOverdueWorkItemsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.Products
                .Where(p => p.IsActive && 
                           p.WorkDueDate.HasValue && 
                           p.WorkDueDate.Value < now &&
                           p.WorkStatus != "Completed" && 
                           p.WorkStatus != "Cancelled")
                .OrderBy(p => p.WorkDueDate)
                .ThenByDescending(p => p.WorkPriority)
                .ToListAsync();
        }

        /// <summary>
        /// Actualiza masivamente el estado de trabajo de productos.
        /// </summary>
        public async Task<int> BulkUpdateWorkStatusAsync(IEnumerable<int> productIds, string newStatus, int? updatedBy = null)
        {
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToListAsync();

            var updatedCount = 0;
            foreach (var product in products)
            {
                product.WorkStatus = newStatus;
                product.UpdatedAt = DateTime.UtcNow;
                
                if (newStatus == "Completed")
                {
                    // Lógica adicional para productos completados
                    // Podrían agregarse logs o notificaciones aquí
                }
                
                updatedCount++;
            }

            await _context.SaveChangesAsync();
            return updatedCount;
        }

        /// <summary>
        /// Obtiene estadísticas de carga de trabajo por producto.
        /// </summary>
        public async Task<WorkStatistics> GetWorkStatisticsAsync()
        {
            var now = DateTime.UtcNow;
            var activeProducts = await _context.Products
                .Where(p => p.IsActive)
                .ToListAsync();

            var stats = new WorkStatistics
            {
                TotalAssignedProducts = activeProducts.Count(p => p.AssignedUserId.HasValue),
                PendingAssignmentProducts = activeProducts.Count(p => 
                    !p.AssignedUserId.HasValue || 
                    p.WorkStatus == null || 
                    p.WorkStatus == "Pending"),
                InProgressProducts = activeProducts.Count(p => p.WorkStatus == "InProgress"),
                CompletedProducts = activeProducts.Count(p => p.WorkStatus == "Completed"),
                OverdueProducts = activeProducts.Count(p => 
                    p.WorkDueDate.HasValue && 
                    p.WorkDueDate.Value < now && 
                    p.WorkStatus != "Completed" && 
                    p.WorkStatus != "Cancelled"),
                UrgentProducts = activeProducts.Count(p => p.RequiresUrgentWork),
                TotalEstimatedHours = activeProducts.Sum(p => p.EstimatedWorkHours ?? 0),
                AverageEstimatedHours = activeProducts.Any() ? 
                    activeProducts.Where(p => p.EstimatedWorkHours.HasValue).Average(p => p.EstimatedWorkHours ?? 0) : 0
            };

            // Productos por prioridad
            stats.ProductsByPriority = activeProducts
                .GroupBy(p => p.WorkPriority)
                .ToDictionary(g => g.Key, g => g.Count());

            // Productos por estado de trabajo
            stats.ProductsByWorkStatus = activeProducts
                .Where(p => !string.IsNullOrEmpty(p.WorkStatus))
                .GroupBy(p => p.WorkStatus!)
                .ToDictionary(g => g.Key, g => g.Count());

            return stats;
        }

        /// <summary>
        /// Obtiene productos altamente relevantes para evaluación de saturación de usuarios.
        /// </summary>
        public async Task<IEnumerable<Product>> GetHighlyRelevantProductsForSaturationAsync(int minRelevanceLevel = 7, bool includeAssignedOnly = true)
        {
            var query = _context.Products.Where(p => p.IsActive);

            if (includeAssignedOnly)
            {
                query = query.Where(p => p.AssignedUserId.HasValue);
            }

            var products = await query.ToListAsync();

            // Filtrar por nivel de relevancia usando método del modelo
            var relevantProducts = products
                .Where(p => p.CalculateRelevanceLevel() >= minRelevanceLevel)
                .OrderByDescending(p => p.CalculateRelevanceLevel())
                .ThenByDescending(p => p.RequiresUrgentWork)
                .ThenBy(p => p.WorkDueDate ?? DateTime.MaxValue);

            return relevantProducts;
        }

        /// <summary>
        /// Obtiene productos que contribuyen significativamente a la saturación de usuarios.
        /// </summary>
        public async Task<IEnumerable<Product>> GetHighSaturationContributorProductsAsync(decimal minContributionPercentage = 15.0m, decimal maxUserHours = 40.0m)
        {
            var assignedProducts = await _context.Products
                .Where(p => p.IsActive && 
                           p.AssignedUserId.HasValue && 
                           p.EstimatedWorkHours.HasValue)
                .ToListAsync();

            var contributorProducts = assignedProducts
                .Where(p => p.CalculateSaturationContribution(maxUserHours) >= minContributionPercentage)
                .OrderByDescending(p => p.CalculateSaturationContribution(maxUserHours))
                .ThenByDescending(p => p.WorkPriority);

            return contributorProducts;
        }

        /// <summary>
        /// Verifica y obtiene información de saturación para usuarios específicos basada en productos.
        /// </summary>
        public async Task<IEnumerable<UserSaturationData>> GetUserSaturationDataAsync(IEnumerable<int> userIds, decimal maxWorkloadHours = 40.0m)
        {
            var assignedProducts = await _context.Products
                .Where(p => p.IsActive && 
                           p.AssignedUserId.HasValue && 
                           userIds.Contains(p.AssignedUserId.Value))
                .ToListAsync();

            var userSaturationData = userIds.Select(userId =>
            {
                var userProducts = assignedProducts.Where(p => p.AssignedUserId == userId).ToList();
                
                if (!userProducts.Any())
                {
                    return new UserSaturationData
                    {
                        UserId = userId,
                        MaxWorkloadHours = maxWorkloadHours,
                        SaturationLevel = "No Data"
                    };
                }

                var totalWorkloadHours = userProducts.Sum(p => p.EstimatedWorkHours ?? 0);
                var saturationPercentage = maxWorkloadHours > 0 ? (totalWorkloadHours / maxWorkloadHours) * 100 : 0;
                var highlyRelevantCount = userProducts.Count(p => p.IsHighlyRelevantForSaturation());
                var criticalImpactCount = userProducts.Count(p => p.GetSaturationImpactLevel() == "Impacto Crítico");
                var totalRelevanceScore = userProducts.Sum(p => p.CalculateRelevanceLevel());
                var totalSaturationContribution = userProducts.Sum(p => p.CalculateSaturationContribution(maxWorkloadHours));

                return new UserSaturationData
                {
                    UserId = userId,
                    TotalWorkloadHours = totalWorkloadHours,
                    MaxWorkloadHours = maxWorkloadHours,
                    SaturationPercentage = saturationPercentage,
                    IsSaturated = saturationPercentage >= 100 || highlyRelevantCount >= 3 || criticalImpactCount >= 2,
                    AssignedProductsCount = userProducts.Count,
                    HighlyRelevantProductsCount = highlyRelevantCount,
                    CriticalImpactProductsCount = criticalImpactCount,
                    OverdueProductsCount = userProducts.Count(p => p.IsOverdueForSaturation()),
                    UrgentProductsCount = userProducts.Count(p => p.RequiresUrgentWork),
                    TotalRelevanceScore = totalRelevanceScore,
                    AverageProductRelevance = userProducts.Any() ? totalRelevanceScore / userProducts.Count : 0,
                    TotalSaturationContribution = totalSaturationContribution,
                    EarliestDueDate = userProducts.Where(p => p.WorkDueDate.HasValue).Min(p => p.WorkDueDate),
                    SaturationLevel = GetSaturationLevel(saturationPercentage),
                    TopContributorProducts = userProducts
                        .OrderByDescending(p => p.CalculateSaturationContribution(maxWorkloadHours))
                        .Take(5)
                };
            });

            return userSaturationData;
        }

        /// <summary>
        /// Obtiene productos asignados que están causando situaciones críticas de saturación.
        /// </summary>
        public async Task<IEnumerable<Product>> GetCriticalSaturationProductsAsync()
        {
            var assignedProducts = await _context.Products
                .Where(p => p.IsActive && p.AssignedUserId.HasValue)
                .ToListAsync();

            var criticalProducts = assignedProducts
                .Where(p => p.GetSaturationImpactLevel() == "Impacto Crítico" || 
                           (p.RequiresUrgentWork && p.IsOverdueForSaturation()) ||
                           p.CalculateRelevanceLevel() >= 9)
                .OrderByDescending(p => p.CalculateSaturationContribution())
                .ThenBy(p => p.WorkDueDate ?? DateTime.MaxValue);

            return criticalProducts;
        }

        /// <summary>
        /// Obtiene análisis de distribución de trabajo por usuario para detectar saturación.
        /// </summary>
        public async Task<WorkloadDistributionAnalysis> GetWorkloadDistributionAnalysisAsync(decimal maxWorkloadHours = 40.0m)
        {
            var assignedProducts = await _context.Products
                .Where(p => p.IsActive && p.AssignedUserId.HasValue)
                .ToListAsync();

            var unassignedCritical = await _context.Products
                .Where(p => p.IsActive && 
                           !p.AssignedUserId.HasValue && 
                           (p.RequiresUrgentWork || p.WorkPriority >= 8))
                .ToListAsync();

            var userWorkloads = assignedProducts
                .GroupBy(p => p.AssignedUserId.Value)
                .Select(g => new UserWorkloadInfo
                {
                    UserId = g.Key,
                    CurrentWorkloadHours = g.Sum(p => p.EstimatedWorkHours ?? 0),
                    AssignedProductsCount = g.Count(),
                    HighPriorityProductsCount = g.Count(p => p.WorkPriority >= 8),
                    OverdueProductsCount = g.Count(p => p.IsOverdueForSaturation()),
                    LastAssignmentDate = g.Max(p => p.WorkAssignedDate)
                })
                .ToList();

            // Calcular porcentajes y estados
            foreach (var workload in userWorkloads)
            {
                workload.WorkloadPercentage = maxWorkloadHours > 0 ? (workload.CurrentWorkloadHours / maxWorkloadHours) * 100 : 0;
                workload.AvailableCapacity = Math.Max(0, maxWorkloadHours - workload.CurrentWorkloadHours);
                workload.WorkloadStatus = GetWorkloadStatus(workload.WorkloadPercentage);
            }

            var saturatedCount = userWorkloads.Count(u => u.WorkloadPercentage >= 100);
            var overloadedCount = userWorkloads.Count(u => u.WorkloadPercentage >= 120);
            var availableCount = userWorkloads.Count(u => u.WorkloadPercentage < 80);
            var averageWorkload = userWorkloads.Any() ? userWorkloads.Average(u => u.CurrentWorkloadHours) : 0;
            var totalCapacity = userWorkloads.Count * maxWorkloadHours;
            var totalUsed = userWorkloads.Sum(u => u.CurrentWorkloadHours);
            var efficiency = totalCapacity > 0 ? (totalUsed / totalCapacity) * 100 : 0;

            // Calcular desviación estándar
            var variance = userWorkloads.Any() ? 
                userWorkloads.Average(u => Math.Pow((double)(u.CurrentWorkloadHours - averageWorkload), 2)) : 0;
            var standardDeviation = (decimal)Math.Sqrt(variance);

            // Generar recomendaciones de rebalance
            var rebalanceRecommendations = GenerateRebalanceRecommendations(userWorkloads, maxWorkloadHours);

            return new WorkloadDistributionAnalysis
            {
                MaxWorkloadHours = maxWorkloadHours,
                TotalActiveUsers = userWorkloads.Count,
                SaturatedUsersCount = saturatedCount,
                AvailableUsersCount = availableCount,
                OverloadedUsersCount = overloadedCount,
                AverageWorkloadPerUser = averageWorkload,
                SystemEfficiency = efficiency,
                WorkloadStandardDeviation = standardDeviation,
                UserWorkloads = userWorkloads.OrderByDescending(u => u.WorkloadPercentage),
                UnassignedCriticalProducts = unassignedCritical,
                RebalanceRecommendations = rebalanceRecommendations,
                OverallSystemHealth = GetSystemHealth(efficiency, saturatedCount, userWorkloads.Count),
                AnalysisTimestamp = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Obtiene recomendaciones de productos para redistribución basada en saturación.
        /// </summary>
        public async Task<IEnumerable<Product>> GetProductsForRedistributionAsync(IEnumerable<int> saturatedUserIds, IEnumerable<int> availableUserIds)
        {
            var redistributionCandidates = await _context.Products
                .Where(p => p.IsActive && 
                           p.AssignedUserId.HasValue && 
                           saturatedUserIds.Contains(p.AssignedUserId.Value))
                .ToListAsync();

            // Priorizar productos con menor impacto en saturación para redistribuir
            var recommendedProducts = redistributionCandidates
                .OrderBy(p => p.WorkPriority) // Menor prioridad primero
                .ThenByDescending(p => p.WorkDueDate ?? DateTime.MinValue) // Fechas más lejanas primero
                .ThenBy(p => p.CalculateSaturationContribution()) // Menor contribución primero
                .ThenBy(p => p.RequiresUrgentWork ? 1 : 0); // No urgentes primero

            return recommendedProducts;
        }

        // Métodos auxiliares privados
        private string GetSaturationLevel(decimal saturationPercentage)
        {
            return saturationPercentage switch
            {
                >= 150 => "Crítico",
                >= 120 => "Alto",
                >= 100 => "Saturado",
                >= 80 => "Casi Saturado",
                >= 60 => "Moderado",
                >= 40 => "Normal",
                _ => "Bajo"
            };
        }

        private string GetWorkloadStatus(decimal workloadPercentage)
        {
            return workloadPercentage switch
            {
                >= 120 => "Overloaded",
                >= 100 => "Saturated",
                >= 80 => "Normal",
                >= 40 => "Normal",
                _ => "Underloaded"
            };
        }

        private string GetSystemHealth(decimal efficiency, int saturatedCount, int totalUsers)
        {
            if (saturatedCount == 0 && efficiency >= 80 && efficiency <= 95)
                return "Excellent";
            else if (saturatedCount <= totalUsers * 0.2m && efficiency >= 70)
                return "Good";
            else if (saturatedCount <= totalUsers * 0.4m && efficiency >= 60)
                return "Warning";
            else
                return "Critical";
        }

        private IEnumerable<WorkloadRebalanceRecommendation> GenerateRebalanceRecommendations(
            List<UserWorkloadInfo> userWorkloads, decimal maxWorkloadHours)
        {
            var recommendations = new List<WorkloadRebalanceRecommendation>();
            var overloadedUsers = userWorkloads.Where(u => u.WorkloadPercentage >= 120).ToList();
            var availableUsers = userWorkloads.Where(u => u.WorkloadPercentage < 80).OrderBy(u => u.WorkloadPercentage).ToList();

            foreach (var overloadedUser in overloadedUsers)
            {
                var excessHours = overloadedUser.CurrentWorkloadHours - maxWorkloadHours;
                var targetUser = availableUsers.FirstOrDefault(u => u.AvailableCapacity >= excessHours * 0.5m);

                if (targetUser != null)
                {
                    var transferHours = Math.Min(excessHours, targetUser.AvailableCapacity);
                    
                    recommendations.Add(new WorkloadRebalanceRecommendation
                    {
                        FromUserId = overloadedUser.UserId,
                        ToUserId = targetUser.UserId,
                        EstimatedHoursToTransfer = transferHours,
                        Priority = overloadedUser.OverdueProductsCount > 0 ? "High" : "Medium",
                        Reason = $"Usuario {overloadedUser.UserId} sobrecargado ({overloadedUser.WorkloadPercentage:F1}%), transferir a usuario {targetUser.UserId}",
                        ImpactScore = CalculateRebalanceImpactScore(overloadedUser, targetUser, transferHours),
                        RecommendationDate = DateTime.UtcNow
                    });
                }
            }

            return recommendations.OrderByDescending(r => r.ImpactScore);
        }

        private decimal CalculateRebalanceImpactScore(UserWorkloadInfo from, UserWorkloadInfo to, decimal transferHours)
        {
            var fromOverload = Math.Max(0, from.WorkloadPercentage - 100);
            var toAvailability = Math.Max(0, 100 - to.WorkloadPercentage);
            var urgencyBonus = from.OverdueProductsCount * 10;
            
            return fromOverload + toAvailability + urgencyBonus + transferHours;
        }

        /// <summary>
        /// Obtiene productos pendientes ordenados inteligentemente para gestión de listas.
        /// Implementa función que mantenga organizada la lista de ítems pendientes de usuarios.
        /// </summary>
        public async Task<IEnumerable<Product>> GetPendingProductsWithListManagementAsync(int maxResults = 100, bool includePartiallyAssigned = true)
        {
            var query = _context.Products
                .Where(p => p.IsActive)
                .AsEnumerable() // Cambiar a LINQ to Objects para usar métodos personalizados
                .Where(p => p.ShouldMaintainInPendingList());

            if (!includePartiallyAssigned)
            {
                query = query.Where(p => !p.AssignedUserId.HasValue);
            }

            var orderedProducts = query
                .OrderByDescending(p => p.CalculatePendingItemOrderingScore())
                .ThenBy(p => p.WorkDueDate ?? DateTime.MaxValue)
                .ThenByDescending(p => p.WorkPriority)
                .Take(maxResults);

            return orderedProducts;
        }

        /// <summary>
        /// Obtiene estadísticas de gestión de listas de productos pendientes.
        /// Proporciona métricas para manejo eficiente de listas después de asignaciones.
        /// </summary>
        public async Task<PendingListManagementStats> GetPendingListManagementStatsAsync()
        {
            var allActiveProducts = await _context.Products
                .Where(p => p.IsActive)
                .ToListAsync();

            var pendingProducts = allActiveProducts.Where(p => p.ShouldMaintainInPendingList()).ToList();
            var assignedProducts = allActiveProducts.Where(p => p.AssignedUserId.HasValue).ToList();
            var completedProducts = allActiveProducts.Where(p => p.WorkStatus == "Completed").ToList();

            var stats = new PendingListManagementStats
            {
                TotalActiveProducts = allActiveProducts.Count,
                ProductsInPendingList = pendingProducts.Count,
                AssignedProducts = assignedProducts.Count,
                CompletedProducts = completedProducts.Count,
                OverdueProducts = pendingProducts.Count(p => p.WorkDueDate.HasValue && p.WorkDueDate.Value < DateTime.UtcNow),
                UrgentProducts = pendingProducts.Count(p => p.RequiresUrgentWork),
                ProductsByCategory = pendingProducts.GroupBy(p => p.Category).ToDictionary(g => g.Key, g => g.Count()),
                ProductsByPriority = pendingProducts.GroupBy(p => p.WorkPriority).ToDictionary(g => g.Key, g => g.Count()),
                ProductsByAssignmentCategory = pendingProducts.GroupBy(p => p.GetPendingItemAssignmentCategory()).ToDictionary(g => g.Key, g => g.Count()),
                AverageOrderingScore = pendingProducts.Any() ? pendingProducts.Average(p => p.CalculatePendingItemOrderingScore()) : 0,
                TotalEstimatedHours = pendingProducts.Sum(p => p.EstimatedWorkHours ?? 0),
                CalculatedAt = DateTime.UtcNow
            };

            return stats;
        }

        /// <summary>
        /// Actualiza el estado de múltiples productos para gestión eficiente de listas.
        /// Mantiene sincronizadas las listas después de operaciones de asignación masiva.
        /// </summary>
        public async Task<int> BulkUpdateProductsForListManagementAsync(IEnumerable<ProductListUpdateOperation> operations)
        {
            if (!operations.Any()) return 0;

            var updatedCount = 0;
            
            foreach (var operation in operations)
            {
                var product = await _context.Products.FindAsync(operation.ProductId);
                if (product != null && product.IsActive)
                {
                    product.UpdateItemStatusForListManagement(
                        operation.NewAssignedUserId,
                        operation.NewWorkStatus,
                        operation.NewDueDate);
                    
                    updatedCount++;
                }
            }

            if (updatedCount > 0)
            {
                await _context.SaveChangesAsync();
            }

            return updatedCount;
        }

        /// <summary>
        /// Aplica el ordenamiento a la consulta según los parámetros especificados.
        /// </summary>
        private IQueryable<Product> ApplySorting(IQueryable<Product> query, string sortBy, string sortDirection)
        {
            var isDescending = sortDirection?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "name" => isDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                "category" => isDescending ? query.OrderByDescending(p => p.Category) : query.OrderBy(p => p.Category),
                "price" => isDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                "stock" => isDescending ? query.OrderByDescending(p => p.Stock) : query.OrderBy(p => p.Stock),
                "createdat" => isDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
                "workpriority" => isDescending ? query.OrderByDescending(p => p.WorkPriority) : query.OrderBy(p => p.WorkPriority),
                "workduedate" => isDescending ? query.OrderByDescending(p => p.WorkDueDate) : query.OrderBy(p => p.WorkDueDate),
                "workstatus" => isDescending ? query.OrderByDescending(p => p.WorkStatus) : query.OrderBy(p => p.WorkStatus),
                "estimatedworkhours" => isDescending ? query.OrderByDescending(p => p.EstimatedWorkHours) : query.OrderBy(p => p.EstimatedWorkHours),
                "workassigneddate" => isDescending ? query.OrderByDescending(p => p.WorkAssignedDate) : query.OrderBy(p => p.WorkAssignedDate),
                _ => query.OrderBy(p => p.Name) // Ordenamiento por defecto
            };
        }
    }
}
