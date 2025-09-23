using System.ComponentModel.DataAnnotations;

namespace WorkItemService.Models
{
    public class WorkAssignment
    {
        public int Id { get; set; }
        
        public int WorkItemId { get; set; }
        
        public int AssignedTo { get; set; }
        
        public int AssignedBy { get; set; }
        
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? DueDate { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Assigned";
        
        [MaxLength(1000)]
        public string? Notes { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual WorkItem? WorkItem { get; set; }
        public virtual User? AssignedToUser { get; set; }
        public virtual User? AssignedByUser { get; set; }
    }
}

