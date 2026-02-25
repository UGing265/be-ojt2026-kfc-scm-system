using Authentication.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace System.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly AuthenticationContext _context;
        private IDbContextTransaction? _currentTransaction; //save transaction present
        private bool _disposed = false; // To manage the disposal

        //  public INewsRepository News { get; }


        public UnitOfWork(AuthenticationContext context)
        {
            _context = context;
            // News = new NewsRepository(_context);



        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_currentTransaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress.");
            }
            _currentTransaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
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
            return await _context.SaveChangesAsync(cancellationToken);
        }

        // Release unmanaged resources to avoid memory leaks
        protected virtual void Dispose(bool disposing)
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
