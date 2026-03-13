using BuildingBlocks.Exceptions;
using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Common.Constants;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResultDto<ProductDto>> GetAllAsync(
        string? search = null,
        bool? isActive = true,
        int? categoryId = null,
        int page = 1,
        int pageSize = 5)
    {
        IEnumerable<Product> products;

        if (isActive.HasValue)
        {
            products = isActive.Value
                ? await _unitOfWork.Product.GetAllActiveAsync()
                : await _unitOfWork.Product.GetAllArchivedAsync();
        }
        else
        {
            products = await _unitOfWork.Product.GetAllAsync();
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim();
            products = products.Where(p =>
                p.Name.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase)
                || p.Code.Contains(normalizedSearch, StringComparison.OrdinalIgnoreCase));
        }

        if (categoryId.HasValue)
            products = products.Where(p => p.CategoryId == categoryId.Value);

        if (page <= 0)
            throw new BadRequestException("page must be greater than 0.");

        if (pageSize <= 0)
            throw new BadRequestException("pageSize must be greater than 0.");

        var filteredProducts = products.ToList();
        var totalItems = filteredProducts.Count;
        var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize);

        var items = filteredProducts
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapToDto)
            .ToList();

        return new PagedResultDto<ProductDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            HasNext = page < totalPages,
            HasPrevious = page > 1 && totalItems > 0
        };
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
        if (string.IsNullOrWhiteSpace(code))
            throw new BadRequestException("Product code is required.");

        var normalizedCode = code.Trim();
        var product = await _unitOfWork.Product.GetByCodeAsync(normalizedCode);
        if (product == null)
            throw new NotFoundException($"Product with code '{normalizedCode}' was not found.");

        return MapToDto(product);
    }

    public async Task CreateAsync(CreateProductDto dto)
    {
        dto.Name = NormalizeRequiredText(dto.Name, nameof(dto.Name));
        dto.Code = NormalizeRequiredText(dto.Code, nameof(dto.Code));
        dto.ProductType = NormalizeOptionalText(dto.ProductType);

        // Validate code uniqueness
        var existing = await _unitOfWork.Product.GetByCodeAsync(dto.Code);
        if (existing != null)
            throw new ConflictException($"A product with code '{dto.Code}' already exists.");

        // Validate BaseUomId exists
        await EnsureBaseUomExists(dto.BaseUomId);

        // Validate PurchaseUomId if provided
        if (dto.PurchaseUomId.HasValue)
            await EnsurePurchaseUomExists(dto.PurchaseUomId.Value);

        // Validate CategoryId if provided
        if (dto.CategoryId.HasValue)
            await EnsureCategoryExists(dto.CategoryId.Value);

        // Validate decimal precision/scale against DB decimal(18,2)
        EnsureMoneyFitsDatabase(dto.SalePrice, nameof(dto.SalePrice));
        EnsureMoneyFitsDatabase(dto.StockPrice, nameof(dto.StockPrice));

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
            IsActive = ToIsActive(ProductStatus.Active),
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

        if (dto.Name is not null)
        {
            dto.Name = NormalizeRequiredText(dto.Name, nameof(dto.Name));
            product.Name = dto.Name;
        }

        if (dto.Code is not null)
        {
            dto.Code = NormalizeRequiredText(dto.Code, nameof(dto.Code));

            var duplicate = await _unitOfWork.Product.GetByCodeAsync(dto.Code);
            if (duplicate != null && duplicate.Id != id)
                throw new ConflictException($"The code '{dto.Code}' is already assigned to another product.");

            product.Code = dto.Code;
        }

        if (dto.ProductType is not null)
            product.ProductType = NormalizeOptionalText(dto.ProductType);

        if (dto.BaseUomId.HasValue)
        {
            await EnsureBaseUomExists(dto.BaseUomId.Value);
            product.BaseUomId = dto.BaseUomId.Value;
        }

        if (dto.PurchaseUomId.HasValue)
        {
            await EnsurePurchaseUomExists(dto.PurchaseUomId.Value);
            product.PurchaseUomId = dto.PurchaseUomId;
        }

        if (dto.CategoryId.HasValue)
        {
            await EnsureCategoryExists(dto.CategoryId.Value);
            product.CategoryId = dto.CategoryId;
        }

        if (dto.SalePrice.HasValue)
        {
            EnsureMoneyFitsDatabase(dto.SalePrice, nameof(dto.SalePrice));
            product.SalePrice = dto.SalePrice;
        }

        if (dto.StockPrice.HasValue)
        {
            EnsureMoneyFitsDatabase(dto.StockPrice, nameof(dto.StockPrice));
            product.StockPrice = dto.StockPrice;
        }

        if (dto.IsActive.HasValue)
            product.IsActive = dto.IsActive.Value;

        product.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Product.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(int id)
    {
        var product = await _unitOfWork.Product.GetByIdAsync(id);
        if (product == null)
            throw new NotFoundException($"Product with ID {id} was not found.");

        if (product.IsActive == ToIsActive(ProductStatus.Archived))
            throw new BadRequestException($"Product with ID {id} is already archived.");

        product.IsActive = ToIsActive(ProductStatus.Archived);
        product.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Product.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RestoreAsync(int id)
    {
        var product = await _unitOfWork.Product.GetByIdAsync(id);
        if (product == null)
            throw new NotFoundException($"Product with ID {id} was not found.");

        if (product.IsActive == ToIsActive(ProductStatus.Active))
            throw new BadRequestException($"Product with ID {id} is already active.");

        product.IsActive = ToIsActive(ProductStatus.Active);
        product.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Product.Update(product);
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task EnsureBaseUomExists(int baseUomId)
    {
        var baseUom = await _unitOfWork.Uom.GetByIdAsync(baseUomId);
        if (baseUom == null)
            throw new NotFoundException($"Base UOM with ID {baseUomId} was not found.");
    }

    private async Task EnsurePurchaseUomExists(int purchaseUomId)
    {
        var purchaseUom = await _unitOfWork.Uom.GetByIdAsync(purchaseUomId);
        if (purchaseUom == null)
            throw new NotFoundException($"Purchase UOM with ID {purchaseUomId} was not found.");
    }

    private async Task EnsureCategoryExists(int categoryId)
    {
        var category = await _unitOfWork.Category.GetCategoryByIdAsync(categoryId);
        if (category == null)
            throw new NotFoundException($"Category with ID {categoryId} was not found.");
    }

    private static string NormalizeRequiredText(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new BadRequestException($"{fieldName} is required.");

        var normalized = value.Trim();
        if (normalized.Length > 255)
            throw new BadRequestException($"{fieldName} must not exceed 255 characters.");

        return normalized;
    }

    private static string? NormalizeOptionalText(string? value)
    {
        if (value is null)
            return null;

        var normalized = value.Trim();
        if (normalized.Length == 0)
            return null;

        if (normalized.Length > 255)
            throw new BadRequestException("ProductType must not exceed 255 characters.");

        return normalized;
    }

    private static void EnsureMoneyFitsDatabase(decimal? value, string fieldName)
    {
        if (!value.HasValue)
            return;

        if (value.Value < 0)
            throw new BadRequestException($"{fieldName} cannot be negative.");

        var rounded = decimal.Round(value.Value, 2, MidpointRounding.AwayFromZero);
        if (rounded != value.Value)
            throw new BadRequestException($"{fieldName} supports up to 2 decimal places.");

        // decimal(18,2) => max absolute value is 9999999999999999.99
        const decimal max = 9999999999999999.99m;
        if (Math.Abs(value.Value) > max)
            throw new BadRequestException($"{fieldName} exceeds database precision decimal(18,2).");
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
            BaseUomName = p.BaseUom?.Name,
            PurchaseUomId = p.PurchaseUomId,
            PurchaseUomName = p.PurchaseUom?.Name,
            CategoryId = p.CategoryId,
            SalePrice = p.SalePrice,
            StockPrice = p.StockPrice,
            IsActive = p.IsActive,
            CreatedAt = p.CreatedAt,
            UpdatedAt = p.UpdatedAt
        };
    }

    private static bool ToIsActive(ProductStatus status)
    {
        return status == ProductStatus.Active;
    }
}
