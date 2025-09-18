using Microsoft.EntityFrameworkCore;
using TransactionService.Models;

namespace TransactionService.Data
{
    /// <summary>
    /// Implementación del repositorio de transacciones usando Entity Framework Core.
    /// Proporciona operaciones CRUD y consultas complejas para transacciones.
    /// </summary>
    public class TransactionRepository : ITransactionRepository
    {
        private readonly TransactionDbContext _context;

        /// <summary>
        /// Constructor que recibe el contexto de base de datos.
        /// </summary>
        /// <param name="context">Contexto de Entity Framework</param>
        public TransactionRepository(TransactionDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Obtiene transacciones con paginación y filtros opcionales.
        /// </summary>
        public async Task<PagedResult<Transaction>> GetTransactionsAsync(int pageNumber = 1, int pageSize = 10,
            int? productId = null, DateTime? startDate = null, DateTime? endDate = null, TransactionType? type = null,
            string sortBy = "Date", string sortDirection = "desc")
        {
            var transactionsQuery = _context.Transactions.AsQueryable();

            // Aplicar filtros si están especificados
            if (productId.HasValue && productId.Value > 0)
            {
                transactionsQuery = transactionsQuery.Where(t => t.ProductId == productId.Value);
            }

            if (startDate.HasValue)
            {
                transactionsQuery = transactionsQuery.Where(t => t.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                transactionsQuery = transactionsQuery.Where(t => t.Date <= endDate.Value);
            }

            if (type.HasValue)
            {
                transactionsQuery = transactionsQuery.Where(t => t.Type == type.Value);
            }

            // Aplicar ordenamiento
            transactionsQuery = ApplySorting(transactionsQuery, sortBy, sortDirection);

            // Contar el total de registros
            var totalCount = await transactionsQuery.CountAsync();

            // Aplicar paginación
            var items = await transactionsQuery
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Transaction>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        /// <summary>
        /// Obtiene una transacción por su ID.
        /// </summary>
        public async Task<Transaction?> GetTransactionByIdAsync(int id)
        {
            return await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        /// <summary>
        /// Crea una nueva transacción.
        /// </summary>
        public async Task<Transaction> CreateTransactionAsync(Transaction transaction)
        {
            transaction.CreatedAt = DateTime.UtcNow;
            transaction.CalculateTotalPrice(); // Asegurar que el precio total esté calculado

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        /// <summary>
        /// Actualiza una transacción existente.
        /// </summary>
        public async Task<bool> UpdateTransactionAsync(Transaction transaction)
        {
            var existingTransaction = await _context.Transactions.FindAsync(transaction.Id);
            if (existingTransaction == null)
                return false;

            // Actualizar propiedades
            existingTransaction.Date = transaction.Date;
            existingTransaction.Type = transaction.Type;
            existingTransaction.ProductId = transaction.ProductId;
            existingTransaction.Quantity = transaction.Quantity;
            existingTransaction.UnitPrice = transaction.UnitPrice;
            existingTransaction.Detail = transaction.Detail;
            
            // Recalcular el precio total
            existingTransaction.CalculateTotalPrice();

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Elimina una transacción por su ID.
        /// </summary>
        public async Task<bool> DeleteTransactionAsync(int id)
        {
            var transaction = await _context.Transactions.FindAsync(id);
            if (transaction == null)
                return false;

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Verifica si una transacción existe por su ID.
        /// </summary>
        public async Task<bool> TransactionExistsAsync(int id)
        {
            return await _context.Transactions.AnyAsync(t => t.Id == id);
        }

        /// <summary>
        /// Obtiene el historial de transacciones de un producto específico.
        /// </summary>
        public async Task<IEnumerable<Transaction>> GetProductTransactionHistoryAsync(int productId, 
            DateTime? startDate = null, DateTime? endDate = null, TransactionType? type = null)
        {
            var query = _context.Transactions.Where(t => t.ProductId == productId);

            if (startDate.HasValue)
            {
                query = query.Where(t => t.Date >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(t => t.Date <= endDate.Value);
            }

            if (type.HasValue)
            {
                query = query.Where(t => t.Type == type.Value);
            }

            return await query
                .OrderByDescending(t => t.Date)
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
        private IQueryable<Transaction> ApplySorting(IQueryable<Transaction> query, string sortBy, string sortDirection)
        {
            var isDescending = sortDirection?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "date" => isDescending ? query.OrderByDescending(t => t.Date) : query.OrderBy(t => t.Date),
                "productid" => isDescending ? query.OrderByDescending(t => t.ProductId) : query.OrderBy(t => t.ProductId),
                "type" => isDescending ? query.OrderByDescending(t => t.Type) : query.OrderBy(t => t.Type),
                "quantity" => isDescending ? query.OrderByDescending(t => t.Quantity) : query.OrderBy(t => t.Quantity),
                "totalprice" => isDescending ? query.OrderByDescending(t => t.TotalPrice) : query.OrderBy(t => t.TotalPrice),
                _ => query.OrderByDescending(t => t.Date) // Ordenamiento por defecto
            };
        }
    }
}
