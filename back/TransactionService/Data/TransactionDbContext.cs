using Microsoft.EntityFrameworkCore;
using TransactionService.Models;

namespace TransactionService.Data
{
    /// <summary>
    /// Contexto de base de datos para el microservicio de transacciones.
    /// Maneja la configuración y mapeo de entidades relacionadas con transacciones.
    /// </summary>
    public class TransactionDbContext : DbContext
    {
        /// <summary>
        /// Constructor que recibe las opciones de configuración del contexto.
        /// </summary>
        /// <param name="options">Opciones de configuración del DbContext</param>
        public TransactionDbContext(DbContextOptions<TransactionDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// DbSet para la entidad Transaction.
        /// Permite realizar operaciones CRUD sobre las transacciones.
        /// </summary>
        public DbSet<Transaction> Transactions { get; set; }

        /// <summary>
        /// Configuración del modelo de datos y relaciones entre entidades.
        /// </summary>
        /// <param name="modelBuilder">Constructor del modelo de Entity Framework</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la entidad Transaction
            modelBuilder.Entity<Transaction>(entity =>
            {
                // Configuración del nombre de la tabla
                entity.ToTable("Transactions");

                // Configuración de índices para mejorar el rendimiento de consultas
                entity.HasIndex(t => t.ProductId).HasDatabaseName("IX_Transactions_ProductId");
                entity.HasIndex(t => t.Date).HasDatabaseName("IX_Transactions_Date");
                entity.HasIndex(t => t.Type).HasDatabaseName("IX_Transactions_Type");

                // Configuración del campo Type como string en la base de datos
                entity.Property(t => t.Type)
                    .HasConversion<string>()
                    .IsRequired()
                    .HasMaxLength(50);

                // Configuración de campos decimales con precisión
                entity.Property(t => t.UnitPrice)
                    .HasColumnType("decimal(18,2)")
                    .HasPrecision(18, 2);

                entity.Property(t => t.TotalPrice)
                    .HasColumnType("decimal(18,2)")
                    .HasPrecision(18, 2);

                // Configuración de campos de auditoría
                entity.Property(t => t.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                // Configuración de validaciones adicionales
                entity.Property(t => t.Detail)
                    .HasMaxLength(500);
            });
        }
    }
}
