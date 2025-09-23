using System.ComponentModel.DataAnnotations;

namespace WorkItemService.Models
{
    public class WorkItemHistory
    {
        public int Id { get; set; }
        
        public int WorkItemId { get; set; }
        
        public int ChangedBy { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string ChangeType { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? OldValue { get; set; }
        
        [MaxLength(500)]
        public string? NewValue { get; set; }
        
        public DateTime ChangeDate { get; set; } = DateTime.UtcNow;
        
        [MaxLength(1000)]
        public string? Notes { get; set; }
        
        // Navigation properties
        public virtual WorkItem? WorkItem { get; set; }
        public virtual User? ChangedByUser { get; set; }
    }
}

