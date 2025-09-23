using Microsoft.EntityFrameworkCore;
using TransactionService.Models;

namespace TransactionService.Data
{
    /// <summary>
    /// Implementación del repositorio de transacciones usando Entity Framework Core.
    /// Proporciona operaciones CRUD y consultas complejas para transacciones.
    /// </summary>
    public class TransactionRepository : ITransactionRepository
    {
        private readonly TransactionDbContext _context;

        /// <summary>
        /// Constructor que recibe el contexto de base de datos.
        /// </summary>
        /// <param name="context">Contexto de Entity Framework</param>
        public TransactionRepository(TransactionDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Obtiene transacciones con paginación y filtros opcionales.
        /// </summary>
        public async Task<PagedResult<Transaction>> GetTransactionsAsync(int pageNumber = 1, int pageSize = 10,
            int? productId = null, DateTime? startDate = null, DateTime? endDate = null, TransactionType? type = null,
            string sortBy = "Date", string sortDirection = "desc")
        {
            var transactionsQuery = _context.Transactions.AsQueryable();

            // Aplicar filtros si están especificados
            if (productId.HasValue && productId.Value > 0)
            {
                transactionsQuery = transactionsQuery.Where(t => t.ProductId == productId.Value);
            }

            if (startDate.HasValue)
            {
                transactionsQuery = transactionsQuery.Where(t => t.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                transactionsQuery = transactionsQuery.Where(t => t.Date <= endDate.Value);
            }

            if (type.HasValue)
            {
                transactionsQuery = transactionsQuery.Where(t => t.Type == type.Value);
            }

            // Aplicar ordenamiento
            transactionsQuery = ApplySorting(transactionsQuery, sortBy, sortDirection);

            // Contar el total de registros
            var totalCount = await transactionsQuery.CountAsync();

            // Aplicar paginación
            var items = await transactionsQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Transaction>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Obtiene una transacción por su ID.
        /// </summary>
        public async Task<Transaction?> GetTransactionByIdAsync(int id)
        {
            return await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        /// <summary>
        /// Crea una nueva transacción.
        /// </summary>
        public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
        {
            transaction.CreatedAt = DateTime.UtcNow;
            transaction.CalculateTotalPrice(); // Asegurar que el precio total esté calculado

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        /// <summary>
        /// Actualiza una transacción existente.
        /// </summary>
        public async Task<bool> UpdateTransactionAsync(Transaction transaction)
        {
            var existingTransaction = await _context.Transactions.FindAsync(transaction.Id);
            if (existingTransaction == null)
                return false;

            // Actualizar propiedades básicas
            existingTransaction.Date = transaction.Date;
            existingTransaction.Type = transaction.Type;
            existingTransaction.ProductId = transaction.ProductId;
            existingTransaction.Quantity = transaction.Quantity;
            existingTransaction.UnitPrice = transaction.UnitPrice;
            existingTransaction.Detail = transaction.Detail;
            
            // Actualizar propiedades de procesamiento
            existingTransaction.ProcessingPriority = transaction.ProcessingPriority;
            existingTransaction.RequiresUrgentProcessing = transaction.RequiresUrgentProcessing;
            existingTransaction.ProcessingDueDate = transaction.ProcessingDueDate;
            existingTransaction.EstimatedProcessingHours = transaction.EstimatedProcessingHours;
            existingTransaction.AssignedUserId = transaction.AssignedUserId;
            existingTransaction.ProcessingAssignedDate = transaction.ProcessingAssignedDate;
            existingTransaction.ProcessingStatus = transaction.ProcessingStatus;
            existingTransaction.ProcessingNotes = transaction.ProcessingNotes;
            existingTransaction.ProcessingComplexity = transaction.ProcessingComplexity;
            existingTransaction.ProcessingTags = transaction.ProcessingTags;
            existingTransaction.ProcessingCompletedDate = transaction.ProcessingCompletedDate;
            
            // Recalcular el precio total
            existingTransaction.CalculateTotalPrice();

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Elimina una transacción por su ID.
        /// </summary>
        public async Task<bool> DeleteTransactionAsync(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
                return false;

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Verifica si una transacción existe por su ID.
        /// </summary>
        public async Task<bool> TransactionExistsAsync(int id)
        {
            return await _context.Transactions.AnyAsync(t => t.Id == id);
        }

        /// <summary>
        /// Obtiene el historial de transacciones de un producto específico.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetProductTransactionHistoryAsync(int productId, 
            DateTime? startDate = null, DateTime? endDate = null, TransactionType? type = null)
        {
            var query = _context.Transactions.Where(t => t.ProductId == productId);

            if (startDate.HasValue)
            {
                query = query.Where(t => t.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(t => t.Date <= endDate.Value);
            }

            if (type.HasValue)
            {
                query = query.Where(t => t.Type == type.Value);
            }

            return await query
                .OrderByDescending(t => t.Date)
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
        private IQueryable<Transaction> ApplySorting(IQueryable<Transaction> query, string sortBy, string sortDirection)
        {
            var isDescending = sortDirection?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "date" => isDescending ? query.OrderByDescending(t => t.Date) : query.OrderBy(t => t.Date),
                "productid" => isDescending ? query.OrderByDescending(t => t.ProductId) : query.OrderBy(t => t.ProductId),
                "type" => isDescending ? query.OrderByDescending(t => t.Type) : query.OrderBy(t => t.Type),
                "quantity" => isDescending ? query.OrderByDescending(t => t.Quantity) : query.OrderBy(t => t.Quantity),
                "totalprice" => isDescending ? query.OrderByDescending(t => t.TotalPrice) : query.OrderBy(t => t.TotalPrice),
                "processingpriority" => isDescending ? query.OrderByDescending(t => t.ProcessingPriority) : query.OrderBy(t => t.ProcessingPriority),
                "processingduedate" => isDescending ? query.OrderByDescending(t => t.ProcessingDueDate) : query.OrderBy(t => t.ProcessingDueDate),
                "processingstatus" => isDescending ? query.OrderByDescending(t => t.ProcessingStatus) : query.OrderBy(t => t.ProcessingStatus),
                "estimatedprocessinghours" => isDescending ? query.OrderByDescending(t => t.EstimatedProcessingHours) : query.OrderBy(t => t.EstimatedProcessingHours),
                "processingassigneddate" => isDescending ? query.OrderByDescending(t => t.ProcessingAssignedDate) : query.OrderBy(t => t.ProcessingAssignedDate),
                _ => query.OrderByDescending(t => t.Date) // Ordenamiento por defecto
            };
        }

        /// <summary>
        /// Obtiene transacciones que requieren asignación de procesamiento basándose en fechas límite y prioridad.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetTransactionsRequiringAssignmentAsync(bool urgentOnly = false, int dueDateThreshold = 7)
        {
            var query = _context.Transactions.AsQueryable();

            if (urgentOnly)
            {
                query = query.Where(t => t.RequiresUrgentProcessing);
            }
            else
            {
                // Transacciones sin asignar O con fechas límite cercanas O marcadas como urgentes
                var thresholdDate = DateTime.UtcNow.AddDays(dueDateThreshold);
                query = query.Where(t => 
                    t.AssignedUserId == null ||
                    t.ProcessingStatus == null ||
                    t.ProcessingStatus == "Pending" ||
                    (t.ProcessingDueDate.HasValue && t.ProcessingDueDate.Value <= thresholdDate) ||
                    t.RequiresUrgentProcessing);
            }

            return await query
                .OrderByDescending(t => t.RequiresUrgentProcessing)
                .ThenBy(t => t.ProcessingDueDate ?? DateTime.MaxValue)
                .ThenByDescending(t => t.ProcessingPriority)
                .ThenByDescending(t => t.Date)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene transacciones ordenadas por relevancia y prioridad de procesamiento.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetTransactionsByRelevanceAsync(int minPriority = 1, int maxResults = 50)
        {
            return await _context.Transactions
                .Where(t => t.ProcessingPriority >= minPriority)
                .OrderByDescending(t => t.ProcessingPriority)
                .ThenByDescending(t => t.RequiresUrgentProcessing)
                .ThenBy(t => t.ProcessingDueDate ?? DateTime.MaxValue)
                .ThenByDescending(t => t.EstimatedProcessingHours ?? 0)
                .ThenByDescending(t => t.Date)
                .Take(maxResults)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene transacciones pendientes de asignación ordenadas por fechas límite.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetTransactionsPendingAssignmentAsync()
        {
            return await _context.Transactions
                .Where(t => t.AssignedUserId == null || 
                           t.ProcessingStatus == null || 
                           t.ProcessingStatus == "Pending")
                .OrderBy(t => t.ProcessingDueDate ?? DateTime.MaxValue)
                .ThenByDescending(t => t.RequiresUrgentProcessing)
                .ThenByDescending(t => t.ProcessingPriority)
                .ThenByDescending(t => t.Date)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene transacciones asignadas a un usuario específico con filtros de procesamiento.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetTransactionsAssignedToUserAsync(int userId, string? processingStatus = null, bool includeCompleted = false)
        {
            var query = _context.Transactions
                .Where(t => t.AssignedUserId == userId);

            if (!string.IsNullOrEmpty(processingStatus))
            {
                query = query.Where(t => t.ProcessingStatus == processingStatus);
            }

            if (!includeCompleted)
            {
                query = query.Where(t => t.ProcessingStatus != "Completed" && t.ProcessingStatus != "Cancelled");
            }

            return await query
                .OrderByDescending(t => t.RequiresUrgentProcessing)
                .ThenBy(t => t.ProcessingDueDate ?? DateTime.MaxValue)
                .ThenByDescending(t => t.ProcessingPriority)
                .ThenByDescending(t => t.Date)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene transacciones que requieren escalamiento basado en fechas vencidas.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetOverdueTransactionsAsync()
        {
            var now = DateTime.UtcNow;
            return await _context.Transactions
                .Where(t => t.ProcessingDueDate.HasValue && 
                           t.ProcessingDueDate.Value < now &&
                           t.ProcessingStatus != "Completed" && 
                           t.ProcessingStatus != "Cancelled")
                .OrderBy(t => t.ProcessingDueDate)
                .ThenByDescending(t => t.ProcessingPriority)
                .ThenByDescending(t => t.RequiresUrgentProcessing)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene estadísticas de procesamiento de transacciones.
        /// </summary>
        public async Task<object> GetProcessingStatisticsAsync()
        {
            var now = DateTime.UtcNow;
            var transactions = await _context.Transactions.ToListAsync();

            var stats = new
            {
                TotalTransactions = transactions.Count,
                TotalAssignedTransactions = transactions.Count(t => t.AssignedUserId.HasValue),
                PendingAssignmentTransactions = transactions.Count(t => 
                    !t.AssignedUserId.HasValue || 
                    t.ProcessingStatus == null || 
                    t.ProcessingStatus == "Pending"),
                InProgressTransactions = transactions.Count(t => t.ProcessingStatus == "InProgress"),
                CompletedTransactions = transactions.Count(t => t.ProcessingStatus == "Completed"),
                OverdueTransactions = transactions.Count(t => 
                    t.ProcessingDueDate.HasValue && 
                    t.ProcessingDueDate.Value < now && 
                    t.ProcessingStatus != "Completed" && 
                    t.ProcessingStatus != "Cancelled"),
                UrgentTransactions = transactions.Count(t => t.RequiresUrgentProcessing),
                TotalEstimatedHours = transactions.Sum(t => t.EstimatedProcessingHours ?? 0),
                AverageEstimatedHours = transactions.Any() ? 
                    transactions.Where(t => t.EstimatedProcessingHours.HasValue).Average(t => t.EstimatedProcessingHours ?? 0) : 0,
                TransactionsByPriority = transactions
                    .GroupBy(t => t.ProcessingPriority)
                    .ToDictionary(g => g.Key, g => g.Count()),
                TransactionsByStatus = transactions
                    .Where(t => !string.IsNullOrEmpty(t.ProcessingStatus))
                    .GroupBy(t => t.ProcessingStatus!)
                    .ToDictionary(g => g.Key, g => g.Count()),
                TransactionsByType = transactions
                    .GroupBy(t => t.Type.ToString())
                    .ToDictionary(g => g.Key, g => g.Count()),
                TransactionsByComplexity = transactions
                    .Where(t => !string.IsNullOrEmpty(t.ProcessingComplexity))
                    .GroupBy(t => t.ProcessingComplexity!)
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            return stats;
        }

        /// <summary>
        /// Obtiene análisis de carga de trabajo por fechas.
        /// </summary>
        public async Task<object> GetWorkloadAnalysisAsync(DateTime startDate, DateTime endDate)
        {
            var transactions = await _context.Transactions
                .Where(t => t.Date >= startDate && t.Date <= endDate)
                .ToListAsync();

            var workloadByUser = transactions
                .Where(t => t.AssignedUserId.HasValue)
                .GroupBy(t => t.AssignedUserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    TransactionCount = g.Count(),
                    TotalEstimatedHours = g.Sum(t => t.EstimatedProcessingHours ?? 0),
                    CompletedTransactions = g.Count(t => t.ProcessingStatus == "Completed"),
                    PendingTransactions = g.Count(t => t.ProcessingStatus == "Pending" || t.ProcessingStatus == null),
                    InProgressTransactions = g.Count(t => t.ProcessingStatus == "InProgress"),
                    OverdueTransactions = g.Count(t => t.IsOverdue()),
                    UrgentTransactions = g.Count(t => t.RequiresUrgentProcessing),
                    AveragePriority = g.Average(t => t.ProcessingPriority)
                })
                .OrderByDescending(x => x.TotalEstimatedHours)
                .ToList();

            var dailyStats = transactions
                .GroupBy(t => t.Date.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TransactionCount = g.Count(),
                    TotalEstimatedHours = g.Sum(t => t.EstimatedProcessingHours ?? 0),
                    CompletedCount = g.Count(t => t.ProcessingStatus == "Completed"),
                    UrgentCount = g.Count(t => t.RequiresUrgentProcessing)
                })
                .OrderBy(x => x.Date)
                .ToList();

            return new
            {
                PeriodStart = startDate,
                PeriodEnd = endDate,
                TotalTransactions = transactions.Count,
                WorkloadByUser = workloadByUser,
                DailyStatistics = dailyStats,
                OverallMetrics = new
                {
                    TotalEstimatedHours = transactions.Sum(t => t.EstimatedProcessingHours ?? 0),
                    AverageTransactionsPerDay = dailyStats.Any() ? dailyStats.Average(d => d.TransactionCount) : 0,
                    AverageHoursPerDay = dailyStats.Any() ? dailyStats.Average(d => d.TotalEstimatedHours) : 0,
                    CompletionRate = transactions.Count > 0 ? 
                        (double)transactions.Count(t => t.ProcessingStatus == "Completed") / transactions.Count * 100 : 0
                }
            };
        }

        /// <summary>
        /// Obtiene transacciones agrupadas por saturación de usuarios.
        /// </summary>
        public async Task<object> GetUserSaturationAnalysisAsync(decimal maxWorkloadHours = 40.0m)
        {
            var activeTransactions = await _context.Transactions
                .Where(t => t.AssignedUserId.HasValue && 
                           t.ProcessingStatus != "Completed" && 
                           t.ProcessingStatus != "Cancelled")
                .ToListAsync();

            var userWorkloads = activeTransactions
                .GroupBy(t => t.AssignedUserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    TotalHours = g.Sum(t => t.EstimatedProcessingHours ?? 0),
                    TransactionCount = g.Count(),
                    UrgentCount = g.Count(t => t.RequiresUrgentProcessing),
                    OverdueCount = g.Count(t => t.IsOverdue()),
                    AveragePriority = g.Average(t => t.ProcessingPriority),
                    OldestAssignment = g.Min(t => t.ProcessingAssignedDate),
                    NextDueDate = g.Where(t => t.ProcessingDueDate.HasValue)
                                   .Min(t => t.ProcessingDueDate)
                })
                .ToList();

            var saturatedUsers = userWorkloads
                .Where(u => u.TotalHours >= maxWorkloadHours)
                .OrderByDescending(u => u.TotalHours)
                .ToList();

            var availableUsers = userWorkloads
                .Where(u => u.TotalHours < maxWorkloadHours)
                .OrderBy(u => u.TotalHours)
                .ToList();

            return new
            {
                MaxWorkloadThreshold = maxWorkloadHours,
                TotalActiveUsers = userWorkloads.Count,
                SaturatedUsers = new
                {
                    Count = saturatedUsers.Count,
                    Users = saturatedUsers,
                    TotalOverloadHours = saturatedUsers.Sum(u => Math.Max(0, u.TotalHours - maxWorkloadHours))
                },
                AvailableUsers = new
                {
                    Count = availableUsers.Count,
                    Users = availableUsers,
                    TotalAvailableCapacity = availableUsers.Sum(u => Math.Max(0, maxWorkloadHours - u.TotalHours))
                },
                RecommendedReassignments = GetReassignmentRecommendations(saturatedUsers, availableUsers, maxWorkloadHours),
                OverallMetrics = new
                {
                    AverageWorkload = userWorkloads.Any() ? userWorkloads.Average(u => u.TotalHours) : 0,
                    MaxWorkload = userWorkloads.Any() ? userWorkloads.Max(u => u.TotalHours) : 0,
                    MinWorkload = userWorkloads.Any() ? userWorkloads.Min(u => u.TotalHours) : 0,
                    WorkloadDistributionEfficiency = CalculateWorkloadEfficiency(userWorkloads, maxWorkloadHours)
                }
            };
        }

        private object GetReassignmentRecommendations(dynamic saturatedUsers, dynamic availableUsers, decimal maxWorkloadHours)
        {
            var recommendations = new List<object>();

            foreach (var saturatedUser in saturatedUsers)
            {
                var overloadHours = saturatedUser.TotalHours - maxWorkloadHours;
                var availableUser = availableUsers.FirstOrDefault(u => 
                    (maxWorkloadHours - u.TotalHours) >= overloadHours);

                if (availableUser != null)
                {
                    recommendations.Add(new
                    {
                        FromUserId = saturatedUser.UserId,
                        ToUserId = availableUser.UserId,
                        RecommendedHoursToTransfer = Math.Min(overloadHours, maxWorkloadHours - availableUser.TotalHours),
                        Priority = saturatedUser.UrgentCount > 0 ? "High" : "Medium",
                        Reason = $"Usuario {saturatedUser.UserId} sobrecargado con {saturatedUser.TotalHours}h, usuario {availableUser.UserId} disponible"
                    });
                }
            }

            return recommendations;
        }

        private double CalculateWorkloadEfficiency(dynamic userWorkloads, decimal maxWorkloadHours)
        {
            if (!userWorkloads.Any()) return 100.0;

            var totalVariance = userWorkloads.Sum(u => Math.Pow((double)(u.TotalHours - (double)maxWorkloadHours / 2), 2));
            var meanVariance = totalVariance / userWorkloads.Count();
            var standardDeviation = Math.Sqrt(meanVariance);
            var coefficientOfVariation = standardDeviation / ((double)maxWorkloadHours / 2);

            // Convertir a porcentaje de eficiencia (100% = distribución perfecta)
            return Math.Max(0, Math.Min(100, 100 - (coefficientOfVariation * 50)));
        }
    }
}
