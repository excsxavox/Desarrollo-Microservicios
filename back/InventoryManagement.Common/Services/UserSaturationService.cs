using InventoryManagement.Common.DTOs;
using InventoryManagement.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Common.Services
{
    /// <summary>
    /// Servicio centralizado para evaluación de saturación de usuarios.
    /// Elimina duplicación entre ProductService y TransactionService.
    /// </summary>
    public class UserSaturationService : IUserSaturationService
    {
        private readonly ILogger<UserSaturationService> _logger;

        public UserSaturationService(ILogger<UserSaturationService> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Evalúa si un usuario está saturado basado en su carga de trabajo actual.
        /// </summary>
        public async Task<UserSaturationInfo> EvaluateUserSaturationAsync(int userId, decimal maxWorkloadHours = 40.0m)
        {
            try
            {
                _logger.LogInformation("Evaluando saturación del usuario {UserId}", userId);

                // Simular obtención de datos del usuario
                var userWorkload = await GetUserWorkloadDataAsync(userId);
                
                var saturationPercentage = maxWorkloadHours > 0 ? (userWorkload.TotalHours / maxWorkloadHours) * 100 : 0;
                var isSaturated = saturationPercentage >= 90;
                
                var saturationLevel = saturationPercentage switch
                {
                    < 70 => SaturationLevel.Low,
                    < 85 => SaturationLevel.Normal,
                    < 95 => SaturationLevel.High,
                    _ => SaturationLevel.Critical
                };

                var saturationInfo = new UserSaturationInfo
                {
                    UserId = userId,
                    UserName = $"Usuario {userId}",
                    IsSaturated = isSaturated,
                    CurrentWorkloadHours = userWorkload.TotalHours,
                    MaxCapacityHours = maxWorkloadHours,
                    SaturationPercentage = saturationPercentage,
                    SaturationLevel = saturationLevel,
                    SaturationFactors = GenerateSaturationFactors(userWorkload, maxWorkloadHours),
                    Recommendations = GenerateRecommendations(saturationLevel, saturationPercentage)
                };

                return saturationInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al evaluar saturación del usuario {UserId}", userId);
                throw;
            }
        }

        /// <summary>
        /// Obtiene todos los usuarios saturados en el sistema.
        /// </summary>
        public async Task<IEnumerable<UserSaturationInfo>> GetSaturatedUsersAsync(decimal maxWorkloadHours = 40.0m)
        {
            var saturatedUsers = new List<UserSaturationInfo>();

            for (int userId = 1; userId <= 10; userId++)
            {
                var saturationInfo = await EvaluateUserSaturationAsync(userId, maxWorkloadHours);
                if (saturationInfo.IsSaturated)
                {
                    saturatedUsers.Add(saturationInfo);
                }
            }

            return saturatedUsers.OrderByDescending(u => u.SaturationPercentage);
        }

        /// <summary>
        /// Obtiene usuarios disponibles para nuevas asignaciones.
        /// </summary>
        public async Task<IEnumerable<UserWorkloadInfo>> GetAvailableUsersAsync(decimal maxWorkloadHours = 40.0m, decimal availabilityThreshold = 0.8m)
        {
            var availableUsers = new List<UserWorkloadInfo>();

            for (int userId = 1; userId <= 10; userId++)
            {
                var userWorkload = await GetUserWorkloadDataAsync(userId);
                var utilizationPercentage = maxWorkloadHours > 0 ? userWorkload.TotalHours / maxWorkloadHours : 0;

                if (utilizationPercentage <= availabilityThreshold)
                {
                    availableUsers.Add(new UserWorkloadInfo
                    {
                        UserId = userId,
                        UserName = $"Usuario {userId}",
                        TotalWorkloadHours = userWorkload.TotalHours,
                        MaxCapacityHours = maxWorkloadHours,
                        AvailableCapacityHours = maxWorkloadHours - userWorkload.TotalHours,
                        WorkloadPercentage = utilizationPercentage * 100,
                        TotalAssignedItems = userWorkload.AssignedItems,
                        UrgentItemsCount = userWorkload.UrgentItems,
                        TotalNearDueItems = userWorkload.NearDueItems,
                        WorkloadCategory = GetWorkloadCategory(utilizationPercentage),
                        TimePressureLevel = GetTimePressureLevel(userWorkload.NearDueItems),
                        AssignmentRecommendation = GetAssignmentRecommendation(utilizationPercentage, userWorkload.NearDueItems)
                    });
                }
            }

            return availableUsers.OrderBy(u => u.WorkloadPercentage);
        }

        /// <summary>
        /// Analiza la distribución de carga de trabajo en el sistema.
        /// </summary>
        public async Task<WorkloadDistributionAnalysis> AnalyzeWorkloadDistributionAsync()
        {
            var allUsers = new List<UserWorkloadInfo>();
            
            for (int userId = 1; userId <= 10; userId++)
            {
                var userWorkload = await GetUserWorkloadDataAsync(userId);
                var workloadInfo = new UserWorkloadInfo
                {
                    UserId = userId,
                    UserName = $"Usuario {userId}",
                    TotalWorkloadHours = userWorkload.TotalHours,
                    MaxCapacityHours = 40.0m,
                    WorkloadPercentage = (userWorkload.TotalHours / 40.0m) * 100,
                    WorkloadCategory = GetWorkloadCategory(userWorkload.TotalHours / 40.0m)
                };
                allUsers.Add(workloadInfo);
            }

            var analysis = new WorkloadDistributionAnalysis
            {
                TotalUsers = allUsers.Count,
                SaturatedUsers = allUsers.Count(u => u.WorkloadPercentage >= 90),
                AvailableUsers = allUsers.Count(u => u.WorkloadPercentage <= 80),
                AverageWorkloadPercentage = allUsers.Average(u => u.WorkloadPercentage),
                SystemEfficiency = CalculateSystemEfficiency(allUsers),
                UsersByCategory = allUsers.GroupBy(u => u.WorkloadCategory)
                                         .ToDictionary(g => g.Key, g => g.Count()),
                TopOverloadedUsers = allUsers.Where(u => u.WorkloadPercentage > 100)
                                           .OrderByDescending(u => u.WorkloadPercentage)
                                           .Take(3)
                                           .ToList(),
                TopAvailableUsers = allUsers.Where(u => u.WorkloadPercentage <= 70)
                                          .OrderBy(u => u.WorkloadPercentage)
                                          .Take(3)
                                          .ToList()
            };

            return analysis;
        }

        /// <summary>
        /// Genera recomendaciones para redistribución de trabajo.
        /// </summary>
        public async Task<IEnumerable<WorkloadRebalanceRecommendation>> GenerateRebalanceRecommendationsAsync(decimal targetEfficiency = 0.8m)
        {
            var analysis = await AnalyzeWorkloadDistributionAsync();
            var recommendations = new List<WorkloadRebalanceRecommendation>();

            var overloadedUsers = analysis.TopOverloadedUsers;
            var availableUsers = analysis.TopAvailableUsers;

            foreach (var overloadedUser in overloadedUsers)
            {
                foreach (var availableUser in availableUsers)
                {
                    if (overloadedUser.WorkloadPercentage > 120 && availableUser.WorkloadPercentage < 70)
                    {
                        var hoursToMove = Math.Min(
                            overloadedUser.TotalWorkloadHours * 0.2m, // Máximo 20% de carga
                            availableUser.AvailableCapacityHours * 0.8m // Máximo 80% de capacidad disponible
                        );

                        if (hoursToMove > 2) // Solo recomendar si vale la pena
                        {
                            recommendations.Add(new WorkloadRebalanceRecommendation
                            {
                                FromUserId = overloadedUser.UserId,
                                FromUserName = overloadedUser.UserName,
                                ToUserId = availableUser.UserId,
                                ToUserName = availableUser.UserName,
                                HoursToMove = hoursToMove,
                                ItemsToMove = (int)Math.Ceiling(hoursToMove / 4), // Asumiendo 4 horas por ítem promedio
                                RecommendationReason = "Balancear carga entre usuario sobrecargado y disponible",
                                ExpectedImprovementPercentage = CalculateExpectedImprovement(overloadedUser, availableUser, hoursToMove),
                                Priority = GetRebalancePriority(overloadedUser.WorkloadPercentage)
                            });
                        }
                    }
                }
            }

            return recommendations.OrderByDescending(r => r.Priority).ThenByDescending(r => r.ExpectedImprovementPercentage);
        }

        /// <summary>
        /// Verifica si es seguro asignar trabajo adicional a un usuario.
        /// </summary>
        public async Task<AssignmentSafetyCheck> CheckAssignmentSafetyAsync(int userId, decimal additionalHours, decimal maxWorkloadHours = 40.0m)
        {
            var userWorkload = await GetUserWorkloadDataAsync(userId);
            var currentWorkload = userWorkload.TotalHours;
            var projectedWorkload = currentWorkload + additionalHours;
            var projectedPercentage = (projectedWorkload / maxWorkloadHours) * 100;

            var isSafe = projectedPercentage <= 95; // 95% como límite seguro
            var safetyMargin = Math.Max(0, maxWorkloadHours - projectedWorkload);

            var riskLevel = projectedPercentage switch
            {
                <= 80 => RiskLevel.Low,
                <= 90 => RiskLevel.Medium,
                <= 100 => RiskLevel.High,
                _ => RiskLevel.Critical
            };

            var warnings = new List<string>();
            var recommendations = new List<string>();

            if (!isSafe)
            {
                warnings.Add($"La asignación excedería la capacidad recomendada ({projectedPercentage:F1}%)");
                recommendations.Add("Considerar asignar a un usuario con menor carga");
            }

            if (userWorkload.NearDueItems > 3)
            {
                warnings.Add("El usuario tiene múltiples ítems próximos a vencer");
                recommendations.Add("Evaluar redistribución de ítems urgentes");
            }

            return new AssignmentSafetyCheck
            {
                IsSafe = isSafe,
                CurrentWorkload = currentWorkload,
                ProjectedWorkload = projectedWorkload,
                SafetyMargin = safetyMargin,
                RiskLevel = riskLevel,
                Warnings = warnings,
                Recommendations = recommendations
            };
        }

        /// <summary>
        /// Obtiene estadísticas generales de saturación del sistema.
        /// </summary>
        public async Task<SystemSaturationStats> GetSystemSaturationStatsAsync()
        {
            var analysis = await AnalyzeWorkloadDistributionAsync();
            
            var healthLevel = analysis.AverageWorkloadPercentage switch
            {
                <= 70 => SystemHealthLevel.Excellent,
                <= 85 => SystemHealthLevel.Good,
                <= 95 => SystemHealthLevel.Warning,
                _ => SystemHealthLevel.Critical
            };

            var systemRecommendations = new List<string>();
            
            if (analysis.SaturatedUsers > analysis.TotalUsers * 0.3)
                systemRecommendations.Add("Considerar contratación de personal adicional");
            
            if (analysis.SystemEfficiency < 0.7m)
                systemRecommendations.Add("Implementar redistribución automática de trabajo");
            
            if (analysis.UsersByCategory.GetValueOrDefault(WorkloadCategory.Overloaded, 0) > 2)
                systemRecommendations.Add("Revisar procesos para reducir sobrecarga");

            return new SystemSaturationStats
            {
                TotalActiveUsers = analysis.TotalUsers,
                SaturatedUsersCount = analysis.SaturatedUsers,
                SystemSaturationPercentage = (decimal)analysis.SaturatedUsers / analysis.TotalUsers * 100,
                AverageUserWorkload = analysis.AverageWorkloadPercentage,
                SystemEfficiency = analysis.SystemEfficiency,
                HealthLevel = healthLevel,
                SystemRecommendations = systemRecommendations
            };
        }

        // Métodos privados auxiliares
        private async Task<(decimal TotalHours, int AssignedItems, int UrgentItems, int NearDueItems)> GetUserWorkloadDataAsync(int userId)
        {
            // Simular datos de carga de trabajo del usuario
            await Task.Delay(10); // Simular operación asíncrona
            
            var random = new Random(userId); // Seed para consistencia
            var totalHours = (decimal)(random.NextDouble() * 60); // 0-60 horas
            var assignedItems = random.Next(0, 15);
            var urgentItems = random.Next(0, Math.Max(1, assignedItems / 3));
            var nearDueItems = random.Next(0, Math.Max(1, assignedItems / 2));

            return (totalHours, assignedItems, urgentItems, nearDueItems);
        }

        private List<string> GenerateSaturationFactors(
            (decimal TotalHours, int AssignedItems, int UrgentItems, int NearDueItems) workload, 
            decimal maxHours)
        {
            var factors = new List<string>();

            if (workload.TotalHours > maxHours * 0.9m)
                factors.Add($"Carga de trabajo alta: {workload.TotalHours:F1}h de {maxHours}h");
            
            if (workload.UrgentItems > 3)
                factors.Add($"Múltiples ítems urgentes: {workload.UrgentItems}");
            
            if (workload.NearDueItems > 5)
                factors.Add($"Muchos ítems próximos a vencer: {workload.NearDueItems}");

            return factors;
        }

        private List<string> GenerateRecommendations(SaturationLevel level, decimal percentage)
        {
            var recommendations = new List<string>();

            switch (level)
            {
                case SaturationLevel.Critical:
                    recommendations.Add("Redistribuir trabajo inmediatamente");
                    recommendations.Add("Evaluar aumento de personal");
                    break;
                case SaturationLevel.High:
                    recommendations.Add("Considerar redistribución de trabajo");
                    recommendations.Add("Monitorear carga cuidadosamente");
                    break;
                case SaturationLevel.Normal:
                    recommendations.Add("Carga de trabajo manejable");
                    break;
                case SaturationLevel.Low:
                    recommendations.Add("Capacidad disponible para trabajo adicional");
                    break;
            }

            return recommendations;
        }

        private WorkloadCategory GetWorkloadCategory(decimal utilizationPercentage)
        {
            return utilizationPercentage switch
            {
                <= 0.7m => WorkloadCategory.LowWorkload,
                <= 0.9m => WorkloadCategory.NormalWorkload,
                <= 1.1m => WorkloadCategory.HighWorkload,
                _ => WorkloadCategory.Overloaded
            };
        }

        private TimePressureLevel GetTimePressureLevel(int nearDueItems)
        {
            return nearDueItems switch
            {
                0 => TimePressureLevel.NoPressure,
                <= 2 => TimePressureLevel.LowPressure,
                <= 4 => TimePressureLevel.MediumPressure,
                _ => TimePressureLevel.HighPressure
            };
        }

        private AssignmentRecommendation GetAssignmentRecommendation(decimal utilizationPercentage, int nearDueItems)
        {
            if (utilizationPercentage <= 0.7m && nearDueItems <= 2)
                return AssignmentRecommendation.AvailableForAssignment;
            
            if (utilizationPercentage <= 0.9m && nearDueItems <= 4)
                return AssignmentRecommendation.LimitedAvailability;
            
            return AssignmentRecommendation.NotAvailable;
        }

        private decimal CalculateSystemEfficiency(List<UserWorkloadInfo> users)
        {
            if (!users.Any()) return 0;

            var idealWorkload = users.Average(u => u.MaxCapacityHours) * 0.8m; // 80% como ideal
            var actualWorkload = users.Average(u => u.TotalWorkloadHours);
            var variance = users.Select(u => Math.Abs(u.TotalWorkloadHours - idealWorkload)).Average();

            // Eficiencia basada en qué tan cerca está el promedio del ideal y qué tan baja es la varianza
            var efficiencyScore = Math.Max(0, 1 - (Math.Abs(actualWorkload - idealWorkload) / idealWorkload) - (variance / idealWorkload));
            
            return Math.Min(1, (decimal)efficiencyScore);
        }

        private decimal CalculateExpectedImprovement(UserWorkloadInfo overloaded, UserWorkloadInfo available, decimal hoursToMove)
        {
            var overloadedImprovement = Math.Min(30, (overloaded.WorkloadPercentage - 100) * 0.5m);
            var balanceImprovement = hoursToMove / overloaded.TotalWorkloadHours * 100;
            
            return overloadedImprovement + balanceImprovement;
        }

        private RebalancePriority GetRebalancePriority(decimal workloadPercentage)
        {
            return workloadPercentage switch
            {
                >= 150 => RebalancePriority.Critical,
                >= 130 => RebalancePriority.High,
                >= 110 => RebalancePriority.Medium,
                _ => RebalancePriority.Low
            };
        }
    }
}
