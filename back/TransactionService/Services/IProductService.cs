namespace TransactionService.Services
{
    /// <summary>
    /// Interfaz que define las operaciones para comunicarse con el microservicio de productos.
    /// Permite validar productos y actualizar stock desde el microservicio de transacciones.
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Valida si un producto existe y está activo en el sistema.
        /// </summary>
        /// <param name="productId">ID del producto a validar</param>
        /// <returns>True si el producto existe y está activo</returns>
        Task<bool> ValidateProductExistsAsync(int productId);

        /// <summary>
        /// Obtiene el stock actual de un producto.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <returns>Stock actual del producto</returns>
        Task<int> GetProductStockAsync(int productId);

        /// <summary>
        /// Obtiene el precio actual de un producto.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <returns>Precio actual del producto</returns>
        Task<decimal> GetProductPriceAsync(int productId);

        /// <summary>
        /// Actualiza el stock de un producto después de una transacción.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <param name="quantity">Cantidad a ajustar (positiva para compras, negativa para ventas)</param>
        /// <returns>True si la actualización fue exitosa</returns>
        Task<bool> UpdateProductStockAsync(int productId, int quantity);

        /// <summary>
        /// Obtiene información básica de un producto.
        /// </summary>
        /// <param name="productId">ID del producto</param>
        /// <returns>Información básica del producto o null si no existe</returns>
        Task<ProductInfo?> GetProductInfoAsync(int productId);
    }

    /// <summary>
    /// Clase que representa información básica de un producto.
    /// </summary>
    public class ProductInfo
    {
        /// <summary>
        /// ID del producto.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del producto.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Categoría del producto.
        /// </summary>
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Precio actual del producto.
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Stock actual del producto.
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        /// Indica si el producto está activo.
        /// </summary>
        public bool IsActive { get; set; }
    }
}
