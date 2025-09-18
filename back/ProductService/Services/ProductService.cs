using ProductService.Data;
using ProductService.Models;

namespace ProductService.Services
{
    /// <summary>
    /// Implementación del servicio de productos.
    /// Proporciona operaciones de negocio para la gestión de productos.
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        /// <summary>
        /// Constructor que recibe la dependencia del repositorio de productos.
        /// </summary>
        /// <param name="repository">Repositorio para acceso a datos de productos</param>
        public ProductService(IProductRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        /// <summary>
        /// Obtiene productos con paginación y filtros opcionales.
        /// </summary>
        public async Task<PagedResult<Product>> GetProductsAsync(int pageNumber = 1, int pageSize = 10, 
            string? nameFilter = null, string? categoryFilter = null, bool? isActiveFilter = null,
            string sortBy = "Name", string sortDirection = "asc")
        {
            // Validar parámetros de paginación
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize < 1 || pageSize > 100)
                pageSize = 10; // Límite máximo de 100 elementos por página

            return await _repository.GetProductsAsync(pageNumber, pageSize, nameFilter, categoryFilter, isActiveFilter, sortBy, sortDirection);
        }

        /// <summary>
        /// Obtiene un producto por su ID.
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            if (id <= 0)
                return null;

            return await _repository.GetProductByIdAsync(id);
        }

        /// <summary>
        /// Crea un nuevo producto en el sistema.
        /// </summary>
        public async Task<Product> CreateProductAsync(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            // Validar datos del producto
            ValidateProduct(product);

            return await _repository.CreateProductAsync(product);
        }

        /// <summary>
        /// Actualiza un producto existente en el sistema.
        /// </summary>
        public async Task<bool> UpdateProductAsync(int id, Product product)
        {
            if (id <= 0)
                return false;

            if (product == null)
                return false;

            // Verificar que el producto existe
            var existingProduct = await _repository.GetProductByIdAsync(id);
            if (existingProduct == null)
                return false;

            // Validar datos del producto
            ValidateProduct(product);

            // Asignar el ID correcto
            product.Id = id;

            return await _repository.UpdateProductAsync(product);
        }

        /// <summary>
        /// Elimina un producto del sistema.
        /// </summary>
        public async Task<bool> DeleteProductAsync(int id)
        {
            if (id <= 0)
                return false;

            return await _repository.DeleteProductAsync(id);
        }

        /// <summary>
        /// Obtiene todas las categorías disponibles en el sistema.
        /// </summary>
        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _repository.GetCategoriesAsync();
        }

        /// <summary>
        /// Valida si un producto existe y está activo.
        /// </summary>
        public async Task<bool> ValidateProductExistsAsync(int id)
        {
            if (id <= 0)
                return false;

            var product = await _repository.GetProductByIdAsync(id);
            return product != null && product.IsActive;
        }

        /// <summary>
        /// Obtiene el stock actual de un producto.
        /// </summary>
        public async Task<int> GetProductStockAsync(int id)
        {
            if (id <= 0)
                return 0;

            var product = await _repository.GetProductByIdAsync(id);
            return product?.Stock ?? 0;
        }

        /// <summary>
        /// Actualiza el stock de un producto.
        /// </summary>
        public async Task<bool> UpdateProductStockAsync(int id, int newStock)
        {
            if (id <= 0 || newStock < 0)
                return false;

            var product = await _repository.GetProductByIdAsync(id);
            if (product == null)
                return false;

            product.Stock = newStock;
            product.UpdatedAt = DateTime.UtcNow;

            return await _repository.UpdateProductAsync(product);
        }

        /// <summary>
        /// Valida los datos de un producto.
        /// </summary>
        /// <param name="product">Producto a validar</param>
        /// <exception cref="ArgumentException">Se lanza si los datos del producto no son válidos</exception>
        private void ValidateProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Name))
                throw new ArgumentException("El nombre del producto es obligatorio", nameof(product));

            if (string.IsNullOrWhiteSpace(product.Category))
                throw new ArgumentException("La categoría del producto es obligatoria", nameof(product));

            if (product.Price <= 0)
                throw new ArgumentException("El precio del producto debe ser mayor a 0", nameof(product));

            if (product.Stock < 0)
                throw new ArgumentException("El stock del producto no puede ser negativo", nameof(product));

            if (product.Name.Length > 200)
                throw new ArgumentException("El nombre del producto no puede exceder 200 caracteres", nameof(product));

            if (product.Category.Length > 100)
                throw new ArgumentException("La categoría del producto no puede exceder 100 caracteres", nameof(product));

            if (!string.IsNullOrEmpty(product.Description) && product.Description.Length > 1000)
                throw new ArgumentException("La descripción del producto no puede exceder 1000 caracteres", nameof(product));

            if (!string.IsNullOrEmpty(product.ImageUrl) && product.ImageUrl.Length > 500)
                throw new ArgumentException("La URL de imagen del producto no puede exceder 500 caracteres", nameof(product));
        }
    }
}
