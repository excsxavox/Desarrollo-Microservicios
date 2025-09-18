using Microsoft.AspNetCore.Mvc;
using ProductService.Models;
using ProductService.Services;
using ProductService.Data;

namespace ProductService.Controllers
{
    /// <summary>
    /// Controlador REST para la gestión de productos.
    /// Proporciona endpoints para CRUD completo de productos con filtros y paginación.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        /// <summary>
        /// Constructor que recibe las dependencias necesarias.
        /// </summary>
        /// <param name="productService">Servicio de productos</param>
        /// <param name="logger">Logger para registrar eventos</param>
        public ProductsController(IProductService productService, ILogger<ProductsController> logger)
        {
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Obtiene una lista paginada de productos con filtros opcionales.
        /// </summary>
        /// <param name="pageNumber">Número de página (por defecto 1)</param>
        /// <param name="pageSize">Tamaño de página (por defecto 10)</param>
        /// <param name="nameFilter">Filtro por nombre del producto</param>
        /// <param name="categoryFilter">Filtro por categoría</param>
        /// <param name="isActiveFilter">Filtro por productos activos</param>
        /// <param name="sortBy">Campo por el cual ordenar</param>
        /// <param name="sortDirection">Dirección del ordenamiento (asc/desc)</param>
        /// <returns>Lista paginada de productos</returns>
        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<Product>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetProducts(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? nameFilter = null,
            [FromQuery] string? categoryFilter = null,
            [FromQuery] bool? isActiveFilter = null,
            [FromQuery] string sortBy = "Name",
            [FromQuery] string sortDirection = "asc")
        {
            try
            {
                _logger.LogInformation("Obteniendo productos - Página: {PageNumber}, Tamaño: {PageSize}", pageNumber, pageSize);

                var result = await _productService.GetProductsAsync(pageNumber, pageSize, nameFilter, categoryFilter, isActiveFilter, sortBy, sortDirection);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener productos");
                return StatusCode(500, "Error interno del servidor al obtener productos.");
            }
        }

        /// <summary>
        /// Obtiene un producto específico por su ID.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>Producto encontrado o 404 si no existe</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Product), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetProduct(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID del producto debe ser un número positivo.");
            }

            try
            {
                _logger.LogInformation("Obteniendo producto con ID: {ProductId}", id);

                var product = await _productService.GetProductByIdAsync(id);
                
                if (product == null)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado", id);
                    return NotFound($"Producto con ID {id} no encontrado.");
                }
                
                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor al obtener el producto.");
            }
        }

        /// <summary>
        /// Crea un nuevo producto en el sistema.
        /// </summary>
        /// <param name="product">Producto a crear</param>
        /// <returns>Producto creado con ID asignado</returns>
        [HttpPost]
        [ProducesResponseType(typeof(Product), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CreateProduct([FromBody] Product product)
        {
            if (product == null)
            {
                return BadRequest("Los datos del producto son requeridos.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation("Creando nuevo producto: {ProductName}", product.Name);

                var createdProduct = await _productService.CreateProductAsync(product);
                
                _logger.LogInformation("Producto creado exitosamente con ID: {ProductId}", createdProduct.Id);
                
                return CreatedAtAction(nameof(GetProduct), new { id = createdProduct.Id }, createdProduct);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al crear producto");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear producto");
                return StatusCode(500, "Error interno del servidor al crear el producto.");
            }
        }

        /// <summary>
        /// Actualiza un producto existente.
        /// </summary>
        /// <param name="id">ID del producto a actualizar</param>
        /// <param name="product">Producto con los datos actualizados</param>
        /// <returns>200 OK si la actualización fue exitosa</returns>
        [HttpPut("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
        {
            if (id != product.Id)
            {
                return BadRequest("El ID de la URL no coincide con el ID del producto.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation("Actualizando producto con ID: {ProductId}", id);

                var result = await _productService.UpdateProductAsync(id, product);
                
                if (!result)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado para actualizar", id);
                    return NotFound($"Producto con ID {id} no encontrado.");
                }
                
                _logger.LogInformation("Producto con ID {ProductId} actualizado exitosamente", id);
                return Ok(new { message = "Producto actualizado exitosamente", id = id });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Error de validación al actualizar producto con ID: {ProductId}", id);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor al actualizar el producto.");
            }
        }

        /// <summary>
        /// Elimina un producto del sistema.
        /// </summary>
        /// <param name="id">ID del producto a eliminar</param>
        /// <returns>200 OK si la eliminación fue exitosa</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID del producto debe ser un número positivo.");
            }

            try
            {
                _logger.LogInformation("Eliminando producto con ID: {ProductId}", id);

                var result = await _productService.DeleteProductAsync(id);
                
                if (!result)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado para eliminar", id);
                    return NotFound($"Producto con ID {id} no encontrado.");
                }
                
                _logger.LogInformation("Producto con ID {ProductId} eliminado exitosamente", id);
                return Ok(new { message = "Producto eliminado exitosamente", id = id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor al eliminar el producto.");
            }
        }

        /// <summary>
        /// Obtiene todas las categorías disponibles en el sistema.
        /// </summary>
        /// <returns>Lista de categorías únicas</returns>
        [HttpGet("categories")]
        [ProducesResponseType(typeof(IEnumerable<string>), 200)]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                _logger.LogInformation("Obteniendo categorías de productos");

                var categories = await _productService.GetCategoriesAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener categorías");
                return StatusCode(500, "Error interno del servidor al obtener categorías.");
            }
        }

        /// <summary>
        /// Obtiene el stock actual de un producto.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>Stock actual del producto</returns>
        [HttpGet("{id}/stock")]
        [ProducesResponseType(typeof(int), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetProductStock(int id)
        {
            if (id <= 0)
            {
                return BadRequest("El ID del producto debe ser un número positivo.");
            }

            try
            {
                _logger.LogInformation("Obteniendo stock del producto con ID: {ProductId}", id);

                var stock = await _productService.GetProductStockAsync(id);
                return Ok(new { productId = id, stock = stock });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener stock del producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor al obtener el stock del producto.");
            }
        }

        /// <summary>
        /// Actualiza el stock de un producto.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <param name="stock">Nuevo stock del producto</param>
        /// <returns>200 OK si la actualización fue exitosa</returns>
        [HttpPut("{id}/stock")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> UpdateProductStock(int id, [FromBody] int stock)
        {
            if (id <= 0)
            {
                return BadRequest("El ID del producto debe ser un número positivo.");
            }

            if (stock < 0)
            {
                return BadRequest("El stock no puede ser negativo.");
            }

            try
            {
                _logger.LogInformation("Actualizando stock del producto con ID: {ProductId} a {Stock}", id, stock);

                var result = await _productService.UpdateProductStockAsync(id, stock);
                
                if (!result)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado para actualizar stock", id);
                    return NotFound($"Producto con ID {id} no encontrado.");
                }
                
                _logger.LogInformation("Stock del producto con ID {ProductId} actualizado exitosamente a {Stock}", id, stock);
                return Ok(new { message = "Stock actualizado exitosamente", productId = id, stock = stock });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar stock del producto con ID: {ProductId}", id);
                return StatusCode(500, "Error interno del servidor al actualizar el stock del producto.");
            }
        }
    }
}
