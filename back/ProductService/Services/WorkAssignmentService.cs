using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Services
{
    /// <summary>
    /// Implementación del servicio de asignación inteligente de trabajo.
    /// </summary>
    public class WorkAssignmentService : IWorkAssignmentService
    {
        private readonly ProductDbContext _context;
        private readonly ILogger<WorkAssignmentService> _logger;

        public WorkAssignmentService(ProductDbContext context, ILogger<WorkAssignmentService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IEnumerable<int>> GetSaturatedUsersAsync(decimal maxWorkloadHours = 40.0m)
        {
            try
            {
                // Simular la obtención de usuarios saturados
                // En un escenario real, esto consultaría un servicio de usuarios o base de datos
                var saturatedUsers = new List<int>();

                // Obtener productos asignados actualmente
                var assignedProducts = await _context.Products
                    .Where(p => p.AssignedUserId.HasValue && 
                               p.WorkStatus != null && 
                               p.WorkStatus != "Completed" && 
                               p.WorkStatus != "Cancelled" &&
                               p.IsActive)
                    .GroupBy(p => p.AssignedUserId)
                    .Select(g => new 
                    {
                        UserId = g.Key,
                        TotalHours = g.Sum(p => p.EstimatedWorkHours ?? 0)
                    })
                    .ToListAsync();

                foreach (var userWorkload in assignedProducts)
                {
                    if (userWorkload.TotalHours >= maxWorkloadHours && userWorkload.UserId.HasValue)
                    {
                        saturatedUsers.Add(userWorkload.UserId.Value);
                    }
                }

                _logger.LogInformation("Encontrados {Count} usuarios saturados con más de {MaxHours} horas", 
                    saturatedUsers.Count, maxWorkloadHours);

                return saturatedUsers;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener usuarios saturados");
                return new List<int>();
            }
        }

        public async Task<WorkAssignmentResult> AssignWorkIntelligentlyAsync(int productId, IEnumerable<int> availableUserIds, int assignedBy)
        {
            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null || !product.IsActive)
                {
                    return new WorkAssignmentResult
                    {
                        Success = false,
                        Message = "Producto no encontrado o inactivo",
                        ReasonCode = "PRODUCT_NOT_FOUND"
                    };
                }

                // Obtener usuarios saturados
                var saturatedUsers = await GetSaturatedUsersAsync();
                var availableNonSaturatedUsers = availableUserIds.Except(saturatedUsers).ToList();

                if (!availableNonSaturatedUsers.Any())
                {
                    return new WorkAssignmentResult
                    {
                        Success = false,
                        Message = "Todos los usuarios disponibles están saturados",
                        ReasonCode = "ALL_USERS_SATURATED"
                    };
                }

                // Calcular cargas de trabajo actuales
                var userWorkloads = new Dictionary<int, decimal>();
                foreach (var userId in availableNonSaturatedUsers)
                {
                    userWorkloads[userId] = await GetUserWorkloadAsync(userId);
                }

                // Seleccionar el usuario con menor carga de trabajo
                var selectedUserId = userWorkloads.OrderBy(kv => kv.Value).First().Key;

                // Asignar el trabajo
                product.AssignedUserId = selectedUserId;
                product.WorkAssignedDate = DateTime.UtcNow;
                product.WorkStatus = "Assigned";
                product.UpdatedAt = DateTime.UtcNow;

                // Calcular fecha límite si no existe
                if (!product.WorkDueDate.HasValue && product.EstimatedWorkHours.HasValue)
                {
                    var businessDays = (int)Math.Ceiling(product.EstimatedWorkHours.Value / 8); // 8 horas por día
                    product.WorkDueDate = CalculateBusinessDate(DateTime.UtcNow, businessDays);
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Producto {ProductId} asignado inteligentemente a usuario {UserId} (carga actual: {Workload}h)",
                    productId, selectedUserId, userWorkloads[selectedUserId]);

                return new WorkAssignmentResult
                {
                    Success = true,
                    Message = "Trabajo asignado exitosamente",
                    AssignedUserId = selectedUserId,
                    AssignedDate = DateTime.UtcNow,
                    ReasonCode = "INTELLIGENT_ASSIGNMENT"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en asignación inteligente para producto {ProductId}", productId);
                return new WorkAssignmentResult
                {
                    Success = false,
                    Message = "Error interno en la asignación",
                    ReasonCode = "INTERNAL_ERROR"
                };
            }
        }

        public IEnumerable<Product> PrioritizeProductsByDates(IEnumerable<Product> products)
        {
            var now = DateTime.UtcNow;
            
            return products.OrderByDescending(p => p.RequiresUrgentWork ? 1 : 0)
                          .ThenBy(p => p.WorkDueDate ?? DateTime.MaxValue)
                          .ThenByDescending(p => p.WorkPriority)
                          .ThenBy(p => p.CreatedAt);
        }

        public async Task<decimal> GetUserWorkloadAsync(int userId)
        {
            try
            {
                var totalHours = await _context.Products
                    .Where(p => p.AssignedUserId == userId && 
                               p.WorkStatus != null &&
                               p.WorkStatus != "Completed" && 
                               p.WorkStatus != "Cancelled" &&
                               p.IsActive)
                    .SumAsync(p => p.EstimatedWorkHours ?? 0);

                return totalHours;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al calcular carga de trabajo para usuario {UserId}", userId);
                return 0;
            }
        }

        public async Task<IEnumerable<WorkAssignmentRecommendation>> GetAssignmentRecommendationsAsync()
        {
            try
            {
                var pendingProducts = await _context.Products
                    .Where(p => p.IsActive && 
                               (p.AssignedUserId == null || 
                                p.WorkStatus == null || 
                                p.WorkStatus == "Pending"))
                    .ToListAsync();

                var prioritizedProducts = PrioritizeProductsByDates(pendingProducts);
                var recommendations = new List<WorkAssignmentRecommendation>();

                // Simular usuarios disponibles (en un escenario real, esto vendría de un servicio de usuarios)
                var availableUsers = new List<int> { 1, 2, 3, 4, 5, 6 };
                var saturatedUsers = await GetSaturatedUsersAsync();
                var availableNonSaturatedUsers = availableUsers.Except(saturatedUsers).ToList();

                foreach (var product in prioritizedProducts.Take(10)) // Top 10 recomendaciones
                {
                    if (availableNonSaturatedUsers.Any())
                    {
                        var userWorkloads = new Dictionary<int, decimal>();
                        foreach (var userId in availableNonSaturatedUsers)
                        {
                            userWorkloads[userId] = await GetUserWorkloadAsync(userId);
                        }

                        var recommendedUserId = userWorkloads.OrderBy(kv => kv.Value).First().Key;
                        var priority = CalculatePriority(product);

                        recommendations.Add(new WorkAssignmentRecommendation
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            RecommendedUserId = recommendedUserId,
                            RecommendedUserName = $"Usuario {recommendedUserId}", // En un escenario real, obtener nombre real
                            Priority = priority,
                            Reason = GetRecommendationReason(product, userWorkloads[recommendedUserId]),
                            SuggestedDueDate = product.WorkDueDate ?? CalculateBusinessDate(DateTime.UtcNow, 5)
                        });
                    }
                }

                return recommendations;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener recomendaciones de asignación");
                return new List<WorkAssignmentRecommendation>();
            }
        }

        private decimal CalculatePriority(Product product)
        {
            decimal priority = product.WorkPriority;

            // Aumentar prioridad si es urgente
            if (product.RequiresUrgentWork)
                priority += 5;

            // Aumentar prioridad si la fecha límite se acerca
            if (product.WorkDueDate.HasValue)
            {
                var daysUntilDue = (product.WorkDueDate.Value - DateTime.UtcNow).TotalDays;
                if (daysUntilDue <= 1)
                    priority += 3;
                else if (daysUntilDue <= 3)
                    priority += 2;
                else if (daysUntilDue <= 7)
                    priority += 1;
            }

            return Math.Min(priority, 15); // Máximo 15
        }

        private string GetRecommendationReason(Product product, decimal userWorkload)
        {
            var reasons = new List<string>();

            if (product.RequiresUrgentWork)
                reasons.Add("trabajo urgente");

            if (product.WorkDueDate.HasValue && (product.WorkDueDate.Value - DateTime.UtcNow).TotalDays <= 3)
                reasons.Add("fecha límite próxima");

            if (product.WorkPriority >= 8)
                reasons.Add("alta prioridad");

            if (userWorkload < 20)
                reasons.Add("usuario con baja carga de trabajo");

            return reasons.Any() ? string.Join(", ", reasons) : "asignación balanceada";
        }

        private DateTime CalculateBusinessDate(DateTime startDate, int businessDays)
        {
            var result = startDate;
            var addedDays = 0;

            while (addedDays < businessDays)
            {
                result = result.AddDays(1);
                if (result.DayOfWeek != DayOfWeek.Saturday && result.DayOfWeek != DayOfWeek.Sunday)
                {
                    addedDays++;
                }
            }

            return result;
        }
    }
}

