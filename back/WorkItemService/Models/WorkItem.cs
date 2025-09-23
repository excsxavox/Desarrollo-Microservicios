using System.ComponentModel.DataAnnotations;

namespace WorkItemService.Models
{
    public class WorkItem
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(2000)]
        public string? Description { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string Priority { get; set; } = "Medium";
        
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";
        
        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;
        
        public int? AssignedTo { get; set; }
        
        public int CreatedBy { get; set; }
        
        public DateTime? DueDate { get; set; }
        
        public DateTime? StartDate { get; set; }
        
        public DateTime? CompletedDate { get; set; }
        
        public decimal? EstimatedHours { get; set; }
        
        public decimal? ActualHours { get; set; }
        
        public int Relevance { get; set; } = 5;
        
        [MaxLength(500)]
        public string? Tags { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual User? AssignedToUser { get; set; }
        public virtual User? CreatedByUser { get; set; }
    }
}

