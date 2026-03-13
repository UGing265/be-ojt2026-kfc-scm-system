using Inventory.Domain.Entities;

namespace Inventory.Application.IServices
{
    public interface ISupplierService
    {
        Task<Supplier?> GetSupplierById(int id);
        Task<Supplier> CreateSupplier(Supplier supplier);

    }
}
