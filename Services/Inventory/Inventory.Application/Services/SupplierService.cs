using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SupplierService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Supplier?> GetSupplierById(int id)
        {
            if (id <= 0) throw new ArgumentException("Invalid supplier id");
            return await _unitOfWork.Supplier.GetSupplierById(id);
        }

        public async Task<Supplier> CreateSupplier(Supplier supplier)
        {
            if (supplier == null) throw new ArgumentNullException(nameof(supplier));
            if (string.IsNullOrWhiteSpace(supplier.Name)) throw new ArgumentException("Supplier name cannot be empty");

            await _unitOfWork.Supplier.CreateSupplier(supplier);
            await _unitOfWork.SaveChangesAsync();
            return supplier;
        }
    }

}
