using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Services
{
    /// <summary>
    /// Implementación del servicio de evaluación de saturación de usuarios.
    /// Determina la saturación basada en carga de trabajo, fechas límite y prioridades.
    /// </summary>
    public class UserSaturationService : IUserSaturationService
    {
        private readonly ProductDbContext _context;
        private readonly ILogger<UserSaturationService> _logger;

        public UserSaturationService(ProductDbContext context, ILogger<UserSaturationService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Evalúa si un usuario está saturado basado en la carga de trabajo actual.
        /// </summary>
        public async Task<bool> IsUserSaturatedAsync(int userId, decimal maxWorkloadHours = 40.0m)
        {
            if (userId <= 0) return false;

            try
            {
                var currentWorkload = await GetUserWorkloadHoursAsync(userId);
                var isSaturated = currentWorkload >= maxWorkloadHours;

                _logger.LogInformation("Usuario {UserId} evaluado - Carga: {Workload}h, Límite: {Limit}h, Saturado: {IsSaturated}",
                    userId, currentWorkload, maxWorkloadHours, isSaturated);

                return isSaturated;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al evaluar saturación del usuario {UserId}", userId);
                return false;
            }
        }

        /// <summary>
        /// Obtiene la carga de trabajo actual de un usuario en horas.
        /// </summary>
        public async Task<decimal> GetUserWorkloadHoursAsync(int userId)
        {
            if (userId <= 0) return 0;

            try
            {
                var totalHours = await _context.Products
                    .Where(p => p.AssignedUserId == userId &&
                               p.IsActive &&
                               p.WorkStatus != "Completed" &&
                               p.WorkStatus != "Cancelled")
                    .SumAsync(p => p.EstimatedWorkHours ?? 0);

                return totalHours;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener carga de trabajo del usuario {UserId}", userId);
                return 0;
            }
        }

        /// <summary>
        /// Obtiene todos los usuarios saturados en el sistema.
        /// </summary>
        public async Task<IEnumerable<UserSaturationInfo>> GetSaturatedUsersAsync(decimal maxWorkloadHours = 40.0m)
        {
            try
            {
                var assignedProducts = await _context.Products
                    .Where(p => p.AssignedUserId.HasValue && p.IsActive)
                    .ToListAsync();

                var userSaturations = assignedProducts
                    .GroupBy(p => p.AssignedUserId)
                    .Select(g => new
                    {
                        UserId = g.Key!.Value,
                        Products = g.ToList()
                    })
                    .Select(x => new UserSaturationInfo
                    {
                        UserId = x.UserId,
                        CurrentWorkloadHours = x.Products
                            .Where(p => p.WorkStatus != "Completed" && p.WorkStatus != "Cancelled")
                            .Sum(p => p.EstimatedWorkHours ?? 0),
                        MaxWorkloadHours = maxWorkloadHours,
                        AssignedProductsCount = x.Products.Count(p => p.WorkStatus != "Completed" && p.WorkStatus != "Cancelled"),
                        UrgentProductsCount = x.Products.Count(p => p.RequiresUrgentWork),
                        OverdueProductsCount = x.Products.Count(p => p.WorkDueDate.HasValue && p.WorkDueDate.Value < DateTime.UtcNow && p.WorkStatus != "Completed"),
                        EarliestDueDate = x.Products.Where(p => p.WorkDueDate.HasValue).Min(p => p.WorkDueDate),
                        AveragePriority = x.Products.Any() ? x.Products.Average(p => p.WorkPriority) : 0
                    })
                    .Where(u => u.CurrentWorkloadHours >= maxWorkloadHours)
                    .ToList();

                // Calcular porcentajes y niveles
                foreach (var user in userSaturations)
                {
                    user.SaturationPercentage = maxWorkloadHours > 0 ? (user.CurrentWorkloadHours / maxWorkloadHours) * 100 : 0;
                    user.SaturationLevel = GetSaturationLevel(user.SaturationPercentage);
                }

                return userSaturations.OrderByDescending(u => u.SaturationPercentage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuarios saturados");
                return new List<UserSaturationInfo>();
            }
        }

        /// <summary>
        /// Obtiene usuarios disponibles para asignación adicional.
        /// </summary>
        public async Task<IEnumerable<UserAvailabilityInfo>> GetAvailableUsersAsync(decimal maxWorkloadHours = 40.0m, decimal minAvailableHours = 1.0m)
        {
            try
            {
                // Obtener todos los usuarios activos (simulado con IDs 1-10)
                var allUserIds = Enumerable.Range(1, 10);
                var availableUsers = new List<UserAvailabilityInfo>();

                foreach (var userId in allUserIds)
                {
                    var currentWorkload = await GetUserWorkloadHoursAsync(userId);
                    var availableHours = Math.Max(0, maxWorkloadHours - currentWorkload);

                    if (availableHours >= minAvailableHours)
                    {
                        var assignedProducts = await _context.Products
                            .Where(p => p.AssignedUserId == userId && p.IsActive)
                            .ToListAsync();

                        var availabilityInfo = new UserAvailabilityInfo
                        {
                            UserId = userId,
                            CurrentWorkloadHours = currentWorkload,
                            AvailableHours = availableHours,
                            AvailabilityPercentage = maxWorkloadHours > 0 ? (availableHours / maxWorkloadHours) * 100 : 0,
                            AssignedProductsCount = assignedProducts.Count(p => p.WorkStatus != "Completed" && p.WorkStatus != "Cancelled"),
                            LastAssignmentDate = assignedProducts.Max(p => p.WorkAssignedDate)
                        };

                        availabilityInfo.AvailabilityLevel = GetAvailabilityLevel(availabilityInfo.AvailabilityPercentage);
                        availableUsers.Add(availabilityInfo);
                    }
                }

                return availableUsers.OrderByDescending(u => u.AvailableHours);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuarios disponibles");
                return new List<UserAvailabilityInfo>();
            }
        }

        /// <summary>
        /// Calcula el nivel de saturación de un usuario (0-100%).
        /// </summary>
        public async Task<decimal> GetUserSaturationPercentageAsync(int userId, decimal maxWorkloadHours = 40.0m)
        {
            if (userId <= 0 || maxWorkloadHours <= 0) return 0;

            try
            {
                var currentWorkload = await GetUserWorkloadHoursAsync(userId);
                return (currentWorkload / maxWorkloadHours) * 100;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al calcular porcentaje de saturación del usuario {UserId}", userId);
                return 0;
            }
        }

        /// <summary>
        /// Obtiene recomendaciones de redistribución de carga de trabajo.
        /// </summary>
        public async Task<IEnumerable<WorkloadRecommendation>> GetWorkloadRedistributionRecommendationsAsync(decimal maxWorkloadHours = 40.0m)
        {
            try
            {
                var saturatedUsers = await GetSaturatedUsersAsync(maxWorkloadHours);
                var availableUsers = await GetAvailableUsersAsync(maxWorkloadHours);
                var recommendations = new List<WorkloadRecommendation>();

                foreach (var saturatedUser in saturatedUsers)
                {
                    var overloadHours = saturatedUser.CurrentWorkloadHours - maxWorkloadHours;
                    var suitableUsers = availableUsers
                        .Where(u => u.AvailableHours >= overloadHours * 0.5m) // Al menos 50% de la sobrecarga
                        .OrderByDescending(u => u.AvailableHours)
                        .Take(3); // Top 3 candidatos

                    foreach (var availableUser in suitableUsers)
                    {
                        var transferHours = Math.Min(overloadHours, availableUser.AvailableHours);
                        
                        // Obtener productos transferibles
                        var transferableProducts = await GetTransferableProducts(saturatedUser.UserId, transferHours);
                        
                        if (transferableProducts.Any())
                        {
                            var recommendation = new WorkloadRecommendation
                            {
                                FromUserId = saturatedUser.UserId,
                                ToUserId = availableUser.UserId,
                                RecommendedHoursToTransfer = transferHours,
                                Priority = GetRecommendationPriority(saturatedUser, overloadHours),
                                Reason = GetRecommendationReason(saturatedUser, availableUser, overloadHours),
                                SuggestedProductIds = transferableProducts.Select(p => p.Id),
                                ImpactScore = CalculateImpactScore(saturatedUser, availableUser, transferHours)
                            };

                            recommendations.Add(recommendation);
                        }
                    }
                }

                return recommendations.OrderByDescending(r => r.ImpactScore).Take(10);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener recomendaciones de redistribución");
                return new List<WorkloadRecommendation>();
            }
        }

        /// <summary>
        /// Evalúa si es seguro asignar trabajo adicional a un usuario.
        /// </summary>
        public async Task<bool> CanAssignAdditionalWorkAsync(int userId, decimal additionalHours, decimal maxWorkloadHours = 40.0m)
        {
            if (userId <= 0 || additionalHours <= 0) return false;

            try
            {
                var currentWorkload = await GetUserWorkloadHoursAsync(userId);
                var projectedWorkload = currentWorkload + additionalHours;
                
                var canAssign = projectedWorkload <= maxWorkloadHours;
                
                _logger.LogInformation("Evaluación de asignación adicional - Usuario: {UserId}, Actual: {Current}h, Adicional: {Additional}h, Proyectado: {Projected}h, Puede asignar: {CanAssign}",
                    userId, currentWorkload, additionalHours, projectedWorkload, canAssign);
                
                return canAssign;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al evaluar asignación adicional para usuario {UserId}", userId);
                return false;
            }
        }

        /// <summary>
        /// Obtiene estadísticas generales de saturación del sistema.
        /// </summary>
        public async Task<SystemSaturationStats> GetSystemSaturationStatsAsync(decimal maxWorkloadHours = 40.0m)
        {
            try
            {
                var saturatedUsers = await GetSaturatedUsersAsync(maxWorkloadHours);
                var availableUsers = await GetAvailableUsersAsync(maxWorkloadHours);
                var allProducts = await _context.Products.Where(p => p.IsActive).ToListAsync();
                
                var totalActiveUsers = saturatedUsers.Count() + availableUsers.Count();
                var totalWorkloadHours = saturatedUsers.Sum(u => u.CurrentWorkloadHours) + 
                                       availableUsers.Sum(u => u.CurrentWorkloadHours);
                var totalCapacityHours = totalActiveUsers * maxWorkloadHours;
                
                var stats = new SystemSaturationStats
                {
                    TotalActiveUsers = totalActiveUsers,
                    SaturatedUsersCount = saturatedUsers.Count(),
                    AvailableUsersCount = availableUsers.Count(),
                    AverageSystemSaturation = totalActiveUsers > 0 ? 
                        saturatedUsers.Average(u => u.SaturationPercentage) : 0,
                    SystemEfficiency = totalCapacityHours > 0 ? 
                        (totalWorkloadHours / totalCapacityHours) * 100 : 0,
                    TotalWorkloadHours = totalWorkloadHours,
                    TotalCapacityHours = totalCapacityHours,
                    TotalAssignedProducts = allProducts.Count(p => p.AssignedUserId.HasValue),
                    TotalUrgentProducts = allProducts.Count(p => p.RequiresUrgentWork),
                    TotalOverdueProducts = allProducts.Count(p => p.WorkDueDate.HasValue && 
                                                            p.WorkDueDate.Value < DateTime.UtcNow && 
                                                            p.WorkStatus != "Completed")
                };
                
                stats.OverallSystemHealth = GetSystemHealthLevel(stats);
                
                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas de saturación del sistema");
                return new SystemSaturationStats();
            }
        }

        // Métodos auxiliares privados
        private string GetSaturationLevel(decimal saturationPercentage)
        {
            return saturationPercentage switch
            {
                >= 150 => "Critical",
                >= 120 => "High",
                >= 100 => "Medium",
                _ => "Low"
            };
        }

        private string GetAvailabilityLevel(decimal availabilityPercentage)
        {
            return availabilityPercentage switch
            {
                >= 70 => "High",
                >= 30 => "Medium",
                _ => "Low"
            };
        }

        private async Task<IEnumerable<Product>> GetTransferableProducts(int userId, decimal targetHours)
        {
            var userProducts = await _context.Products
                .Where(p => p.AssignedUserId == userId && 
                           p.IsActive && 
                           p.WorkStatus != "Completed" && 
                           p.WorkStatus != "Cancelled")
                .OrderBy(p => p.WorkPriority) // Transferir primero los de menor prioridad
                .ThenByDescending(p => p.WorkDueDate) // Luego los con fechas más lejanas
                .ToListAsync();

            var transferableProducts = new List<Product>();
            decimal accumulatedHours = 0;

            foreach (var product in userProducts)
            {
                if (accumulatedHours >= targetHours) break;
                
                transferableProducts.Add(product);
                accumulatedHours += product.EstimatedWorkHours ?? 0;
            }

            return transferableProducts;
        }

        private string GetRecommendationPriority(UserSaturationInfo saturatedUser, decimal overloadHours)
        {
            if (saturatedUser.UrgentProductsCount > 0 || overloadHours > 20)
                return "High";
            else if (saturatedUser.OverdueProductsCount > 0 || overloadHours > 10)
                return "Medium";
            else
                return "Low";
        }

        private string GetRecommendationReason(UserSaturationInfo saturatedUser, UserAvailabilityInfo availableUser, decimal overloadHours)
        {
            var reasons = new List<string>();
            
            if (saturatedUser.SaturationPercentage > 150)
                reasons.Add("usuario críticamente saturado");
            else if (saturatedUser.SaturationPercentage > 120)
                reasons.Add("usuario altamente saturado");
            
            if (saturatedUser.UrgentProductsCount > 0)
                reasons.Add($"{saturatedUser.UrgentProductsCount} productos urgentes");
            
            if (saturatedUser.OverdueProductsCount > 0)
                reasons.Add($"{saturatedUser.OverdueProductsCount} productos vencidos");
            
            if (availableUser.AvailabilityPercentage > 70)
                reasons.Add("usuario objetivo muy disponible");
            
            return reasons.Any() ? string.Join(", ", reasons) : "optimización de distribución";
        }

        private decimal CalculateImpactScore(UserSaturationInfo saturatedUser, UserAvailabilityInfo availableUser, decimal transferHours)
        {
            decimal score = 0;
            
            // Factor de saturación del usuario origen
            score += saturatedUser.SaturationPercentage * 0.4m;
            
            // Factor de disponibilidad del usuario destino
            score += availableUser.AvailabilityPercentage * 0.3m;
            
            // Factor de horas a transferir
            score += transferHours * 0.2m;
            
            // Bonificaciones por urgencia
            if (saturatedUser.UrgentProductsCount > 0)
                score += saturatedUser.UrgentProductsCount * 10;
            
            if (saturatedUser.OverdueProductsCount > 0)
                score += saturatedUser.OverdueProductsCount * 15;
            
            return Math.Min(score, 1000); // Máximo 1000 puntos
        }

        private string GetSystemHealthLevel(SystemSaturationStats stats)
        {
            if (stats.SaturatedUsersCount == 0 && stats.SystemEfficiency >= 80)
                return "Excellent";
            else if (stats.SaturatedUsersCount <= stats.TotalActiveUsers * 0.2m && stats.SystemEfficiency >= 70)
                return "Good";
            else if (stats.SaturatedUsersCount <= stats.TotalActiveUsers * 0.4m && stats.SystemEfficiency >= 60)
                return "Warning";
            else
                return "Critical";
        }
    }
}

