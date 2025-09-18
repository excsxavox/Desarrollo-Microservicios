using ProductService.Models;
using ProductService.Data;

namespace ProductService.Services
{
    /// <summary>
    /// Interfaz que define las operaciones de negocio para productos.
    /// Proporciona una capa de abstracción entre el controlador y el repositorio.
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Obtiene todos los productos con paginación y filtros opcionales.
        /// </summary>
        /// <param name="pageNumber">Número de página (comienza en 1)</param>
        /// <param name="pageSize">Tamaño de la página</param>
        /// <param name="nameFilter">Filtro por nombre del producto</param>
        /// <param name="categoryFilter">Filtro por categoría del producto</param>
        /// <param name="isActiveFilter">Filtro por productos activos solamente</param>
        /// <param name="sortBy">Campo por el cual ordenar los resultados</param>
        /// <param name="sortDirection">Dirección del ordenamiento (ascendente o descendente)</param>
        /// <returns>Resultado paginado de productos</returns>
        Task<PagedResult<Product>> GetProductsAsync(int pageNumber = 1, int pageSize = 10, 
            string? nameFilter = null, string? categoryFilter = null, bool? isActiveFilter = null,
            string sortBy = "Name", string sortDirection = "asc");

        /// <summary>
        /// Obtiene un producto específico por su ID.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>Producto encontrado o null si no existe</returns>
        Task<Product?> GetProductByIdAsync(int id);

        /// <summary>
        /// Crea un nuevo producto en el sistema.
        /// </summary>
        /// <param name="product">Producto a crear</param>
        /// <returns>Producto creado con ID asignado</returns>
        Task<Product> CreateProductAsync(Product product);

        /// <summary>
        /// Actualiza un producto existente en el sistema.
        /// </summary>
        /// <param name="id">ID del producto a actualizar</param>
        /// <param name="product">Producto con los datos actualizados</param>
        /// <returns>True si la actualización fue exitosa</returns>
        Task<bool> UpdateProductAsync(int id, Product product);

        /// <summary>
        /// Elimina un producto del sistema.
        /// </summary>
        /// <param name="id">ID del producto a eliminar</param>
        /// <returns>True si la eliminación fue exitosa</returns>
        Task<bool> DeleteProductAsync(int id);

        /// <summary>
        /// Obtiene todas las categorías disponibles en el sistema.
        /// </summary>
        /// <returns>Lista de categorías únicas</returns>
        Task<IEnumerable<string>> GetCategoriesAsync();

        /// <summary>
        /// Valida si un producto existe y está activo.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>True si el producto existe y está activo</returns>
        Task<bool> ValidateProductExistsAsync(int id);

        /// <summary>
        /// Obtiene el stock actual de un producto.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>Stock actual del producto</returns>
        Task<int> GetProductStockAsync(int id);

        /// <summary>
        /// Actualiza el stock de un producto.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <param name="newStock">Nuevo stock del producto</param>
        /// <returns>True si la actualización fue exitosa</returns>
        Task<bool> UpdateProductStockAsync(int id, int newStock);
    }
}
