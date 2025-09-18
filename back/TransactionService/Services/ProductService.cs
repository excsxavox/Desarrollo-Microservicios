using System.Text.Json;

namespace TransactionService.Services
{
    /// <summary>
    /// Implementación del servicio para comunicarse con el microservicio de productos.
    /// Utiliza HttpClient para realizar llamadas HTTP a la API de productos.
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ProductService> _logger;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor que recibe las dependencias necesarias.
        /// </summary>
        /// <param name="httpClient">Cliente HTTP para realizar llamadas a la API</param>
        /// <param name="logger">Logger para registrar eventos</param>
        /// <param name="configuration">Configuración de la aplicación</param>
        public ProductService(HttpClient httpClient, ILogger<ProductService> logger, IConfiguration configuration)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        /// <summary>
        /// Valida si un producto existe y está activo en el sistema.
        /// </summary>
        public async Task<bool> ValidateProductExistsAsync(int productId)
        {
            try
            {
                var productInfo = await GetProductInfoAsync(productId);
                return productInfo != null && productInfo.IsActive;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al validar producto con ID: {ProductId}", productId);
                return false;
            }
        }

        /// <summary>
        /// Obtiene el stock actual de un producto.
        /// </summary>
        public async Task<int> GetProductStockAsync(int productId)
        {
            try
            {
                var productInfo = await GetProductInfoAsync(productId);
                return productInfo?.Stock ?? 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener stock del producto con ID: {ProductId}", productId);
                return 0;
            }
        }

        /// <summary>
        /// Obtiene el precio actual de un producto.
        /// </summary>
        public async Task<decimal> GetProductPriceAsync(int productId)
        {
            try
            {
                var productInfo = await GetProductInfoAsync(productId);
                return productInfo?.Price ?? 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener precio del producto con ID: {ProductId}", productId);
                return 0;
            }
        }

        /// <summary>
        /// Actualiza el stock de un producto después de una transacción.
        /// </summary>
        public async Task<bool> UpdateProductStockAsync(int productId, int quantity)
        {
            try
            {
                var stockUpdateRequest = new { stock = quantity };
                var json = JsonSerializer.Serialize(stockUpdateRequest);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"api/products/{productId}/stock", content);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Stock del producto {ProductId} actualizado exitosamente con cantidad {Quantity}", productId, quantity);
                    return true;
                }
                else
                {
                    _logger.LogWarning("Error al actualizar stock del producto {ProductId}. Status: {StatusCode}", productId, response.StatusCode);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar stock del producto con ID: {ProductId}", productId);
                return false;
            }
        }

        /// <summary>
        /// Obtiene información básica de un producto.
        /// </summary>
        public async Task<ProductInfo?> GetProductInfoAsync(int productId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/products/{productId}");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var product = JsonSerializer.Deserialize<ProductInfo>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return product;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _logger.LogWarning("Producto con ID {ProductId} no encontrado", productId);
                    return null;
                }
                else
                {
                    _logger.LogWarning("Error al obtener producto con ID {ProductId}. Status: {StatusCode}", productId, response.StatusCode);
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener información del producto con ID: {ProductId}", productId);
                return null;
            }
        }
    }
}
