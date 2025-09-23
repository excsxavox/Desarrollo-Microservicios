using WorkItemService.Models;

namespace WorkItemService.Services
{
    public interface IWorkItemService
    {
        Task<IEnumerable<WorkItem>> GetWorkItemsAsync(int? assignedTo = null, string? status = null, string? priority = null);
        Task<WorkItem?> GetWorkItemByIdAsync(int id);
        Task<WorkItem> CreateWorkItemAsync(WorkItem workItem);
        Task<bool> UpdateWorkItemAsync(int id, WorkItem workItem);
        Task<bool> DeleteWorkItemAsync(int id);
        
        // Assignment methods
        Task<WorkAssignment> AssignWorkItemAsync(int workItemId, int assignedTo, int assignedBy, DateTime? dueDate = null, string? notes = null);
        Task<bool> UpdateWorkItemStatusAsync(int workItemId, string newStatus, int updatedBy, decimal? actualHours = null, string? notes = null);
        Task<IEnumerable<WorkAssignment>> GetWorkAssignmentsAsync(int? workItemId = null, int? assignedTo = null);
        Task<IEnumerable<WorkItem>> GetWorkItemsByUserAndRelevanceAsync(int userId, int minRelevance = 1, int maxRelevance = 10, string? status = null);
        
        // History methods
        Task<IEnumerable<WorkItemHistory>> GetWorkItemHistoryAsync(int workItemId);
        
        // Statistics methods
        Task<object> GetWorkItemStatisticsAsync(DateTime startDate, DateTime endDate, int? userId = null);
    }
}

