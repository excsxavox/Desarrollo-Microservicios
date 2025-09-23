using Microsoft.AspNetCore.Mvc;
using WorkItemService.Models;
using WorkItemService.Services;

namespace WorkItemService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkItemController : ControllerBase
    {
        private readonly IWorkItemService _workItemService;
        private readonly ILogger<WorkItemController> _logger;

        public WorkItemController(IWorkItemService workItemService, ILogger<WorkItemController> logger)
        {
            _workItemService = workItemService ?? throw new ArgumentNullException(nameof(workItemService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Obtiene una lista de elementos de trabajo con filtros opcionales.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<WorkItem>), 200)]
        public async Task<IActionResult> GetWorkItems(
            [FromQuery] int? assignedTo = null,
            [FromQuery] string? status = null,
            [FromQuery] string? priority = null)
        {
            try
            {
                var workItems = await _workItemService.GetWorkItemsAsync(assignedTo, status, priority);
                return Ok(workItems);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener elementos de trabajo");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene un elemento de trabajo específico por ID.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(WorkItem), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetWorkItem(int id)
        {
            try
            {
                var workItem = await _workItemService.GetWorkItemByIdAsync(id);
                if (workItem == null)
                    return NotFound($"Elemento de trabajo con ID {id} no encontrado");

                return Ok(workItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener elemento de trabajo con ID: {WorkItemId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Crea un nuevo elemento de trabajo.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(WorkItem), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateWorkItem([FromBody] WorkItem workItem)
        {
            if (workItem == null)
                return BadRequest("Los datos del elemento de trabajo son requeridos");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var createdWorkItem = await _workItemService.CreateWorkItemAsync(workItem);
                return CreatedAtAction(nameof(GetWorkItem), new { id = createdWorkItem.Id }, createdWorkItem);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear elemento de trabajo");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear elemento de trabajo");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Actualiza un elemento de trabajo existente.
        /// </summary>
        [HttpPut("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateWorkItem(int id, [FromBody] WorkItem workItem)
        {
            if (id != workItem.Id)
                return BadRequest("El ID de la URL no coincide con el ID del elemento de trabajo");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _workItemService.UpdateWorkItemAsync(id, workItem);
                if (!result)
                    return NotFound($"Elemento de trabajo con ID {id} no encontrado");

                return Ok(new { message = "Elemento de trabajo actualizado exitosamente", id = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar elemento de trabajo con ID: {WorkItemId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Elimina un elemento de trabajo.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> DeleteWorkItem(int id)
        {
            try
            {
                var result = await _workItemService.DeleteWorkItemAsync(id);
                if (!result)
                    return NotFound($"Elemento de trabajo con ID {id} no encontrado");

                return Ok(new { message = "Elemento de trabajo eliminado exitosamente", id = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar elemento de trabajo con ID: {WorkItemId}", id);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Asigna un elemento de trabajo a un usuario.
        /// </summary>
        [HttpPost("{workItemId}/assign")]
        [ProducesResponseType(typeof(WorkAssignment), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> AssignWorkItem(
            int workItemId,
            [FromBody] AssignWorkItemRequest request)
        {
            if (request == null)
                return BadRequest("Los datos de asignación son requeridos");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var assignment = await _workItemService.AssignWorkItemAsync(
                    workItemId, 
                    request.AssignedTo, 
                    request.AssignedBy, 
                    request.DueDate, 
                    request.Notes);

                _logger.LogInformation("Elemento de trabajo {WorkItemId} asignado a usuario {AssignedTo}", workItemId, request.AssignedTo);
                return Ok(assignment);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error al asignar elemento de trabajo {WorkItemId}", workItemId);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar elemento de trabajo {WorkItemId}", workItemId);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Actualiza el estado de un elemento de trabajo.
        /// </summary>
        [HttpPut("{workItemId}/status")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateWorkItemStatus(
            int workItemId,
            [FromBody] UpdateStatusRequest request)
        {
            if (request == null)
                return BadRequest("Los datos de actualización de estado son requeridos");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _workItemService.UpdateWorkItemStatusAsync(
                    workItemId, 
                    request.NewStatus, 
                    request.UpdatedBy, 
                    request.ActualHours, 
                    request.Notes);

                if (!result)
                    return NotFound($"Elemento de trabajo con ID {workItemId} no encontrado");

                return Ok(new { message = "Estado actualizado exitosamente", workItemId = workItemId, status = request.NewStatus });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar estado del elemento de trabajo {WorkItemId}", workItemId);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene asignaciones de trabajo con filtros opcionales.
        /// </summary>
        [HttpGet("assignments")]
        [ProducesResponseType(typeof(IEnumerable<WorkAssignment>), 200)]
        public async Task<IActionResult> GetWorkAssignments(
            [FromQuery] int? workItemId = null,
            [FromQuery] int? assignedTo = null)
        {
            try
            {
                var assignments = await _workItemService.GetWorkAssignmentsAsync(workItemId, assignedTo);
                return Ok(assignments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener asignaciones de trabajo");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene elementos de trabajo por usuario y relevancia.
        /// </summary>
        [HttpGet("user/{userId}/relevance")]
        [ProducesResponseType(typeof(IEnumerable<WorkItem>), 200)]
        public async Task<IActionResult> GetWorkItemsByUserAndRelevance(
            int userId,
            [FromQuery] int minRelevance = 1,
            [FromQuery] int maxRelevance = 10,
            [FromQuery] string? status = null)
        {
            try
            {
                var workItems = await _workItemService.GetWorkItemsByUserAndRelevanceAsync(userId, minRelevance, maxRelevance, status);
                return Ok(workItems);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener elementos de trabajo por usuario y relevancia");
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene el historial de un elemento de trabajo.
        /// </summary>
        [HttpGet("{workItemId}/history")]
        [ProducesResponseType(typeof(IEnumerable<WorkItemHistory>), 200)]
        public async Task<IActionResult> GetWorkItemHistory(int workItemId)
        {
            try
            {
                var history = await _workItemService.GetWorkItemHistoryAsync(workItemId);
                return Ok(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener historial del elemento de trabajo {WorkItemId}", workItemId);
                return StatusCode(500, "Error interno del servidor");
            }
        }

        /// <summary>
        /// Obtiene estadísticas de elementos de trabajo.
        /// </summary>
        [HttpGet("statistics")]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<IActionResult> GetWorkItemStatistics(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] int? userId = null)
        {
            try
            {
                var statistics = await _workItemService.GetWorkItemStatisticsAsync(startDate, endDate, userId);
                return Ok(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas de elementos de trabajo");
                return StatusCode(500, "Error interno del servidor");
            }
        }
    }

    // DTOs para las requests
    public class AssignWorkItemRequest
    {
        public int AssignedTo { get; set; }
        public int AssignedBy { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Notes { get; set; }
    }

    public class UpdateStatusRequest
    {
        public string NewStatus { get; set; } = string.Empty;
        public int UpdatedBy { get; set; }
        public decimal? ActualHours { get; set; }
        public string? Notes { get; set; }
    }
}

