using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data
{
    /// <summary>
    /// Contexto de base de datos para el microservicio de productos.
    /// Maneja la configuración y mapeo de entidades relacionadas con productos.
    /// </summary>
    public class ProductDbContext : DbContext
    {
        /// <summary>
        /// Constructor que recibe las opciones de configuración del contexto.
        /// </summary>
        /// <param name="options">Opciones de configuración del DbContext</param>
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// DbSet para la entidad Product.
        /// Permite realizar operaciones CRUD sobre los productos.
        /// </summary>
        public DbSet<Product> Products { get; set; }

        /// <summary>
        /// Configuración del modelo de datos y relaciones entre entidades.
        /// </summary>
        /// <param name="modelBuilder">Constructor del modelo de Entity Framework</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la entidad Product
            modelBuilder.Entity<Product>(entity =>
            {
                // Configuración del nombre de la tabla
                entity.ToTable("Products");

                // Configuración de índices para mejorar el rendimiento de consultas
                entity.HasIndex(p => p.Name).HasDatabaseName("IX_Products_Name");
                entity.HasIndex(p => p.Category).HasDatabaseName("IX_Products_Category");
                entity.HasIndex(p => p.IsActive).HasDatabaseName("IX_Products_IsActive");

                // Configuración de campos requeridos
                entity.Property(p => p.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(p => p.Category)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Description)
                    .HasMaxLength(1000);

                entity.Property(p => p.ImageUrl)
                    .HasMaxLength(500);

                // Configuración del campo Price con precisión decimal
                entity.Property(p => p.Price)
                    .HasColumnType("decimal(18,2)")
                    .HasPrecision(18, 2);

                // Configuración de campos de auditoría
                entity.Property(p => p.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(p => p.IsActive)
                    .HasDefaultValue(true);
            });
        }
    }
}
