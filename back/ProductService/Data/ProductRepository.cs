using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data
{
    /// <summary>
    /// Implementación del repositorio de productos usando Entity Framework Core.
    /// Proporciona operaciones CRUD y consultas complejas para productos.
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _context;

        /// <summary>
        /// Constructor que recibe el contexto de base de datos.
        /// </summary>
        /// <param name="context">Contexto de Entity Framework</param>
        public ProductRepository(ProductDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Obtiene productos con paginación y filtros opcionales.
        /// </summary>
        public async Task<PagedResult<Product>> GetProductsAsync(int pageNumber = 1, int pageSize = 10, 
            string? nameFilter = null, string? categoryFilter = null, bool? isActiveFilter = null,
            string sortBy = "Name", string sortDirection = "asc")
        {
            var productsQuery = _context.Products.AsQueryable();

            // Aplicar filtros si están especificados
            if (!string.IsNullOrWhiteSpace(nameFilter))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(nameFilter));
            }

            if (!string.IsNullOrWhiteSpace(categoryFilter))
            {
                productsQuery = productsQuery.Where(p => p.Category == categoryFilter);
            }

            if (isActiveFilter.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.IsActive == isActiveFilter.Value);
            }

            // Aplicar ordenamiento
            productsQuery = ApplySorting(productsQuery, sortBy, sortDirection);

            // Contar el total de registros
            var totalCount = await productsQuery.CountAsync();

            // Aplicar paginación
            var items = await productsQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Product>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Obtiene un producto por su ID.
        /// </summary>
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        /// <summary>
        /// Crea un nuevo producto.
        /// </summary>
        public async Task<Product> CreateProductAsync(Product product)
        {
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        /// <summary>
        /// Actualiza un producto existente.
        /// </summary>
        public async Task<bool> UpdateProductAsync(Product product)
        {
            var existingProduct = await _context.Products.FindAsync(product.Id);
            if (existingProduct == null)
                return false;

            // Actualizar propiedades
            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Category = product.Category;
            existingProduct.ImageUrl = product.ImageUrl;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.IsActive = product.IsActive;
            existingProduct.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Elimina un producto por su ID.
        /// </summary>
        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Verifica si un producto existe por su ID.
        /// </summary>
        public async Task<bool> ProductExistsAsync(int id)
        {
            return await _context.Products.AnyAsync(p => p.Id == id);
        }

        /// <summary>
        /// Obtiene todas las categorías disponibles.
        /// </summary>
        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _context.Products
                .Where(p => p.IsActive)
                .Select(p => p.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        /// <summary>
        /// Guarda los cambios en la base de datos.
        /// </summary>
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Aplica el ordenamiento a la consulta según los parámetros especificados.
        /// </summary>
        private IQueryable<Product> ApplySorting(IQueryable<Product> query, string sortBy, string sortDirection)
        {
            var isDescending = sortDirection?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "name" => isDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
                "category" => isDescending ? query.OrderByDescending(p => p.Category) : query.OrderBy(p => p.Category),
                "price" => isDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
                "stock" => isDescending ? query.OrderByDescending(p => p.Stock) : query.OrderBy(p => p.Stock),
                "createdat" => isDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
                _ => query.OrderBy(p => p.Name) // Ordenamiento por defecto
            };
        }
    }
}
