using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Common.DTOs
{
    /// <summary>
    /// Resultado base para operaciones de asignación.
    /// DTO centralizado para resultados de asignación entre servicios.
    /// </summary>
    public class AssignmentResult
    {
        /// <summary>
        /// Indica si la operación de asignación fue exitosa.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Mensaje descriptivo del resultado de la operación.
        /// </summary>
        [Required]
        [StringLength(500)]
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Número total de ítems identificados para asignación.
        /// </summary>
        [Range(0, int.MaxValue)]
        public int TotalIdentifiedItems { get; set; }

        /// <summary>
        /// Número total de ítems asignados exitosamente.
        /// </summary>
        [Range(0, int.MaxValue)]
        public int TotalAssignedItems { get; set; }

        /// <summary>
        /// Lista de usuarios disponibles para asignación.
        /// </summary>
        public List<UserWorkloadInfo> AvailableUsers { get; set; } = new();

        /// <summary>
        /// Detalles específicos de las asignaciones realizadas.
        /// </summary>
        public List<AssignmentDetail> AssignmentDetails { get; set; } = new();

        /// <summary>
        /// Indica si se logró la distribución óptima de trabajo.
        /// </summary>
        public bool OptimalDistributionAchieved { get; set; }

        /// <summary>
        /// Porcentaje de eficiencia en las asignaciones (0-100).
        /// </summary>
        [Range(0, 100)]
        public decimal AssignmentEfficiency { get; set; }

        /// <summary>
        /// Timestamp de cuando se realizó la operación.
        /// </summary>
        public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Resultado específico para asignación de productos.
    /// </summary>
    public class ProductAssignmentResult : AssignmentResult
    {
        /// <summary>
        /// Lista de productos identificados próximos a vencer.
        /// </summary>
        public List<ProductAssignmentDetail> ProductsNearDue { get; set; } = new();
    }

    /// <summary>
    /// Resultado específico para asignación de transacciones.
    /// </summary>
    public class TransactionAssignmentResult : AssignmentResult
    {
        /// <summary>
        /// Lista de transacciones identificadas próximas a vencer.
        /// </summary>
        public List<TransactionAssignmentDetail> TransactionsNearDue { get; set; } = new();
    }

    /// <summary>
    /// Detalle base de una asignación individual.
    /// </summary>
    public abstract class AssignmentDetail
    {
        /// <summary>
        /// ID del ítem asignado.
        /// </summary>
        [Required]
        public int ItemId { get; set; }

        /// <summary>
        /// ID del usuario al que se asignó el ítem.
        /// </summary>
        [Required]
        public int AssignedToUserId { get; set; }

        /// <summary>
        /// Nombre del usuario asignado.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Días hasta la fecha de vencimiento.
        /// </summary>
        public int? DaysUntilDue { get; set; }

        /// <summary>
        /// Carga de trabajo previa del usuario.
        /// </summary>
        [Range(0, 200)]
        public decimal UserPreviousWorkload { get; set; }

        /// <summary>
        /// Nueva carga de trabajo del usuario después de la asignación.
        /// </summary>
        [Range(0, 200)]
        public decimal UserNewWorkload { get; set; }

        /// <summary>
        /// Nivel de prioridad del ítem asignado.
        /// </summary>
        [Range(1, 10)]
        public int Priority { get; set; }

        /// <summary>
        /// Indica si el ítem es urgente.
        /// </summary>
        public bool IsUrgent { get; set; }

        /// <summary>
        /// Fecha límite para completar el ítem.
        /// </summary>
        public DateTime? DueDate { get; set; }

        /// <summary>
        /// Razón de la asignación.
        /// </summary>
        [StringLength(200)]
        public string AssignmentReason { get; set; } = string.Empty;

        /// <summary>
        /// Timestamp de cuando se realizó la asignación.
        /// </summary>
        public DateTime AssignmentTimestamp { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Detalle específico de asignación de producto.
    /// </summary>
    public class ProductAssignmentDetail : AssignmentDetail
    {
        /// <summary>
        /// Nombre del producto asignado.
        /// </summary>
        [Required]
        [StringLength(200)]
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Categoría del producto.
        /// </summary>
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Horas estimadas de trabajo en el producto.
        /// </summary>
        [Range(0, 100)]
        public decimal EstimatedWorkHours { get; set; }
    }

    /// <summary>
    /// Detalle específico de asignación de transacción.
    /// </summary>
    public class TransactionAssignmentDetail : AssignmentDetail
    {
        /// <summary>
        /// ID del producto relacionado con la transacción.
        /// </summary>
        public int ProductId { get; set; }

        /// <summary>
        /// Tipo de transacción.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string TransactionType { get; set; } = string.Empty;

        /// <summary>
        /// Horas estimadas de procesamiento.
        /// </summary>
        [Range(0, 100)]
        public decimal EstimatedProcessingHours { get; set; }
    }
}
