using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductService.Models
{
    /// <summary>
    /// Entidad que representa un producto en el sistema de inventario.
    /// Contiene toda la información necesaria para la gestión de productos.
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Identificador único del producto.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Nombre del producto. Campo obligatorio.
        /// </summary>
        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Descripción detallada del producto.
        /// </summary>
        [StringLength(1000, ErrorMessage = "La descripción no puede exceder 1000 caracteres")]
        public string? Description { get; set; }

        /// <summary>
        /// Categoría a la que pertenece el producto (ej: Electrónicos, Ropa, Hogar).
        /// </summary>
        [Required(ErrorMessage = "La categoría del producto es obligatoria")]
        [StringLength(100, ErrorMessage = "La categoría no puede exceder 100 caracteres")]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// URL o ruta de la imagen del producto.
        /// </summary>
        [StringLength(500, ErrorMessage = "La URL de imagen no puede exceder 500 caracteres")]
        public string? ImageUrl { get; set; }

        /// <summary>
        /// Precio unitario del producto en la moneda base.
        /// </summary>
        [Required(ErrorMessage = "El precio del producto es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Price { get; set; }

        /// <summary>
        /// Cantidad disponible en stock del producto.
        /// </summary>
        [Required(ErrorMessage = "El stock es obligatorio")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }

        /// <summary>
        /// Fecha de creación del producto en el sistema.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Fecha de última modificación del producto.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Indica si el producto está activo en el sistema.
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
