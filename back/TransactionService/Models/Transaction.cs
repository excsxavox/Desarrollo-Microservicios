using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransactionService.Models
{
    /// <summary>
    /// Enum que define los tipos de transacciones disponibles en el sistema.
    /// </summary>
    public enum TransactionType
    {
        /// <summary>
        /// Transacción de compra de productos (aumenta el stock).
        /// </summary>
        Purchase = 1,

        /// <summary>
        /// Transacción de venta de productos (disminuye el stock).
        /// </summary>
        Sale = 2
    }

    /// <summary>
    /// Entidad que representa una transacción en el sistema de inventario.
    /// Registra todas las operaciones de compra y venta de productos.
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// Identificador único de la transacción.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Fecha y hora en que se realizó la transacción.
        /// </summary>
        [Required(ErrorMessage = "La fecha de la transacción es obligatoria")]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Tipo de transacción (Compra o Venta).
        /// </summary>
        [Required(ErrorMessage = "El tipo de transacción es obligatorio")]
        [EnumDataType(typeof(TransactionType))]
        public TransactionType Type { get; set; }

        /// <summary>
        /// ID del producto involucrado en la transacción.
        /// </summary>
        [Required(ErrorMessage = "El ID del producto es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del producto debe ser un número positivo")]
        public int ProductId { get; set; }

        /// <summary>
        /// Cantidad de productos involucrados en la transacción.
        /// </summary>
        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Quantity { get; set; }

        /// <summary>
        /// Precio unitario del producto en el momento de la transacción.
        /// </summary>
        [Required(ErrorMessage = "El precio unitario es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio unitario debe ser mayor a 0")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Precio total de la transacción (Cantidad × Precio Unitario).
        /// </summary>
        [Required(ErrorMessage = "El precio total es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio total debe ser mayor a 0")]
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// Detalles adicionales de la transacción (opcional).
        /// </summary>
        [StringLength(500, ErrorMessage = "El detalle no puede exceder 500 caracteres")]
        public string? Detail { get; set; }

        /// <summary>
        /// Fecha de creación del registro en el sistema.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Prioridad de procesamiento de la transacción (1-10, siendo 10 la máxima prioridad).
        /// </summary>
        [Range(1, 10, ErrorMessage = "La prioridad debe estar entre 1 y 10")]
        public int ProcessingPriority { get; set; } = 5;

        /// <summary>
        /// Indica si la transacción requiere atención urgente o procesamiento especial.
        /// </summary>
        public bool RequiresUrgentProcessing { get; set; } = false;

        /// <summary>
        /// Fecha límite para completar el procesamiento de la transacción.
        /// </summary>
        public DateTime? ProcessingDueDate { get; set; }

        /// <summary>
        /// Número de horas estimadas para procesar completamente la transacción.
        /// </summary>
        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 999.99, ErrorMessage = "Las horas estimadas deben estar entre 0 y 999.99")]
        public decimal? EstimatedProcessingHours { get; set; }

        /// <summary>
        /// ID del usuario asignado para procesar esta transacción.
        /// </summary>
        public int? AssignedUserId { get; set; }

        /// <summary>
        /// Fecha en que se asignó el procesamiento de esta transacción.
        /// </summary>
        public DateTime? ProcessingAssignedDate { get; set; }

        /// <summary>
        /// Estado del procesamiento de la transacción (Pending, InProgress, Completed, RequiresReview).
        /// </summary>
        [StringLength(20, ErrorMessage = "El estado de procesamiento no puede exceder 20 caracteres")]
        public string? ProcessingStatus { get; set; } = "Pending";

        /// <summary>
        /// Notas adicionales sobre el procesamiento de la transacción.
        /// </summary>
        [StringLength(1000, ErrorMessage = "Las notas no pueden exceder 1000 caracteres")]
        public string? ProcessingNotes { get; set; }

        /// <summary>
        /// Nivel de complejidad del procesamiento (Simple, Medium, Complex, Expert).
        /// </summary>
        [StringLength(20, ErrorMessage = "El nivel de complejidad no puede exceder 20 caracteres")]
        public string? ProcessingComplexity { get; set; } = "Medium";

        /// <summary>
        /// Tags relacionadas con el tipo de procesamiento requerido.
        /// </summary>
        [StringLength(500, ErrorMessage = "Las etiquetas no pueden exceder 500 caracteres")]
        public string? ProcessingTags { get; set; }

        /// <summary>
        /// Fecha en que se completó el procesamiento de la transacción.
        /// </summary>
        public DateTime? ProcessingCompletedDate { get; set; }

        /// <summary>
        /// Calcula el precio total basado en la cantidad y precio unitario.
        /// </summary>
        public void CalculateTotalPrice()
        {
            TotalPrice = Quantity * UnitPrice;
        }

        /// <summary>
        /// Verifica si la transacción está vencida para procesamiento.
        /// </summary>
        public bool IsOverdue()
        {
            return ProcessingDueDate.HasValue && 
                   ProcessingDueDate.Value < DateTime.UtcNow && 
                   ProcessingStatus != "Completed" && 
                   ProcessingStatus != "Cancelled";
        }

        /// <summary>
        /// Calcula la prioridad efectiva considerando urgencia y fechas límite.
        /// </summary>
        public decimal CalculateEffectivePriority()
        {
            decimal priority = ProcessingPriority;

            // Aumentar prioridad si es urgente
            if (RequiresUrgentProcessing)
                priority += 5;

            // Aumentar prioridad si la fecha límite se acerca
            if (ProcessingDueDate.HasValue)
            {
                var daysUntilDue = (ProcessingDueDate.Value - DateTime.UtcNow).TotalDays;
                if (daysUntilDue <= 1)
                    priority += 3;
                else if (daysUntilDue <= 3)
                    priority += 2;
                else if (daysUntilDue <= 7)
                    priority += 1;
            }

            return Math.Min(priority, 15); // Máximo 15
        }

        /// <summary>
        /// Calcula un score de ordenamiento para la lista de ítems pendientes.
        /// Implementa funcionalidad para gestionar la ordenación de ítems pendientes tras una asignación.
        /// </summary>
        /// <returns>Score de ordenamiento (mayor valor = mayor prioridad)</returns>
        public double CalculatePendingOrderingScore()
        {
            // Si está asignado y no pendiente, no es un ítem pendiente
            if (AssignedUserId.HasValue && !string.IsNullOrEmpty(ProcessingStatus) && 
                ProcessingStatus != "Pending" && ProcessingStatus != "Assigned")
                return 0;

            var urgencyScore = RequiresUrgentProcessing ? 100 : 
                (ProcessingPriority >= 8 ? 80 : 
                (ProcessingPriority >= 6 ? 60 : 40));
            
            var timeScore = 10; // Valor por defecto
            if (ProcessingDueDate.HasValue)
            {
                var daysUntilDue = (ProcessingDueDate.Value - DateTime.UtcNow).TotalDays;
                timeScore = daysUntilDue switch
                {
                    < 0 => 100, // Vencido
                    <= 1 => 90, // Vence mañana
                    <= 3 => 70, // Vence en 3 días
                    <= 7 => 50, // Vence en una semana
                    _ => 20
                };
            }
            
            var relevanceScore = ProcessingPriority * 10;
            
            // Ponderación: 40% urgencia, 35% tiempo, 25% relevancia
            return (urgencyScore * 0.4) + (timeScore * 0.35) + (relevanceScore * 0.25);
        }

        /// <summary>
        /// Determina si la transacción debe mantenerse en la lista de ítems pendientes.
        /// Proporciona criterios para mantener ordenados los ítems pendientes de los usuarios.
        /// </summary>
        /// <returns>True si debe mantenerse en lista de pendientes</returns>
        public bool ShouldStayInPendingList()
        {
            // Criterios para mantener en lista de pendientes:
            // 1. No está asignado O está asignado pero pendiente/asignado
            // 2. No está completado o cancelado
            // 3. Tiene fecha límite futura o es urgente
            
            if (ProcessingStatus == "Completed" || ProcessingStatus == "Cancelled") 
                return false;
            
            if (!AssignedUserId.HasValue) 
                return true; // Sin asignar
            
            if (string.IsNullOrEmpty(ProcessingStatus) || 
                ProcessingStatus == "Pending" || 
                ProcessingStatus == "Assigned") 
                return true; // Asignado pero pendiente
            
            return false;
        }

        /// <summary>
        /// Verifica si la transacción está próxima a vencer según un umbral de días.
        /// Función para identificar ítems cuya fecha de entrega esté próxima a vencer.
        /// </summary>
        /// <param name="daysThreshold">Número de días de umbral</param>
        /// <returns>True si está próximo a vencer</returns>
        public bool IsNearDueDate(int daysThreshold = 3)
        {
            if (!ProcessingDueDate.HasValue) 
                return false;
            
            var daysUntilDue = (ProcessingDueDate.Value - DateTime.UtcNow).TotalDays;
            
            return daysUntilDue >= 0 && daysUntilDue <= daysThreshold;
        }

        /// <summary>
        /// Obtiene la categoría de asignación de la transacción pendiente.
        /// Proporciona criterios de ordenación para ítems pendientes.
        /// </summary>
        /// <returns>Categoría de asignación (OVERDUE, CRITICAL, HIGH_PRIORITY, etc.)</returns>
        public string GetPendingAssignmentCategory()
        {
            if (ProcessingDueDate.HasValue && ProcessingDueDate.Value < DateTime.UtcNow)
                return "OVERDUE";
            
            if (ProcessingDueDate.HasValue && (ProcessingDueDate.Value - DateTime.UtcNow).TotalDays <= 1)
                return "CRITICAL";
            
            if (RequiresUrgentProcessing && ProcessingPriority >= 8)
                return "HIGH_PRIORITY";
            
            if (ProcessingPriority >= 6)
                return "MEDIUM_PRIORITY";
            
            return "NORMAL";
        }

        /// <summary>
        /// Obtiene información de estado para gestión de listas después de asignación.
        /// Proporciona datos estructurados para manejo de ordenación.
        /// </summary>
        /// <returns>Información de estado de la transacción</returns>
        public object GetTransactionStatusForListManagement()
        {
            return new
            {
                Id = Id,
                ProductId = ProductId,
                Type = Type.ToString(),
                AssignmentStatus = AssignedUserId.HasValue ? "Assigned" : "Unassigned",
                ProcessingStatus = ProcessingStatus ?? "Pending",
                IsInPendingList = ShouldStayInPendingList(),
                PriorityLevel = ProcessingPriority,
                IsUrgent = RequiresUrgentProcessing,
                DueDate = ProcessingDueDate,
                DaysUntilDue = ProcessingDueDate.HasValue 
                    ? (int)(ProcessingDueDate.Value - DateTime.UtcNow).TotalDays 
                    : (int?)null,
                IsOverdue = IsOverdue(),
                IsNearDue = IsNearDueDate(),
                OrderingScore = CalculatePendingOrderingScore(),
                AssignmentCategory = GetPendingAssignmentCategory(),
                EffectivePriority = CalculateEffectivePriority(),
                EstimatedHours = EstimatedProcessingHours ?? 0,
                LastUpdated = ProcessingAssignedDate ?? Date
            };
        }

        /// <summary>
        /// Actualiza el estado de la transacción para reflejar cambios después de asignación.
        /// Mantiene sincronizado el estado para gestión de listas.
        /// </summary>
        /// <param name="newAssignedUserId">Nuevo usuario asignado</param>
        /// <param name="newProcessingStatus">Nuevo estado de procesamiento</param>
        /// <param name="newDueDate">Nueva fecha límite</param>
        public void UpdateStatusForListManagement(int? newAssignedUserId = null, string? newProcessingStatus = null, DateTime? newDueDate = null)
        {
            if (newAssignedUserId.HasValue)
            {
                AssignedUserId = newAssignedUserId.Value;
                ProcessingAssignedDate = DateTime.UtcNow;
            }
            
            if (!string.IsNullOrEmpty(newProcessingStatus))
            {
                ProcessingStatus = newProcessingStatus;
            }
            
            if (newDueDate.HasValue)
            {
                ProcessingDueDate = newDueDate.Value;
            }
        }
    }
}
