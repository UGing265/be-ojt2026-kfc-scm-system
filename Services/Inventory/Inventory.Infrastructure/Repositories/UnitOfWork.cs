using Inventory.Application.IRepositories;
using Inventory.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Inventory.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly InventoryDbContext _inventoryDb;
        private bool _disposed = false; 
        private IDbContextTransaction? _currentTransaction;

        public ICategoryRepository Category { get; }



        public UnitOfWork(InventoryDbContext inventoryDb)
        {
            _inventoryDb = inventoryDb;

            Category = new CategoryRepository(_inventoryDb);
        }
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress.");
            }
            _currentTransaction = await _inventoryDb.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await _inventoryDb.SaveChangesAsync(cancellationToken);
                await _currentTransaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await RollbackTransactionAsync(cancellationToken);
                throw;
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction == null)
            {
                return;
            }
            try
            {
                await _currentTransaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                if (_currentTransaction != null)
                {
                    await _currentTransaction.DisposeAsync();
                    _currentTransaction = null;
                }
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // help save changes in a single transaction
            return await _inventoryDb.SaveChangesAsync(cancellationToken);
        }

        // Release unmanaged resources to avoid memory leaks
        protected virtual void Dispose(bool disposing)
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
