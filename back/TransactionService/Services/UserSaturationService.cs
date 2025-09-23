using Microsoft.EntityFrameworkCore;
using TransactionService.Data;
using TransactionService.Models;

namespace TransactionService.Services
{
    /// <summary>
    /// Implementación del servicio de evaluación de saturación de usuarios para procesamiento de transacciones.
    /// Determina la saturación basada en carga de procesamiento, fechas límite y prioridades.
    /// </summary>
    public class UserSaturationService : IUserSaturationService
    {
        private readonly TransactionDbContext _context;
        private readonly ILogger<UserSaturationService> _logger;

        public UserSaturationService(TransactionDbContext context, ILogger<UserSaturationService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Evalúa si un usuario está saturado basado en la carga de procesamiento de transacciones.
        /// </summary>
        public async Task<bool> IsUserSaturatedAsync(int userId, decimal maxProcessingHours = 40.0m)
        {
            if (userId <= 0) return false;

            try
            {
                var currentWorkload = await GetUserProcessingWorkloadHoursAsync(userId);
                var isSaturated = currentWorkload >= maxProcessingHours;

                _logger.LogInformation("Usuario {UserId} evaluado para procesamiento - Carga: {Workload}h, Límite: {Limit}h, Saturado: {IsSaturated}",
                    userId, currentWorkload, maxProcessingHours, isSaturated);

                return isSaturated;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al evaluar saturación de procesamiento del usuario {UserId}", userId);
                return false;
            }
        }

        /// <summary>
        /// Obtiene la carga de procesamiento actual de un usuario en horas.
        /// </summary>
        public async Task<decimal> GetUserProcessingWorkloadHoursAsync(int userId)
        {
            if (userId <= 0) return 0;

            try
            {
                var totalProcessingHours = await _context.Transactions
                    .Where(t => t.AssignedUserId == userId &&
                               t.ProcessingStatus != "Completed" &&
                               t.ProcessingStatus != "Cancelled")
                    .SumAsync(t => t.EstimatedProcessingHours ?? 0);

                return totalProcessingHours;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener carga de procesamiento del usuario {UserId}", userId);
                return 0;
            }
        }

        /// <summary>
        /// Obtiene todos los usuarios saturados en el sistema de transacciones.
        /// </summary>
        public async Task<IEnumerable<UserProcessingSaturationInfo>> GetSaturatedUsersAsync(decimal maxProcessingHours = 40.0m)
        {
            try
            {
                var assignedTransactions = await _context.Transactions
                    .Where(t => t.AssignedUserId.HasValue)
                    .ToListAsync();

                var userSaturations = assignedTransactions
                    .GroupBy(t => t.AssignedUserId)
                    .Select(g => new
                    {
                        UserId = g.Key!.Value,
                        Transactions = g.ToList()
                    })
                    .Select(x => new UserProcessingSaturationInfo
                    {
                        UserId = x.UserId,
                        CurrentProcessingHours = x.Transactions
                            .Where(t => t.ProcessingStatus != "Completed" && t.ProcessingStatus != "Cancelled")
                            .Sum(t => t.EstimatedProcessingHours ?? 0),
                        MaxProcessingHours = maxProcessingHours,
                        AssignedTransactionsCount = x.Transactions.Count(t => t.ProcessingStatus != "Completed" && t.ProcessingStatus != "Cancelled"),
                        UrgentTransactionsCount = x.Transactions.Count(t => t.RequiresUrgentProcessing),
                        OverdueTransactionsCount = x.Transactions.Count(t => t.IsOverdue()),
                        EarliestProcessingDueDate = x.Transactions.Where(t => t.ProcessingDueDate.HasValue).Min(t => t.ProcessingDueDate),
                        AverageProcessingPriority = x.Transactions.Any() ? x.Transactions.Average(t => t.ProcessingPriority) : 0
                    })
                    .Where(u => u.CurrentProcessingHours >= maxProcessingHours)
                    .ToList();

                // Calcular porcentajes y niveles
                foreach (var user in userSaturations)
                {
                    user.SaturationPercentage = maxProcessingHours > 0 ? (user.CurrentProcessingHours / maxProcessingHours) * 100 : 0;
                    user.SaturationLevel = GetSaturationLevel(user.SaturationPercentage);
                }

                return userSaturations.OrderByDescending(u => u.SaturationPercentage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuarios saturados en procesamiento");
                return new List<UserProcessingSaturationInfo>();
            }
        }

        /// <summary>
        /// Obtiene usuarios disponibles para asignación adicional de procesamiento.
        /// </summary>
        public async Task<IEnumerable<UserProcessingAvailabilityInfo>> GetAvailableUsersAsync(decimal maxProcessingHours = 40.0m, decimal minAvailableHours = 1.0m)
        {
            try
            {
                // Obtener todos los usuarios activos (simulado con IDs 1-10)
                var allUserIds = Enumerable.Range(1, 10);
                var availableUsers = new List<UserProcessingAvailabilityInfo>();

                foreach (var userId in allUserIds)
                {
                    var currentWorkload = await GetUserProcessingWorkloadHoursAsync(userId);
                    var availableHours = Math.Max(0, maxProcessingHours - currentWorkload);

                    if (availableHours >= minAvailableHours)
                    {
                        var assignedTransactions = await _context.Transactions
                            .Where(t => t.AssignedUserId == userId)
                            .ToListAsync();

                        var availabilityInfo = new UserProcessingAvailabilityInfo
                        {
                            UserId = userId,
                            CurrentProcessingHours = currentWorkload,
                            AvailableProcessingHours = availableHours,
                            AvailabilityPercentage = maxProcessingHours > 0 ? (availableHours / maxProcessingHours) * 100 : 0,
                            AssignedTransactionsCount = assignedTransactions.Count(t => t.ProcessingStatus != "Completed" && t.ProcessingStatus != "Cancelled"),
                            LastProcessingAssignmentDate = assignedTransactions.Max(t => t.ProcessingAssignedDate)
                        };

                        availabilityInfo.AvailabilityLevel = GetAvailabilityLevel(availabilityInfo.AvailabilityPercentage);
                        availableUsers.Add(availabilityInfo);
                    }
                }

                return availableUsers.OrderByDescending(u => u.AvailableProcessingHours);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuarios disponibles para procesamiento");
                return new List<UserProcessingAvailabilityInfo>();
            }
        }

        /// <summary>
        /// Calcula el nivel de saturación de procesamiento de un usuario (0-100%).
        /// </summary>
        public async Task<decimal> GetUserProcessingSaturationPercentageAsync(int userId, decimal maxProcessingHours = 40.0m)
        {
            if (userId <= 0 || maxProcessingHours <= 0) return 0;

            try
            {
                var currentWorkload = await GetUserProcessingWorkloadHoursAsync(userId);
                return (currentWorkload / maxProcessingHours) * 100;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al calcular porcentaje de saturación de procesamiento del usuario {UserId}", userId);
                return 0;
            }
        }

        /// <summary>
        /// Obtiene recomendaciones de redistribución de carga de procesamiento.
        /// </summary>
        public async Task<IEnumerable<ProcessingWorkloadRecommendation>> GetProcessingWorkloadRedistributionRecommendationsAsync(decimal maxProcessingHours = 40.0m)
        {
            try
            {
                var saturatedUsers = await GetSaturatedUsersAsync(maxProcessingHours);
                var availableUsers = await GetAvailableUsersAsync(maxProcessingHours);
                var recommendations = new List<ProcessingWorkloadRecommendation>();

                foreach (var saturatedUser in saturatedUsers)
                {
                    var overloadHours = saturatedUser.CurrentProcessingHours - maxProcessingHours;
                    var suitableUsers = availableUsers
                        .Where(u => u.AvailableProcessingHours >= overloadHours * 0.5m) // Al menos 50% de la sobrecarga
                        .OrderByDescending(u => u.AvailableProcessingHours)
                        .Take(3); // Top 3 candidatos

                    foreach (var availableUser in suitableUsers)
                    {
                        var transferHours = Math.Min(overloadHours, availableUser.AvailableProcessingHours);
                        
                        // Obtener transacciones transferibles
                        var transferableTransactions = await GetTransferableTransactions(saturatedUser.UserId, transferHours);
                        
                        if (transferableTransactions.Any())
                        {
                            var recommendation = new ProcessingWorkloadRecommendation
                            {
                                FromUserId = saturatedUser.UserId,
                                ToUserId = availableUser.UserId,
                                RecommendedProcessingHoursToTransfer = transferHours,
                                Priority = GetRecommendationPriority(saturatedUser, overloadHours),
                                Reason = GetRecommendationReason(saturatedUser, availableUser, overloadHours),
                                SuggestedTransactionIds = transferableTransactions.Select(t => t.Id),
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
                _logger.LogError(ex, "Error al obtener recomendaciones de redistribución de procesamiento");
                return new List<ProcessingWorkloadRecommendation>();
            }
        }

        /// <summary>
        /// Evalúa si es seguro asignar procesamiento adicional a un usuario.
        /// </summary>
        public async Task<bool> CanAssignAdditionalProcessingAsync(int userId, decimal additionalProcessingHours, decimal maxProcessingHours = 40.0m)
        {
            if (userId <= 0 || additionalProcessingHours <= 0) return false;

            try
            {
                var currentWorkload = await GetUserProcessingWorkloadHoursAsync(userId);
                var projectedWorkload = currentWorkload + additionalProcessingHours;
                
                var canAssign = projectedWorkload <= maxProcessingHours;
                
                _logger.LogInformation("Evaluación de asignación adicional de procesamiento - Usuario: {UserId}, Actual: {Current}h, Adicional: {Additional}h, Proyectado: {Projected}h, Puede asignar: {CanAssign}",
                    userId, currentWorkload, additionalProcessingHours, projectedWorkload, canAssign);
                
                return canAssign;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al evaluar asignación adicional de procesamiento para usuario {UserId}", userId);
                return false;
            }
        }

        /// <summary>
        /// Obtiene estadísticas generales de saturación de procesamiento del sistema.
        /// </summary>
        public async Task<ProcessingSystemSaturationStats> GetSystemProcessingSaturationStatsAsync(decimal maxProcessingHours = 40.0m)
        {
            try
            {
                var saturatedUsers = await GetSaturatedUsersAsync(maxProcessingHours);
                var availableUsers = await GetAvailableUsersAsync(maxProcessingHours);
                var allTransactions = await _context.Transactions.ToListAsync();
                
                var totalActiveUsers = saturatedUsers.Count() + availableUsers.Count();
                var totalProcessingWorkloadHours = saturatedUsers.Sum(u => u.CurrentProcessingHours) + 
                                                 availableUsers.Sum(u => u.CurrentProcessingHours);
                var totalProcessingCapacityHours = totalActiveUsers * maxProcessingHours;
                
                var stats = new ProcessingSystemSaturationStats
                {
                    TotalActiveUsers = totalActiveUsers,
                    SaturatedUsersCount = saturatedUsers.Count(),
                    AvailableUsersCount = availableUsers.Count(),
                    AverageSystemSaturation = totalActiveUsers > 0 ? 
                        saturatedUsers.Average(u => u.SaturationPercentage) : 0,
                    SystemEfficiency = totalProcessingCapacityHours > 0 ? 
                        (totalProcessingWorkloadHours / totalProcessingCapacityHours) * 100 : 0,
                    TotalProcessingWorkloadHours = totalProcessingWorkloadHours,
                    TotalProcessingCapacityHours = totalProcessingCapacityHours,
                    TotalAssignedTransactions = allTransactions.Count(t => t.AssignedUserId.HasValue),
                    TotalUrgentTransactions = allTransactions.Count(t => t.RequiresUrgentProcessing),
                    TotalOverdueTransactions = allTransactions.Count(t => t.IsOverdue())
                };
                
                stats.OverallSystemHealth = GetSystemHealthLevel(stats);
                
                return stats;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas de saturación de procesamiento del sistema");
                return new ProcessingSystemSaturationStats();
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

        private async Task<IEnumerable<Transaction>> GetTransferableTransactions(int userId, decimal targetHours)
        {
            var userTransactions = await _context.Transactions
                .Where(t => t.AssignedUserId == userId && 
                           t.ProcessingStatus != "Completed" && 
                           t.ProcessingStatus != "Cancelled")
                .OrderBy(t => t.ProcessingPriority) // Transferir primero los de menor prioridad
                .ThenByDescending(t => t.ProcessingDueDate) // Luego los con fechas más lejanas
                .ToListAsync();

            var transferableTransactions = new List<Transaction>();
            decimal accumulatedHours = 0;

            foreach (var transaction in userTransactions)
            {
                if (accumulatedHours >= targetHours) break;
                
                transferableTransactions.Add(transaction);
                accumulatedHours += transaction.EstimatedProcessingHours ?? 0;
            }

            return transferableTransactions;
        }

        private string GetRecommendationPriority(UserProcessingSaturationInfo saturatedUser, decimal overloadHours)
        {
            if (saturatedUser.UrgentTransactionsCount > 0 || overloadHours > 20)
                return "High";
            else if (saturatedUser.OverdueTransactionsCount > 0 || overloadHours > 10)
                return "Medium";
            else
                return "Low";
        }

        private string GetRecommendationReason(UserProcessingSaturationInfo saturatedUser, UserProcessingAvailabilityInfo availableUser, decimal overloadHours)
        {
            var reasons = new List<string>();
            
            if (saturatedUser.SaturationPercentage > 150)
                reasons.Add("usuario críticamente saturado en procesamiento");
            else if (saturatedUser.SaturationPercentage > 120)
                reasons.Add("usuario altamente saturado en procesamiento");
            
            if (saturatedUser.UrgentTransactionsCount > 0)
                reasons.Add($"{saturatedUser.UrgentTransactionsCount} transacciones urgentes");
            
            if (saturatedUser.OverdueTransactionsCount > 0)
                reasons.Add($"{saturatedUser.OverdueTransactionsCount} transacciones vencidas");
            
            if (availableUser.AvailabilityPercentage > 70)
                reasons.Add("usuario objetivo muy disponible para procesamiento");
            
            return reasons.Any() ? string.Join(", ", reasons) : "optimización de distribución de procesamiento";
        }

        private decimal CalculateImpactScore(UserProcessingSaturationInfo saturatedUser, UserProcessingAvailabilityInfo availableUser, decimal transferHours)
        {
            decimal score = 0;
            
            // Factor de saturación del usuario origen
            score += saturatedUser.SaturationPercentage * 0.4m;
            
            // Factor de disponibilidad del usuario destino
            score += availableUser.AvailabilityPercentage * 0.3m;
            
            // Factor de horas a transferir
            score += transferHours * 0.2m;
            
            // Bonificaciones por urgencia
            if (saturatedUser.UrgentTransactionsCount > 0)
                score += saturatedUser.UrgentTransactionsCount * 10;
            
            if (saturatedUser.OverdueTransactionsCount > 0)
                score += saturatedUser.OverdueTransactionsCount * 15;
            
            return Math.Min(score, 1000); // Máximo 1000 puntos
        }

        private string GetSystemHealthLevel(ProcessingSystemSaturationStats stats)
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

