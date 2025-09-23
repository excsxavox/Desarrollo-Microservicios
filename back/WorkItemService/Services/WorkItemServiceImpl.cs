using Microsoft.EntityFrameworkCore;
using WorkItemService.Data;
using WorkItemService.Models;

namespace WorkItemService.Services
{
    public class WorkItemServiceImpl : IWorkItemService
    {
        private readonly WorkItemDbContext _context;
        private readonly ILogger<WorkItemServiceImpl> _logger;

        public WorkItemServiceImpl(WorkItemDbContext context, ILogger<WorkItemServiceImpl> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IEnumerable<WorkItem>> GetWorkItemsAsync(int? assignedTo = null, string? status = null, string? priority = null)
        {
            var query = _context.WorkItems
                .Include(w => w.AssignedToUser)
                .Include(w => w.CreatedByUser)
                .Where(w => w.IsActive);

            if (assignedTo.HasValue)
                query = query.Where(w => w.AssignedTo == assignedTo.Value);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(w => w.Status == status);

            if (!string.IsNullOrEmpty(priority))
                query = query.Where(w => w.Priority == priority);

            return await query.OrderByDescending(w => w.Relevance)
                             .ThenByDescending(w => w.Priority)
                             .ThenBy(w => w.DueDate)
                             .ToListAsync();
        }

        public async Task<WorkItem?> GetWorkItemByIdAsync(int id)
        {
            return await _context.WorkItems
                .Include(w => w.AssignedToUser)
                .Include(w => w.CreatedByUser)
                .FirstOrDefaultAsync(w => w.Id == id && w.IsActive);
        }

        public async Task<WorkItem> CreateWorkItemAsync(WorkItem workItem)
        {
            if (workItem == null)
                throw new ArgumentNullException(nameof(workItem));

            if (string.IsNullOrWhiteSpace(workItem.Title))
                throw new ArgumentException("Title is required", nameof(workItem));

            workItem.CreatedAt = DateTime.UtcNow;
            workItem.IsActive = true;

            _context.WorkItems.Add(workItem);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Work item created with ID: {WorkItemId}", workItem.Id);
            return workItem;
        }

        public async Task<bool> UpdateWorkItemAsync(int id, WorkItem workItem)
        {
            var existingWorkItem = await _context.WorkItems.FindAsync(id);
            if (existingWorkItem == null || !existingWorkItem.IsActive)
                return false;

            existingWorkItem.Title = workItem.Title;
            existingWorkItem.Description = workItem.Description;
            existingWorkItem.Priority = workItem.Priority;
            existingWorkItem.Status = workItem.Status;
            existingWorkItem.Category = workItem.Category;
            existingWorkItem.AssignedTo = workItem.AssignedTo;
            existingWorkItem.DueDate = workItem.DueDate;
            existingWorkItem.StartDate = workItem.StartDate;
            existingWorkItem.EstimatedHours = workItem.EstimatedHours;
            existingWorkItem.ActualHours = workItem.ActualHours;
            existingWorkItem.Relevance = workItem.Relevance;
            existingWorkItem.Tags = workItem.Tags;
            existingWorkItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Work item updated: {WorkItemId}", id);
            return true;
        }

        public async Task<bool> DeleteWorkItemAsync(int id)
        {
            var workItem = await _context.WorkItems.FindAsync(id);
            if (workItem == null || !workItem.IsActive)
                return false;

            workItem.IsActive = false;
            workItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Work item deleted: {WorkItemId}", id);
            return true;
        }

        public async Task<WorkAssignment> AssignWorkItemAsync(int workItemId, int assignedTo, int assignedBy, DateTime? dueDate = null, string? notes = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Update WorkItem
                var workItem = await _context.WorkItems.FindAsync(workItemId);
                if (workItem == null || !workItem.IsActive)
                    throw new ArgumentException("Work item not found", nameof(workItemId));

                workItem.AssignedTo = assignedTo;
                workItem.DueDate = dueDate;
                workItem.UpdatedAt = DateTime.UtcNow;

                // Create WorkAssignment
                var assignment = new WorkAssignment
                {
                    WorkItemId = workItemId,
                    AssignedTo = assignedTo,
                    AssignedBy = assignedBy,
                    DueDate = dueDate,
                    Notes = notes,
                    AssignedDate = DateTime.UtcNow,
                    Status = "Assigned"
                };

                _context.WorkAssignments.Add(assignment);

                // Create history entry
                var history = new WorkItemHistory
                {
                    WorkItemId = workItemId,
                    ChangedBy = assignedBy,
                    ChangeType = "Assigned",
                    NewValue = assignedTo.ToString(),
                    Notes = notes,
                    ChangeDate = DateTime.UtcNow
                };

                _context.WorkItemHistory.Add(history);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Work item {WorkItemId} assigned to user {AssignedTo} by {AssignedBy}", workItemId, assignedTo, assignedBy);
                return assignment;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> UpdateWorkItemStatusAsync(int workItemId, string newStatus, int updatedBy, decimal? actualHours = null, string? notes = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var workItem = await _context.WorkItems.FindAsync(workItemId);
                if (workItem == null || !workItem.IsActive)
                    return false;

                var oldStatus = workItem.Status;
                workItem.Status = newStatus;
                workItem.UpdatedAt = DateTime.UtcNow;

                if (actualHours.HasValue)
                    workItem.ActualHours = actualHours.Value;

                if (newStatus == "Completed")
                    workItem.CompletedDate = DateTime.UtcNow;

                // Create history entry
                var history = new WorkItemHistory
                {
                    WorkItemId = workItemId,
                    ChangedBy = updatedBy,
                    ChangeType = "StatusChanged",
                    OldValue = oldStatus,
                    NewValue = newStatus,
                    Notes = notes,
                    ChangeDate = DateTime.UtcNow
                };

                _context.WorkItemHistory.Add(history);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                _logger.LogInformation("Work item {WorkItemId} status changed from {OldStatus} to {NewStatus} by {UpdatedBy}", workItemId, oldStatus, newStatus, updatedBy);
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<WorkAssignment>> GetWorkAssignmentsAsync(int? workItemId = null, int? assignedTo = null)
        {
            var query = _context.WorkAssignments
                .Include(wa => wa.WorkItem)
                .Include(wa => wa.AssignedToUser)
                .Include(wa => wa.AssignedByUser)
                .Where(wa => wa.IsActive);

            if (workItemId.HasValue)
                query = query.Where(wa => wa.WorkItemId == workItemId.Value);

            if (assignedTo.HasValue)
                query = query.Where(wa => wa.AssignedTo == assignedTo.Value);

            return await query.OrderByDescending(wa => wa.AssignedDate).ToListAsync();
        }

        public async Task<IEnumerable<WorkItem>> GetWorkItemsByUserAndRelevanceAsync(int userId, int minRelevance = 1, int maxRelevance = 10, string? status = null)
        {
            var query = _context.WorkItems
                .Include(w => w.AssignedToUser)
                .Include(w => w.CreatedByUser)
                .Where(w => w.AssignedTo == userId && 
                           w.Relevance >= minRelevance && 
                           w.Relevance <= maxRelevance && 
                           w.IsActive);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(w => w.Status == status);

            return await query.OrderByDescending(w => w.Relevance)
                             .ThenByDescending(w => w.Priority)
                             .ThenBy(w => w.DueDate)
                             .ToListAsync();
        }

        public async Task<IEnumerable<WorkItemHistory>> GetWorkItemHistoryAsync(int workItemId)
        {
            return await _context.WorkItemHistory
                .Include(h => h.ChangedByUser)
                .Where(h => h.WorkItemId == workItemId)
                .OrderByDescending(h => h.ChangeDate)
                .ToListAsync();
        }

        public async Task<object> GetWorkItemStatisticsAsync(DateTime startDate, DateTime endDate, int? userId = null)
        {
            var query = _context.WorkItems.Where(w => w.CreatedAt >= startDate && 
                                                     w.CreatedAt <= endDate && 
                                                     w.IsActive);

            if (userId.HasValue)
                query = query.Where(w => w.AssignedTo == userId.Value);

            var workItems = await query.ToListAsync();
            var now = DateTime.UtcNow;

            return new
            {
                PendingTasks = workItems.Count(w => w.Status == "Pending"),
                InProgressTasks = workItems.Count(w => w.Status == "InProgress"),
                CompletedTasks = workItems.Count(w => w.Status == "Completed"),
                CancelledTasks = workItems.Count(w => w.Status == "Cancelled"),
                CriticalTasks = workItems.Count(w => w.Priority == "Critical"),
                HighPriorityTasks = workItems.Count(w => w.Priority == "High"),
                AverageRelevance = workItems.Any() ? workItems.Average(w => w.Relevance) : 0,
                TotalEstimatedHours = workItems.Sum(w => w.EstimatedHours ?? 0),
                TotalActualHours = workItems.Sum(w => w.ActualHours ?? 0),
                OverdueTasks = workItems.Count(w => w.DueDate < now && !new[] { "Completed", "Cancelled" }.Contains(w.Status))
            };
        }
    }
}

