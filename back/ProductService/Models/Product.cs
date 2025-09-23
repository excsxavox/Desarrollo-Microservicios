using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductService.Models
{
    /// <summary>
    /// Entidad que representa un producto en el sistema de inventario.
    /// Contiene toda la información necesaria para la gestión de productos.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Nombre del producto. Campo obligatorio.
        /// </summary>
        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada del producto.
        /// </summary>
        [StringLength(1000, ErrorMessage = "La descripción no puede exceder 1000 caracteres")]
        public string? Description { get; set; }

        /// <summary>
        /// Categoría a la que pertenece el producto (ej: Electrónicos, Ropa, Hogar).
        /// </summary>
        [Required(ErrorMessage = "La categoría del producto es obligatoria")]
        [StringLength(100, ErrorMessage = "La categoría no puede exceder 100 caracteres")]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// URL o ruta de la imagen del producto.
        /// </summary>
        [StringLength(500, ErrorMessage = "La URL de imagen no puede exceder 500 caracteres")]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Precio unitario del producto en la moneda base.
        /// </summary>
        [Required(ErrorMessage = "El precio del producto es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Price { get; set; }

        /// <summary>
        /// Cantidad disponible en stock del producto.
        /// </summary>
        [Required(ErrorMessage = "El stock es obligatorio")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }

        /// <summary>
        /// Fecha de creación del producto en el sistema.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Fecha de última modificación del producto.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Indica si el producto está activo en el sistema.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Prioridad del producto para asignación de trabajo (1-10, siendo 10 la máxima prioridad).
        /// </summary>
        [Range(1, 10, ErrorMessage = "La prioridad debe estar entre 1 y 10")]
        public int WorkPriority { get; set; } = 5;

        /// <summary>
        /// Indica si el producto requiere atención especial o trabajo urgente.
        /// </summary>
        public bool RequiresUrgentWork { get; set; } = false;

        /// <summary>
        /// Fecha límite para completar el trabajo relacionado con este producto.
        /// </summary>
        public DateTime? WorkDueDate { get; set; }

        /// <summary>
        /// Número máximo de horas estimadas de trabajo para este producto.
        /// </summary>
        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 999.99, ErrorMessage = "Las horas estimadas deben estar entre 0 y 999.99")]
        public decimal? EstimatedWorkHours { get; set; }

        /// <summary>
        /// ID del usuario actualmente asignado para trabajar en este producto.
        /// </summary>
        public int? AssignedUserId { get; set; }

        /// <summary>
        /// Fecha en que se asignó el trabajo para este producto.
        /// </summary>
        public DateTime? WorkAssignedDate { get; set; }

        /// <summary>
        /// Estado del trabajo asignado (Pending, InProgress, Completed, Cancelled).
        /// </summary>
        [StringLength(20, ErrorMessage = "El estado de trabajo no puede exceder 20 caracteres")]
        public string? WorkStatus { get; set; }

        /// <summary>
        /// Notas adicionales sobre el trabajo asignado para este producto.
        /// </summary>
        [StringLength(1000, ErrorMessage = "Las notas no pueden exceder 1000 caracteres")]
        public string? WorkNotes { get; set; }

        /// <summary>
        /// Nivel de dificultad del trabajo (Easy, Medium, Hard, Expert).
        /// </summary>
        [StringLength(20, ErrorMessage = "El nivel de dificultad no puede exceder 20 caracteres")]
        public string? WorkDifficultyLevel { get; set; } = "Medium";

        /// <summary>
        /// Tags o etiquetas relacionadas con el tipo de trabajo requerido.
        /// </summary>
        [StringLength(500, ErrorMessage = "Las etiquetas no pueden exceder 500 caracteres")]
        public string? WorkTags { get; set; }

        /// <summary>
        /// Calcula si este producto es considerado altamente relevante para evaluación de saturación.
        /// </summary>
        /// <returns>True si el producto es altamente relevante</returns>
        public bool IsHighlyRelevantForSaturation()
        {
            // Un producto es altamente relevante si:
            // - Tiene alta prioridad (8+) O requiere trabajo urgente
            // - Y tiene fecha límite cercana (próximos 7 días) O está vencido
            // - Y está asignado a alguien
            
            if (!AssignedUserId.HasValue) return false;

            var hasHighPriority = WorkPriority >= 8 || RequiresUrgentWork;
            var hasNearDueDate = WorkDueDate.HasValue && 
                               WorkDueDate.Value <= DateTime.UtcNow.AddDays(7);
            var isOverdue = WorkDueDate.HasValue && 
                          WorkDueDate.Value < DateTime.UtcNow && 
                          WorkStatus != "Completed";

            return hasHighPriority && (hasNearDueDate || isOverdue);
        }

        /// <summary>
        /// Calcula el nivel de relevancia del producto para evaluación de saturación (1-10).
        /// </summary>
        /// <returns>Nivel de relevancia de 1 (baja) a 10 (crítica)</returns>
        public int CalculateRelevanceLevel()
        {
            if (!AssignedUserId.HasValue) return 1;

            int relevanceScore = WorkPriority; // Base: prioridad del trabajo (1-10)

            // Bonificaciones por urgencia
            if (RequiresUrgentWork) relevanceScore += 2;

            // Bonificaciones/penalizaciones por fechas
            if (WorkDueDate.HasValue)
            {
                var daysUntilDue = (WorkDueDate.Value - DateTime.UtcNow).TotalDays;
                
                if (daysUntilDue < 0) // Vencido
                    relevanceScore += 3;
                else if (daysUntilDue <= 1) // Vence hoy o mañana
                    relevanceScore += 2;
                else if (daysUntilDue <= 3) // Vence en 3 días
                    relevanceScore += 1;
                else if (daysUntilDue > 30) // Fecha muy lejana
                    relevanceScore -= 1;
            }

            // Bonificaciones por dificultad
            relevanceScore += WorkDifficultyLevel?.ToLower() switch
            {
                "expert" => 2,
                "hard" => 1,
                "easy" => -1,
                _ => 0 // Medium o null
            };

            // Limitar entre 1 y 10
            return Math.Max(1, Math.Min(10, relevanceScore));
        }

        /// <summary>
        /// Verifica si el producto está vencido para propósitos de saturación.
        /// </summary>
        /// <returns>True si está vencido y no completado</returns>
        public bool IsOverdueForSaturation()
        {
            return WorkDueDate.HasValue && 
                   WorkDueDate.Value < DateTime.UtcNow && 
                   WorkStatus != "Completed" && 
                   WorkStatus != "Cancelled";
        }

        /// <summary>
        /// Calcula la contribución de este producto a la saturación del usuario.
        /// </summary>
        /// <param name="maxUserHours">Máximo de horas que puede manejar un usuario</param>
        /// <returns>Porcentaje de contribución a la saturación (0-100)</returns>
        public decimal CalculateSaturationContribution(decimal maxUserHours = 40.0m)
        {
            if (!AssignedUserId.HasValue || !EstimatedWorkHours.HasValue || maxUserHours <= 0)
                return 0;

            var baseContribution = (EstimatedWorkHours.Value / maxUserHours) * 100;

            // Multiplicadores por relevancia
            var relevanceMultiplier = CalculateRelevanceLevel() / 10.0m; // 0.1 a 1.0
            var urgencyMultiplier = RequiresUrgentWork ? 1.5m : 1.0m;
            var overdueMultiplier = IsOverdueForSaturation() ? 1.3m : 1.0m;

            var adjustedContribution = baseContribution * relevanceMultiplier * urgencyMultiplier * overdueMultiplier;

            return Math.Min(100, adjustedContribution);
        }

        /// <summary>
        /// Obtiene el nivel de impacto en la saturación como texto descriptivo.
        /// </summary>
        /// <returns>Descripción del nivel de impacto</returns>
        public string GetSaturationImpactLevel()
        {
            var contribution = CalculateSaturationContribution();
            var relevance = CalculateRelevanceLevel();

            return (contribution, relevance) switch
            {
                (>= 25, >= 8) => "Impacto Crítico",
                (>= 15, >= 7) => "Impacto Alto",
                (>= 10, >= 5) => "Impacto Moderado",
                (>= 5, >= 3) => "Impacto Bajo",
                _ => "Impacto Mínimo"
            };
        }

        /// <summary>
        /// Calcula un score de ordenamiento para la lista de ítems pendientes.
        /// Implementa funcionalidad para mantener ordenada la lista de ítems pendientes.
        /// </summary>
        /// <returns>Score de ordenamiento (mayor valor = mayor prioridad)</returns>
        public double CalculatePendingItemOrderingScore()
        {
            // Si está asignado y no pendiente, no es un ítem pendiente
            if (AssignedUserId.HasValue && !string.IsNullOrEmpty(WorkStatus) && 
                WorkStatus != "Pending" && WorkStatus != "Assigned")
                return 0;

            var urgencyScore = RequiresUrgentWork ? 100 : (WorkPriority >= 8 ? 80 : (WorkPriority >= 6 ? 60 : 40));
            
            var timeScore = 10; // Valor por defecto para fechas no especificadas
            if (WorkDueDate.HasValue)
            {
                var daysUntilDue = (WorkDueDate.Value - DateTime.UtcNow).TotalDays;
                timeScore = daysUntilDue switch
                {
                    < 0 => 100, // Vencido
                    <= 1 => 90, // Vence mañana
                    <= 3 => 70, // Vence en 3 días
                    <= 7 => 50, // Vence en una semana
                    _ => 20
                };
            }
            
            var relevanceScore = WorkPriority * 10; // Mapeo directo de prioridad a relevancia
            
            // Ponderación: 40% urgencia, 35% tiempo, 25% relevancia
            return (urgencyScore * 0.4) + (timeScore * 0.35) + (relevanceScore * 0.25);
        }

        /// <summary>
        /// Determina la categoría de asignación del ítem pendiente.
        /// Proporciona información para el manejo de ordenación de ítems pendientes.
        /// </summary>
        /// <returns>Categoría de asignación (OVERDUE, CRITICAL, HIGH_PRIORITY, etc.)</returns>
        public string GetPendingItemAssignmentCategory()
        {
            if (WorkDueDate.HasValue && WorkDueDate.Value < DateTime.UtcNow)
                return "OVERDUE";
            
            if (WorkDueDate.HasValue && (WorkDueDate.Value - DateTime.UtcNow).TotalDays <= 1)
                return "CRITICAL";
            
            if (RequiresUrgentWork && WorkPriority >= 8)
                return "HIGH_PRIORITY";
            
            if (WorkPriority >= 6)
                return "MEDIUM_PRIORITY";
            
            return "NORMAL";
        }

        /// <summary>
        /// Calcula la prioridad recomendada para el ítem pendiente.
        /// Define la prioridad recomendada para ordenación de ítems pendientes.
        /// </summary>
        /// <returns>Prioridad recomendada (Immediate, High, Medium, Low, Deferred)</returns>
        public string GetRecommendedPendingItemPriority()
        {
            var orderingScore = CalculatePendingItemOrderingScore();
            
            return orderingScore switch
            {
                >= 90 => "Immediate",
                >= 70 => "High", 
                >= 50 => "Medium",
                >= 30 => "Low",
                _ => "Deferred"
            };
        }

        /// <summary>
        /// Verifica si el ítem es candidato para mantenimiento en lista de pendientes.
        /// Determina si el ítem debe mantenerse en la lista de pendientes después de asignaciones.
        /// </summary>
        /// <returns>True si debe mantenerse en lista de pendientes</returns>
        public bool ShouldMaintainInPendingList()
        {
            // Criterios para mantener en lista de pendientes:
            // 1. No está asignado O está asignado pero pendiente/asignado
            // 2. Está activo
            // 3. No está completado o cancelado
            
            if (!IsActive) return false;
            
            if (WorkStatus == "Completed" || WorkStatus == "Cancelled") return false;
            
            if (!AssignedUserId.HasValue) return true; // Sin asignar
            
            if (string.IsNullOrEmpty(WorkStatus) || WorkStatus == "Pending" || WorkStatus == "Assigned") 
                return true; // Asignado pero pendiente
            
            return false;
        }

        /// <summary>
        /// Obtiene información de estado para el manejo de listas después de asignación.
        /// Proporciona datos sobre el estado del ítem para gestión de listas.
        /// </summary>
        /// <returns>Información de estado del ítem</returns>
        public object GetItemStatusForListManagement()
        {
            return new
            {
                Id = Id,
                Name = Name,
                Category = Category,
                AssignmentStatus = AssignedUserId.HasValue ? "Assigned" : "Unassigned",
                WorkStatus = WorkStatus ?? "Pending",
                IsInPendingList = ShouldMaintainInPendingList(),
                PriorityLevel = WorkPriority,
                IsUrgent = RequiresUrgentWork,
                DueDate = WorkDueDate,
                DaysUntilDue = WorkDueDate.HasValue 
                    ? (int)(WorkDueDate.Value - DateTime.UtcNow).TotalDays 
                    : (int?)null,
                IsOverdue = WorkDueDate.HasValue && WorkDueDate.Value < DateTime.UtcNow,
                OrderingScore = CalculatePendingItemOrderingScore(),
                AssignmentCategory = GetPendingItemAssignmentCategory(),
                RecommendedPriority = GetRecommendedPendingItemPriority(),
                EstimatedHours = EstimatedWorkHours ?? 0,
                LastUpdated = UpdatedAt ?? CreatedAt
            };
        }

        /// <summary>
        /// Actualiza el estado del ítem para reflejar cambios en la lista de pendientes.
        /// Mantiene sincronizado el estado para gestión de listas después de asignaciones.
        /// </summary>
        /// <param name="newAssignedUserId">Nuevo usuario asignado</param>
        /// <param name="newWorkStatus">Nuevo estado de trabajo</param>
        /// <param name="newDueDate">Nueva fecha límite</param>
        public void UpdateItemStatusForListManagement(int? newAssignedUserId = null, string? newWorkStatus = null, DateTime? newDueDate = null)
        {
            if (newAssignedUserId.HasValue)
            {
                AssignedUserId = newAssignedUserId.Value;
                WorkAssignedDate = DateTime.UtcNow;
            }
            
            if (!string.IsNullOrEmpty(newWorkStatus))
            {
                WorkStatus = newWorkStatus;
            }
            
            if (newDueDate.HasValue)
            {
                WorkDueDate = newDueDate.Value;
            }
            
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Verifica si el producto está próximo a vencer según un umbral de días.
        /// Identifica ítems con fechas de entrega próximas.
        /// </summary>
        /// <param name="daysThreshold">Número de días de umbral</param>
        /// <returns>True si está próximo a vencer</returns>
        public bool IsNearDueDate(int daysThreshold = 3)
        {
            if (!WorkDueDate.HasValue) 
                return false;
            
            var daysUntilDue = (WorkDueDate.Value - DateTime.UtcNow).TotalDays;
            
            return daysUntilDue >= 0 && daysUntilDue <= daysThreshold;
        }

        /// <summary>
        /// Obtiene el nivel de criticidad basado en la proximidad a la fecha de vencimiento.
        /// Proporciona lógica para identificar ítems próximos a vencer.
        /// </summary>
        /// <returns>Nivel de criticidad (CRITICAL, HIGH, MEDIUM, LOW)</returns>
        public string GetCriticalityLevel()
        {
            if (!WorkDueDate.HasValue)
                return "LOW";
            
            var daysUntilDue = (WorkDueDate.Value - DateTime.UtcNow).TotalDays;
            
            return daysUntilDue switch
            {
                < 0 => "OVERDUE",
                <= 1 => "CRITICAL",
                <= 2 => "HIGH",
                <= 3 => "MEDIUM",
                _ => "LOW"
            };
        }

        /// <summary>
        /// Determina si el producto es candidato para asignación automática basada en fechas próximas.
        /// Lógica para asignación de ítems con fechas de entrega próximas.
        /// </summary>
        /// <param name="daysThreshold">Umbral de días</param>
        /// <returns>True si es candidato para asignación automática</returns>
        public bool IsCandidateForNearDueAssignment(int daysThreshold = 3)
        {
            // Criterios para ser candidato:
            // 1. Está activo
            // 2. No está asignado O está asignado pero pendiente
            // 3. Tiene fecha límite próxima a vencer
            // 4. No está completado o cancelado
            // 5. Requiere trabajo

            if (!IsActive) 
                return false;
            
            if (WorkStatus == "Completed" || WorkStatus == "Cancelled") 
                return false;
            
            if (!IsNearDueDate(daysThreshold)) 
                return false;
            
            // Si está asignado, solo es candidato si está pendiente
            if (AssignedUserId.HasValue && 
                !string.IsNullOrEmpty(WorkStatus) && 
                WorkStatus != "Pending" && 
                WorkStatus != "Assigned")
                return false;
            
            return true;
        }

        /// <summary>
        /// Calcula el score de urgencia para asignación basado en fecha próxima a vencer.
        /// Proporciona puntuación para estrategia de asignación.
        /// </summary>
        /// <returns>Score de urgencia (0-100)</returns>
        public double CalculateNearDueUrgencyScore()
        {
            if (!WorkDueDate.HasValue)
                return 0;
            
            var daysUntilDue = (WorkDueDate.Value - DateTime.UtcNow).TotalDays;
            
            // Score base por proximidad a fecha límite
            var timeScore = daysUntilDue switch
            {
                < 0 => 100, // Vencido
                <= 0.5 => 95, // Vence hoy
                <= 1 => 90, // Vence mañana
                <= 2 => 75, // Vence en 2 días
                <= 3 => 60, // Vence en 3 días
                <= 5 => 40, // Vence en 5 días
                <= 7 => 25, // Vence en una semana
                _ => 10
            };
            
            // Multiplicador por urgencia
            if (RequiresUrgentWork)
                timeScore *= 1.2;
            
            // Multiplicador por prioridad alta
            if (WorkPriority >= 8)
                timeScore *= 1.1;
            
            return Math.Min(timeScore, 100);
        }

        /// <summary>
        /// Obtiene recomendaciones de asignación basadas en fechas próximas a vencer.
        /// Genera estrategia para la carga de trabajo entre usuarios.
        /// </summary>
        /// <returns>Recomendación de asignación</returns>
        public object GetNearDueAssignmentRecommendation()
        {
            var criticalityLevel = GetCriticalityLevel();
            var urgencyScore = CalculateNearDueUrgencyScore();
            var isCandidate = IsCandidateForNearDueAssignment();
            
            return new
            {
                IsCandidate = isCandidate,
                CriticalityLevel = criticalityLevel,
                UrgencyScore = urgencyScore,
                DaysUntilDue = WorkDueDate.HasValue 
                    ? (int)(WorkDueDate.Value - DateTime.UtcNow).TotalDays 
                    : (int?)null,
                RecommendedAction = GetRecommendedAction(),
                PriorityLevel = GetAssignmentPriorityLevel(),
                RequiredUserCapacity = EstimatedWorkHours ?? 0,
                PreferredUserCharacteristics = GetPreferredUserCharacteristics(),
                AssignmentUrgency = GetAssignmentUrgency()
            };
        }

        // Métodos auxiliares privados
        private string GetRecommendedAction()
        {
            var criticalityLevel = GetCriticalityLevel();
            
            return criticalityLevel switch
            {
                "OVERDUE" => "IMMEDIATE_ASSIGNMENT_REQUIRED",
                "CRITICAL" => "URGENT_ASSIGNMENT_TODAY",
                "HIGH" => "PRIORITY_ASSIGNMENT_WITHIN_HOURS",
                "MEDIUM" => "ASSIGNMENT_WITHIN_24_HOURS",
                _ => "STANDARD_ASSIGNMENT_PROCESS"
            };
        }

        private string GetAssignmentPriorityLevel()
        {
            var urgencyScore = CalculateNearDueUrgencyScore();
            
            return urgencyScore switch
            {
                >= 90 => "CRITICAL",
                >= 70 => "HIGH",
                >= 50 => "MEDIUM",
                >= 30 => "LOW",
                _ => "STANDARD"
            };
        }

        private string[] GetPreferredUserCharacteristics()
        {
            var characteristics = new List<string>();
            
            if (RequiresUrgentWork)
                characteristics.Add("EXPERIENCED_WITH_URGENT_WORK");
            
            if (WorkPriority >= 8)
                characteristics.Add("HIGH_PRIORITY_SPECIALIST");
            
            if (!string.IsNullOrEmpty(Category))
                characteristics.Add($"EXPERIENCED_IN_{Category.ToUpper()}");
            
            if (EstimatedWorkHours.HasValue && EstimatedWorkHours.Value > 20)
                characteristics.Add("HIGH_CAPACITY_AVAILABLE");
            
            characteristics.Add("LOW_CURRENT_WORKLOAD");
            characteristics.Add("AVAILABLE_FOR_IMMEDIATE_START");
            
            return characteristics.ToArray();
        }

        private string GetAssignmentUrgency()
        {
            var daysUntilDue = WorkDueDate.HasValue ? (WorkDueDate.Value - DateTime.UtcNow).TotalDays : double.MaxValue;
            
            return daysUntilDue switch
            {
                < 0 => "OVERDUE_IMMEDIATE",
                <= 1 => "WITHIN_24_HOURS",
                <= 2 => "WITHIN_48_HOURS",
                <= 3 => "WITHIN_72_HOURS",
                _ => "STANDARD_TIMEFRAME"
            };
        }
    }
}
