using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Common.DTOs
{
    /// <summary>
    /// Información detallada de carga de trabajo de usuario.
    /// DTO centralizado para evitar duplicación entre servicios.
    /// </summary>
    public class UserWorkloadInfo
    {
        /// <summary>
        /// ID único del usuario.
        /// </summary>
        [Required]
        public int UserId { get; set; }

        /// <summary>
        /// Nombre descriptivo del usuario.
        /// </summary>
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Total de horas de trabajo asignadas actualmente.
        /// </summary>
        [Range(0, 200)]
        public decimal TotalWorkloadHours { get; set; }

        /// <summary>
        /// Máximo de horas de capacidad del usuario.
        /// </summary>
        [Range(1, 80)]
        public decimal MaxCapacityHours { get; set; }

        /// <summary>
        /// Horas de capacidad disponibles para nuevas asignaciones.
        /// </summary>
        [Range(0, 80)]
        public decimal AvailableCapacityHours { get; set; }

        /// <summary>
        /// Porcentaje de utilización de la capacidad del usuario.
        /// </summary>
        [Range(0, 200)]
        public decimal WorkloadPercentage { get; set; }

        /// <summary>
        /// Número total de ítems asignados al usuario.
        /// </summary>
        [Range(0, int.MaxValue)]
        public int TotalAssignedItems { get; set; }

        /// <summary>
        /// Número de productos/ítems urgentes asignados.
        /// </summary>
        [Range(0, int.MaxValue)]
        public int UrgentItemsCount { get; set; }

        /// <summary>
        /// Número de ítems próximos a vencer asignados al usuario.
        /// </summary>
        [Range(0, int.MaxValue)]
        public int TotalNearDueItems { get; set; }

        /// <summary>
        /// Categoría de carga de trabajo del usuario.
        /// </summary>
        [Required]
        public WorkloadCategory WorkloadCategory { get; set; }

        /// <summary>
        /// Nivel de presión temporal basado en fechas límite.
        /// </summary>
        [Required]
        public TimePressureLevel TimePressureLevel { get; set; }

        /// <summary>
        /// Recomendación sobre disponibilidad para nuevas asignaciones.
        /// </summary>
        [Required]
        public AssignmentRecommendation AssignmentRecommendation { get; set; }

        /// <summary>
        /// Horas específicas de trabajo en productos.
        /// </summary>
        [Range(0, 200)]
        public decimal ProductWorkloadHours { get; set; }

        /// <summary>
        /// Número específico de productos asignados.
        /// </summary>
        [Range(0, int.MaxValue)]
        public int AssignedProductsCount { get; set; }

        /// <summary>
        /// Horas específicas de trabajo en transacciones.
        /// </summary>
        [Range(0, 200)]
        public decimal TransactionWorkloadHours { get; set; }

        /// <summary>
        /// Número específico de transacciones asignadas.
        /// </summary>
        [Range(0, int.MaxValue)]
        public int AssignedTransactionsCount { get; set; }

        /// <summary>
        /// Fecha de la última actualización de la información.
        /// </summary>
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Enumeración para categorías de carga de trabajo.
    /// </summary>
    public enum WorkloadCategory
    {
        LowWorkload,
        NormalWorkload,
        HighWorkload,
        Overloaded
    }

    /// <summary>
    /// Enumeración para niveles de presión temporal.
    /// </summary>
    public enum TimePressureLevel
    {
        NoPressure,
        LowPressure,
        MediumPressure,
        HighPressure
    }

    /// <summary>
    /// Enumeración para recomendaciones de asignación.
    /// </summary>
    public enum AssignmentRecommendation
    {
        AvailableForAssignment,
        LimitedAvailability,
        NotAvailable
    }
}
