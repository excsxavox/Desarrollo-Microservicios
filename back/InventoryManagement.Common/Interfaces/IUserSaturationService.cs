using InventoryManagement.Common.DTOs;

namespace InventoryManagement.Common.Interfaces
{
    /// <summary>
    /// Interfaz centralizada para servicio de evaluación de saturación de usuarios.
    /// Elimina duplicación entre ProductService y TransactionService.
    /// </summary>
    public interface IUserSaturationService
    {
        /// <summary>
        /// Evalúa si un usuario está saturado basado en su carga de trabajo actual.
        /// </summary>
        /// <param name="userId">ID del usuario a evaluar</param>
        /// <param name="maxWorkloadHours">Máximo de horas consideradas normales</param>
        /// <returns>Información de saturación del usuario</returns>
        Task<UserSaturationInfo> EvaluateUserSaturationAsync(int userId, decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene todos los usuarios saturados en el sistema.
        /// </summary>
        /// <param name="maxWorkloadHours">Umbral de horas para considerar saturación</param>
        /// <returns>Lista de usuarios saturados</returns>
        Task<IEnumerable<UserSaturationInfo>> GetSaturatedUsersAsync(decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene usuarios disponibles para nuevas asignaciones.
        /// </summary>
        /// <param name="maxWorkloadHours">Capacidad máxima considerada</param>
        /// <param name="availabilityThreshold">Umbral de disponibilidad (porcentaje)</param>
        /// <returns>Lista de usuarios disponibles</returns>
        Task<IEnumerable<UserWorkloadInfo>> GetAvailableUsersAsync(decimal maxWorkloadHours = 40.0m, decimal availabilityThreshold = 0.8m);

        /// <summary>
        /// Analiza la distribución de carga de trabajo en el sistema.
        /// </summary>
        /// <returns>Análisis completo de distribución de carga</returns>
        Task<WorkloadDistributionAnalysis> AnalyzeWorkloadDistributionAsync();

        /// <summary>
        /// Genera recomendaciones para redistribución de trabajo.
        /// </summary>
        /// <param name="targetEfficiency">Eficiencia objetivo del sistema (0-1)</param>
        /// <returns>Recomendaciones de redistribución</returns>
        Task<IEnumerable<WorkloadRebalanceRecommendation>> GenerateRebalanceRecommendationsAsync(decimal targetEfficiency = 0.8m);

        /// <summary>
        /// Verifica si es seguro asignar trabajo adicional a un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <param name="additionalHours">Horas adicionales a asignar</param>
        /// <param name="maxWorkloadHours">Límite máximo de horas</param>
        /// <returns>Resultado de verificación de seguridad</returns>
        Task<AssignmentSafetyCheck> CheckAssignmentSafetyAsync(int userId, decimal additionalHours, decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Obtiene estadísticas generales de saturación del sistema.
        /// </summary>
        /// <returns>Estadísticas de saturación</returns>
        Task<SystemSaturationStats> GetSystemSaturationStatsAsync();
    }

    /// <summary>
    /// Información de saturación de un usuario específico.
    /// </summary>
    public class UserSaturationInfo
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public bool IsSaturated { get; set; }
        public decimal CurrentWorkloadHours { get; set; }
        public decimal MaxCapacityHours { get; set; }
        public decimal SaturationPercentage { get; set; }
        public SaturationLevel SaturationLevel { get; set; }
        public List<string> SaturationFactors { get; set; } = new();
        public List<string> Recommendations { get; set; } = new();
        public DateTime EvaluatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Análisis de distribución de carga de trabajo en el sistema.
    /// </summary>
    public class WorkloadDistributionAnalysis
    {
        public int TotalUsers { get; set; }
        public int SaturatedUsers { get; set; }
        public int AvailableUsers { get; set; }
        public decimal AverageWorkloadPercentage { get; set; }
        public decimal SystemEfficiency { get; set; }
        public Dictionary<WorkloadCategory, int> UsersByCategory { get; set; } = new();
        public List<UserWorkloadInfo> TopOverloadedUsers { get; set; } = new();
        public List<UserWorkloadInfo> TopAvailableUsers { get; set; } = new();
        public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Recomendación para rebalancear la carga de trabajo.
    /// </summary>
    public class WorkloadRebalanceRecommendation
    {
        public int FromUserId { get; set; }
        public string FromUserName { get; set; } = string.Empty;
        public int ToUserId { get; set; }
        public string ToUserName { get; set; } = string.Empty;
        public int ItemsToMove { get; set; }
        public decimal HoursToMove { get; set; }
        public string RecommendationReason { get; set; } = string.Empty;
        public decimal ExpectedImprovementPercentage { get; set; }
        public RebalancePriority Priority { get; set; }
    }

    /// <summary>
    /// Verificación de seguridad para nuevas asignaciones.
    /// </summary>
    public class AssignmentSafetyCheck
    {
        public bool IsSafe { get; set; }
        public decimal CurrentWorkload { get; set; }
        public decimal ProjectedWorkload { get; set; }
        public decimal SafetyMargin { get; set; }
        public RiskLevel RiskLevel { get; set; }
        public List<string> Warnings { get; set; } = new();
        public List<string> Recommendations { get; set; } = new();
    }

    /// <summary>
    /// Estadísticas generales de saturación del sistema.
    /// </summary>
    public class SystemSaturationStats
    {
        public int TotalActiveUsers { get; set; }
        public int SaturatedUsersCount { get; set; }
        public decimal SystemSaturationPercentage { get; set; }
        public decimal AverageUserWorkload { get; set; }
        public decimal SystemEfficiency { get; set; }
        public SystemHealthLevel HealthLevel { get; set; }
        public List<string> SystemRecommendations { get; set; } = new();
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Niveles de saturación de usuario.
    /// </summary>
    public enum SaturationLevel
    {
        Low,
        Normal,
        High,
        Critical
    }

    /// <summary>
    /// Prioridad de rebalanceo de carga.
    /// </summary>
    public enum RebalancePriority
    {
        Low,
        Medium,
        High,
        Critical
    }

    /// <summary>
    /// Nivel de riesgo para asignaciones.
    /// </summary>
    public enum RiskLevel
    {
        Low,
        Medium,
        High,
        Critical
    }

    /// <summary>
    /// Nivel de salud del sistema.
    /// </summary>
    public enum SystemHealthLevel
    {
        Excellent,
        Good,
        Warning,
        Critical
    }
}
