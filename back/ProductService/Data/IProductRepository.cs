using ProductService.Models;

namespace ProductService.Data
{
    /// <summary>
    /// Interfaz que define las operaciones de acceso a datos para productos.
    /// Implementa el patrón Repository para abstraer el acceso a datos.
    /// </summary>
    public interface IProductRepository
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
        /// Crea un nuevo producto en la base de datos.
        /// </summary>
        /// <param name="product">Producto a crear</param>
        /// <returns>Producto creado con ID asignado</returns>
        Task<Product> CreateProductAsync(Product product);

        /// <summary>
        /// Actualiza un producto existente en la base de datos.
        /// </summary>
        /// <param name="product">Producto con los datos actualizados</param>
        /// <returns>True si la actualización fue exitosa</returns>
        Task<bool> UpdateProductAsync(Product product);

        /// <summary>
        /// Elimina un producto de la base de datos.
        /// </summary>
        /// <param name="id">ID del producto a eliminar</param>
        /// <returns>True si la eliminación fue exitosa</returns>
        Task<bool> DeleteProductAsync(int id);

        /// <summary>
        /// Verifica si un producto existe por su ID.
        /// </summary>
        /// <param name="id">ID del producto</param>
        /// <returns>True si el producto existe</returns>
        Task<bool> ProductExistsAsync(int id);

        /// <summary>
        /// Obtiene todas las categorías disponibles en el sistema.
        /// </summary>
        /// <returns>Lista de categorías únicas</returns>
        Task<IEnumerable<string>> GetCategoriesAsync();

        /// <summary>
        /// Guarda todos los cambios pendientes en la base de datos.
        /// </summary>
        /// <returns>Número de registros afectados</returns>
        Task<int> SaveChangesAsync();
    }

    /// <summary>
    /// Clase que representa un resultado paginado de productos.
    /// </summary>
    /// <typeparam name="T">Tipo de entidad en el resultado</typeparam>
    public class PagedResult<T>
    {
        /// <summary>
        /// Lista de elementos de la página actual.
        /// </summary>
        public IEnumerable<T> Items { get; set; } = new List<T>();

        /// <summary>
        /// Número total de elementos en toda la colección.
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Número de página actual.
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// Tamaño de la página.
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// Número total de páginas disponibles.
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        /// <summary>
        /// Indica si hay una página anterior disponible.
        /// </summary>
        public bool HasPreviousPage => PageNumber > 1;

        /// <summary>
        /// Indica si hay una página siguiente disponible.
        /// </summary>
        public bool HasNextPage => PageNumber < TotalPages;
    }
}
