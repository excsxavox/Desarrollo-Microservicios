using ProductService.Models;

namespace ProductService.Services
{
    /// <summary>
    /// Interfaz para el servicio de asignación inteligente de trabajo.
    /// </summary>
    public interface IWorkAssignmentService
    {
        /// <summary>
        /// Obtiene la lista de usuarios saturados basado en su carga de trabajo actual.
        /// </summary>
        /// <param name="maxWorkloadHours">Máximo de horas de trabajo antes de considerar saturado</param>
        /// <returns>Lista de IDs de usuarios saturados</returns>
        Task<IEnumerable<int>> GetSaturatedUsersAsync(decimal maxWorkloadHours = 40.0m);

        /// <summary>
        /// Asigna trabajo de manera inteligente basado en prioridad, fechas y carga de usuarios.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <param name="availableUserIds">Lista de usuarios disponibles</param>
        /// <param name="assignedBy">ID del usuario que asigna</param>
        /// <returns>Resultado de la asignación</returns>
        Task<WorkAssignmentResult> AssignWorkIntelligentlyAsync(int productId, IEnumerable<int> availableUserIds, int assignedBy);

        /// <summary>
        /// Prioriza productos basado en fechas límite y urgencia.
        /// </summary>
        /// <param name="products">Lista de productos a priorizar</param>
        /// <returns>Productos ordenados por prioridad</returns>
        IEnumerable<Product> PrioritizeProductsByDates(IEnumerable<Product> products);

        /// <summary>
        /// Calcula la carga de trabajo actual de un usuario.
        /// </summary>
        /// <param name="userId">ID del usuario</param>
        /// <returns>Horas totales de trabajo asignadas</returns>
        Task<decimal> GetUserWorkloadAsync(int userId);

        /// <summary>
        /// Obtiene recomendaciones de asignación para productos pendientes.
        /// </summary>
        /// <returns>Lista de recomendaciones de asignación</returns>
        Task<IEnumerable<WorkAssignmentRecommendation>> GetAssignmentRecommendationsAsync();
    }

    /// <summary>
    /// Resultado de una asignación de trabajo.
    /// </summary>
    public class WorkAssignmentResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? AssignedUserId { get; set; }
        public DateTime? AssignedDate { get; set; }
        public string? ReasonCode { get; set; }
    }

    /// <summary>
    /// Recomendación de asignación de trabajo.
    /// </summary>
    public class WorkAssignmentRecommendation
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int RecommendedUserId { get; set; }
        public string RecommendedUserName { get; set; } = string.Empty;
        public decimal Priority { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime? SuggestedDueDate { get; set; }
    }
}

