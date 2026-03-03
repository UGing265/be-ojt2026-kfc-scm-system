namespace Inventory.Application.IRepositories
{
    public interface IUnitOfWork
    {       
        // interface repository
        ICategoryRepository Category { get; }






        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        Task CommitTransactionAsync(CancellationToken cancellationToken = default);

        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
