using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class ProductLotService : IProductLotService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductLotService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductLot?> GetProductLotByLotIdAndProductId(int productId, int lotId)
        {
            if (productId <= 0) throw new ArgumentException("Invalid product id");
            if (lotId <= 0) throw new ArgumentException("Invalid lot id");

            return await _unitOfWork.ProductLot.GetProductLotByLotIdAndProductId(productId, lotId);
        }

        public async Task<ProductLot> CreateProductLot(ProductLot productLot)
        {
            if (productLot == null) throw new ArgumentNullException(nameof(productLot));
            if (productLot.ProductId <= 0) throw new ArgumentException("Invalid product id");

            await _unitOfWork.ProductLot.CreateProductLot(productLot);
            await _unitOfWork.SaveChangesAsync();
            return productLot;
        }
        public async Task<ProductLot?> GetByIdAsync(int id)
        {
            if (id <= 0) throw new ArgumentException("Invalid lot id");
            return await _unitOfWork.ProductLot.GetByIdAsync(id);
        }
    }

}
