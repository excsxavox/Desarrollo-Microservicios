using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TransactionService.Models
{
    /// <summary>
    /// Enum que define los tipos de transacciones disponibles en el sistema.
    /// </summary>
    public enum TransactionType
    {
        /// <summary>
        /// Transacción de compra de productos (aumenta el stock).
        /// </summary>
        Purchase = 1,

        /// <summary>
        /// Transacción de venta de productos (disminuye el stock).
        /// </summary>
        Sale = 2
    }

    /// <summary>
    /// Entidad que representa una transacción en el sistema de inventario.
    /// Registra todas las operaciones de compra y venta de productos.
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// Identificador único de la transacción.
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Fecha y hora en que se realizó la transacción.
        /// </summary>
        [Required(ErrorMessage = "La fecha de la transacción es obligatoria")]
        public DateTime Date { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Tipo de transacción (Compra o Venta).
        /// </summary>
        [Required(ErrorMessage = "El tipo de transacción es obligatorio")]
        [EnumDataType(typeof(TransactionType))]
        public TransactionType Type { get; set; }

        /// <summary>
        /// ID del producto involucrado en la transacción.
        /// </summary>
        [Required(ErrorMessage = "El ID del producto es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El ID del producto debe ser un número positivo")]
        public int ProductId { get; set; }

        /// <summary>
        /// Cantidad de productos involucrados en la transacción.
        /// </summary>
        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Quantity { get; set; }

        /// <summary>
        /// Precio unitario del producto en el momento de la transacción.
        /// </summary>
        [Required(ErrorMessage = "El precio unitario es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio unitario debe ser mayor a 0")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Precio total de la transacción (Cantidad × Precio Unitario).
        /// </summary>
        [Required(ErrorMessage = "El precio total es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio total debe ser mayor a 0")]
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// Detalles adicionales de la transacción (opcional).
        /// </summary>
        [StringLength(500, ErrorMessage = "El detalle no puede exceder 500 caracteres")]
        public string? Detail { get; set; }

        /// <summary>
        /// Fecha de creación del registro en el sistema.
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Calcula el precio total basado en la cantidad y precio unitario.
        /// </summary>
        public void CalculateTotalPrice()
        {
            TotalPrice = Quantity * UnitPrice;
        }
    }
}
