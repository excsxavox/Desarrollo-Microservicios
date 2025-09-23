using ProductService.Models;

namespace ProductService.Services
{
    /// <summary>
    /// Interfaz para el servicio de evaluación de saturación de usuarios.
    /// Define métodos para determinar si un usuario está saturado basado en diferentes criterios.
    /// </summary>
    public interface IUserSaturationService
    {
        /// <summary>
        /// Evalúa si un usuario está saturado basado en la carga de trabajo actual.
        /// </summary>
        /// <param name="userId">ID del usuario a evaluar</param>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>True si el usuario está saturado</returns>
        Task<bool> IsUserSaturatedAsync(int userId, decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene la carga de trabajo actual de un usuario en horas.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>Total de horas de trabajo asignadas</returns>
        Task<decimal> GetUserWorkloadHoursAsync(int userId);

        /// <summary>
        /// Obtiene todos los usuarios saturados en el sistema.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Lista de usuarios saturados con sus métricas</returns>
        Task<IEnumerable<UserSaturationInfo>> GetSaturatedUsersAsync(decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene usuarios disponibles para asignación adicional.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <param name="minAvailableHours">Mínimas horas disponibles para incluir en la lista</param>
        /// <returns>Lista de usuarios disponibles</returns>
        Task<IEnumerable<UserAvailabilityInfo>> GetAvailableUsersAsync(decimal maxWorkloadHours = 40.0m, decimal minAvailableHours = 1.0m);

        /// <summary>
        /// Calcula el nivel de saturación de un usuario (0-100%).
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="maxWorkloadHours">Máximo de horas consideradas como 100%</param>
        /// <returns>Porcentaje de saturación (0-100)</returns>
        Task<decimal> GetUserSaturationPercentageAsync(int userId, decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene recomendaciones de redistribución de carga de trabajo.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Lista de recomendaciones de redistribución</returns>
        Task<IEnumerable<WorkloadRecommendation>> GetWorkloadRedistributionRecommendationsAsync(decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Evalúa si es seguro asignar trabajo adicional a un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="additionalHours">Horas adicionales a asignar</param>
        /// <param name="maxWorkloadHours">Máximo de horas permitidas</param>
        /// <returns>True si es seguro asignar el trabajo adicional</returns>
        Task<bool> CanAssignAdditionalWorkAsync(int userId, decimal additionalHours, decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene estadísticas generales de saturación del sistema.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas antes de considerar saturado</param>
        /// <returns>Estadísticas de saturación del sistema</returns>
        Task<SystemSaturationStats> GetSystemSaturationStatsAsync(decimal maxWorkloadHours = 40.0m);
    }

    /// <summary>
    /// Información de saturación de un usuario.
    /// </summary>
    public class UserSaturationInfo
    {
        public int UserId { get; set; }
        public decimal CurrentWorkloadHours { get; set; }
        public decimal MaxWorkloadHours { get; set; }
        public decimal SaturationPercentage { get; set; }
        public int AssignedProductsCount { get; set; }
        public int UrgentProductsCount { get; set; }
        public int OverdueProductsCount { get; set; }
        public DateTime? EarliestDueDate { get; set; }
        public decimal AveragePriority { get; set; }
        public string SaturationLevel { get; set; } = string.Empty; // Low, Medium, High, Critical
    }

    /// <summary>
    /// Información de disponibilidad de un usuario.
    /// </summary>
    public class UserAvailabilityInfo
    {
        public int UserId { get; set; }
        public decimal CurrentWorkloadHours { get; set; }
        public decimal AvailableHours { get; set; }
        public decimal AvailabilityPercentage { get; set; }
        public int AssignedProductsCount { get; set; }
        public DateTime? LastAssignmentDate { get; set; }
        public string AvailabilityLevel { get; set; } = string.Empty; // High, Medium, Low
    }

    /// <summary>
    /// Recomendación de redistribución de carga de trabajo.
    /// </summary>
    public class WorkloadRecommendation
    {
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public decimal RecommendedHoursToTransfer { get; set; }
        public string Priority { get; set; } = string.Empty; // High, Medium, Low
        public string Reason { get; set; } = string.Empty;
        public IEnumerable<int> SuggestedProductIds { get; set; } = new List<int>();
        public decimal ImpactScore { get; set; }
    }

    /// <summary>
    /// Estadísticas de saturación del sistema.
    /// </summary>
    public class SystemSaturationStats
    {
        public int TotalActiveUsers { get; set; }
        public int SaturatedUsersCount { get; set; }
        public int AvailableUsersCount { get; set; }
        public decimal AverageSystemSaturation { get; set; }
        public decimal SystemEfficiency { get; set; }
        public decimal TotalWorkloadHours { get; set; }
        public decimal TotalCapacityHours { get; set; }
        public int TotalAssignedProducts { get; set; }
        public int TotalUrgentProducts { get; set; }
        public int TotalOverdueProducts { get; set; }
        public string OverallSystemHealth { get; set; } = string.Empty; // Excellent, Good, Warning, Critical
    }
}

