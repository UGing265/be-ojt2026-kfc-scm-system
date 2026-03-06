using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;
using BuildingBlocks.Exceptions;

namespace Inventory.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        var products = await _unitOfWork.Product.GetAllActiveAsync();

        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetArchivedAsync()
    {
        var products = await _unitOfWork.Product.GetAllArchivedAsync();

        return products.Select(MapToDto);
    }

    public async Task<ProductDto> GetByIdAsync(int id)
    {
        var product = await _unitOfWork.Product.GetByIdAsync(id);
        if (product == null)
            throw new NotFoundException($"Product with ID {id} was not found.");

        return MapToDto(product);
    }

    public async Task<ProductDto> GetByCodeAsync(string code)
    {
        var product = await _unitOfWork.Product.GetByCodeAsync(code);
        if (product == null)
            throw new NotFoundException($"Product with code '{code}' was not found.");

        return MapToDto(product);
    }

    public async Task CreateAsync(CreateProductDto dto)
    {
        dto.Name = dto.Name.Trim();
        dto.Code = dto.Code.Trim();

        // Validate code uniqueness
        var existing = await _unitOfWork.Product.GetByCodeAsync(dto.Code);
        if (existing != null)
            throw new ConflictException($"A product with code '{dto.Code}' already exists.");

        // Validate BaseUomId exists
        var baseUom = await _unitOfWork.Uom.GetByIdAsync(dto.BaseUomId);
        if (baseUom == null)
            throw new NotFoundException($"Base UOM with ID {dto.BaseUomId} was not found.");

        // Validate PurchaseUomId if provided
        if (dto.PurchaseUomId.HasValue)
        {
            var purchaseUom = await _unitOfWork.Uom.GetByIdAsync(dto.PurchaseUomId.Value);
            if (purchaseUom == null)
                throw new NotFoundException($"Purchase UOM with ID {dto.PurchaseUomId.Value} was not found.");
        }

        // Validate CategoryId if provided
        if (dto.CategoryId.HasValue)
        {
            var category = await _unitOfWork.Category.GetCategoryByIdAsync(dto.CategoryId.Value);
            if (category == null)
                throw new NotFoundException($"Category with ID {dto.CategoryId.Value} was not found.");
        }

        var product = new Product
        {
            Name = dto.Name,
            Code = dto.Code,
            ProductType = dto.ProductType,
            BaseUomId = dto.BaseUomId,
            PurchaseUomId = dto.PurchaseUomId,
            CategoryId = dto.CategoryId,
            SalePrice = dto.SalePrice,
            StockPrice = dto.StockPrice,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Product.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _unitOfWork.Product.GetByIdAsync(id);
        if (product == null)
            throw new NotFoundException($"Product with ID {id} was not found.");

        dto.Name = dto.Name.Trim();
        dto.Code = dto.Code.Trim();

        // Validate code uniqueness (excluding self)
        var duplicate = await _unitOfWork.Product.GetByCodeAsync(dto.Code);
        if (duplicate != null && duplicate.Id != id)
            throw new ConflictException($"The code '{dto.Code}' is already assigned to another product.");

        // Validate BaseUomId exists
        var baseUom = await _unitOfWork.Uom.GetByIdAsync(dto.BaseUomId);
        if (baseUom == null)
            throw new NotFoundException($"Base UOM with ID {dto.BaseUomId} was not found.");

        // Validate PurchaseUomId if provided
        if (dto.PurchaseUomId.HasValue)
        {
            var purchaseUom = await _unitOfWork.Uom.GetByIdAsync(dto.PurchaseUomId.Value);
            if (purchaseUom == null)
                throw new NotFoundException($"Purchase UOM with ID {dto.PurchaseUomId.Value} was not found.");
        }

        // Validate CategoryId if provided
        if (dto.CategoryId.HasValue)
        {
            var category = await _unitOfWork.Category.GetCategoryByIdAsync(dto.CategoryId.Value);
            if (category == null)
                throw new NotFoundException($"Category with ID {dto.CategoryId.Value} was not found.");
        }

        product.Name = dto.Name;
        product.Code = dto.Code;
        product.ProductType = dto.ProductType;
        product.BaseUomId = dto.BaseUomId;
        product.PurchaseUomId = dto.PurchaseUomId;
        product.CategoryId = dto.CategoryId;
        product.SalePrice = dto.SalePrice;
        product.StockPrice = dto.StockPrice;
        product.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Product.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(int id)
    {
        var product = await _unitOfWork.Product.GetByIdAsync(id);
        if (product == null)
            throw new NotFoundException($"Product with ID {id} was not found.");

        if (product.IsActive == false)
            throw new BadRequestException($"Product with ID {id} is already archived.");

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Product.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RestoreAsync(int id)
    {
        var product = await _unitOfWork.Product.GetByIdAsync(id);
        if (product == null)
            throw new NotFoundException($"Product with ID {id} was not found.");

        if (product.IsActive == true)
            throw new BadRequestException($"Product with ID {id} is already active.");

        product.IsActive = true;
        product.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Product.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }

    private static ProductDto MapToDto(Product p)
    {
        return new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Code = p.Code,
            ProductType = p.ProductType,
            BaseUomId = p.BaseUomId,
            PurchaseUomId = p.PurchaseUomId,
            CategoryId = p.CategoryId,
            SalePrice = p.SalePrice,
            StockPrice = p.StockPrice,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }
}
