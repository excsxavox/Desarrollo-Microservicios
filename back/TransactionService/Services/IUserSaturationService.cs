using TransactionService.Models;

namespace TransactionService.Services
{
    /// <summary>
    /// Interfaz para el servicio de evaluación de saturación de usuarios para transacciones.
    /// Define métodos para determinar si un usuario está saturado basado en carga de procesamiento.
    /// </summary>
    public interface IUserSaturationService
    {
        /// <summary>
        /// Evalúa si un usuario está saturado basado en la carga de procesamiento de transacciones.
        /// </summary>
        /// <param name="userId">ID del usuario a evaluar</param>
        /// <param name="maxProcessingHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>True si el usuario está saturado</returns>
        Task<bool> IsUserSaturatedAsync(int userId, decimal maxProcessingHours = 40.0m);

        /// <summary>
        /// Obtiene la carga de procesamiento actual de un usuario en horas.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>Total de horas de procesamiento asignadas</returns>
        Task<decimal> GetUserProcessingWorkloadHoursAsync(int userId);

        /// <summary>
        /// Obtiene todos los usuarios saturados en el sistema de transacciones.
        /// </summary>
        /// <param name="maxProcessingHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Lista de usuarios saturados con sus métricas</returns>
        Task<IEnumerable<UserProcessingSaturationInfo>> GetSaturatedUsersAsync(decimal maxProcessingHours = 40.0m);

        /// <summary>
        /// Obtiene usuarios disponibles para asignación adicional de procesamiento.
        /// </summary>
        /// <param name="maxProcessingHours">Máximo de horas antes de considerar saturado</param>
        /// <param name="minAvailableHours">Mínimas horas disponibles para incluir en la lista</param>
        /// <returns>Lista de usuarios disponibles</returns>
        Task<IEnumerable<UserProcessingAvailabilityInfo>> GetAvailableUsersAsync(decimal maxProcessingHours = 40.0m, decimal minAvailableHours = 1.0m);

        /// <summary>
        /// Calcula el nivel de saturación de procesamiento de un usuario (0-100%).
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="maxProcessingHours">Máximo de horas consideradas como 100%</param>
        /// <returns>Porcentaje de saturación (0-100)</returns>
        Task<decimal> GetUserProcessingSaturationPercentageAsync(int userId, decimal maxProcessingHours = 40.0m);

        /// <summary>
        /// Obtiene recomendaciones de redistribución de carga de procesamiento.
        /// </summary>
        /// <param name="maxProcessingHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Lista de recomendaciones de redistribución</returns>
        Task<IEnumerable<ProcessingWorkloadRecommendation>> GetProcessingWorkloadRedistributionRecommendationsAsync(decimal maxProcessingHours = 40.0m);

        /// <summary>
        /// Evalúa si es seguro asignar procesamiento adicional a un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="additionalProcessingHours">Horas adicionales de procesamiento a asignar</param>
        /// <param name="maxProcessingHours">Máximo de horas permitidas</param>
        /// <returns>True si es seguro asignar el procesamiento adicional</returns>
        Task<bool> CanAssignAdditionalProcessingAsync(int userId, decimal additionalProcessingHours, decimal maxProcessingHours = 40.0m);

        /// <summary>
        /// Obtiene estadísticas generales de saturación de procesamiento del sistema.
        /// </summary>
        /// <param name="maxProcessingHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Estadísticas de saturación del sistema</returns>
        Task<ProcessingSystemSaturationStats> GetSystemProcessingSaturationStatsAsync(decimal maxProcessingHours = 40.0m);
    }

    /// <summary>
    /// Información de saturación de procesamiento de un usuario.
    /// </summary>
    public class UserProcessingSaturationInfo
    {
        public int UserId { get; set; }
        public decimal CurrentProcessingHours { get; set; }
        public decimal MaxProcessingHours { get; set; }
        public decimal SaturationPercentage { get; set; }
        public int AssignedTransactionsCount { get; set; }
        public int UrgentTransactionsCount { get; set; }
        public int OverdueTransactionsCount { get; set; }
        public DateTime? EarliestProcessingDueDate { get; set; }
        public decimal AverageProcessingPriority { get; set; }
        public string SaturationLevel { get; set; } = string.Empty; // Low, Medium, High, Critical
    }

    /// <summary>
    /// Información de disponibilidad de procesamiento de un usuario.
    /// </summary>
    public class UserProcessingAvailabilityInfo
    {
        public int UserId { get; set; }
        public decimal CurrentProcessingHours { get; set; }
        public decimal AvailableProcessingHours { get; set; }
        public decimal AvailabilityPercentage { get; set; }
        public int AssignedTransactionsCount { get; set; }
        public DateTime? LastProcessingAssignmentDate { get; set; }
        public string AvailabilityLevel { get; set; } = string.Empty; // High, Medium, Low
    }

    /// <summary>
    /// Recomendación de redistribución de carga de procesamiento.
    /// </summary>
    public class ProcessingWorkloadRecommendation
    {
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public decimal RecommendedProcessingHoursToTransfer { get; set; }
        public string Priority { get; set; } = string.Empty; // High, Medium, Low
        public string Reason { get; set; } = string.Empty;
        public IEnumerable<int> SuggestedTransactionIds { get; set; } = new List<int>();
        public decimal ImpactScore { get; set; }
    }

    /// <summary>
    /// Estadísticas de saturación del sistema de procesamiento.
    /// </summary>
    public class ProcessingSystemSaturationStats
    {
        public int TotalActiveUsers { get; set; }
        public int SaturatedUsersCount { get; set; }
        public int AvailableUsersCount { get; set; }
        public decimal AverageSystemSaturation { get; set; }
        public decimal SystemEfficiency { get; set; }
        public decimal TotalProcessingWorkloadHours { get; set; }
        public decimal TotalProcessingCapacityHours { get; set; }
        public int TotalAssignedTransactions { get; set; }
        public int TotalUrgentTransactions { get; set; }
        public int TotalOverdueTransactions { get; set; }
        public string OverallSystemHealth { get; set; } = string.Empty; // Excellent, Good, Warning, Critical
    }
}

