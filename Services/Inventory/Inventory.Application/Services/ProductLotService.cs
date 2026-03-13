using BuildingBlocks.Exceptions;
using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services;

public class ProductLotService : IProductLotService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductLotService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductLotDto>> GetAllAsync()
    {
        var lots = await _unitOfWork.ProductLot.GetAllAsync();
        return lots.Select(MapToDto).ToList();
    }

    public async Task<PagedResultDto<ProductLotDto>> GetPaginatedAsync(
        int page,
        int pageSize,
        string? lotNumber = null,
        DateTime? expirationDateFrom = null,
        DateTime? expirationDateTo = null)
    {
        if (page < 1)
            throw new BadRequestException("Page must be greater than 0.");
        if (pageSize < 1 || pageSize > 100)
            throw new BadRequestException("PageSize must be between 1 and 100.");

        var (items, totalCount) = await _unitOfWork.ProductLot.GetPaginatedAsync(
            page, pageSize, lotNumber, expirationDateFrom, expirationDateTo);
        var data = items.Select(MapToDto).ToList();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResultDto<ProductLotDto>
        {
            Items = data,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalCount,
            TotalPages = totalPages,
            HasNext = page < totalPages,
            HasPrevious = page > 1 && totalCount > 0
        };
    }

    public async Task<ProductLotDto?> GetByIdAsync(int id)
    {
        var lot = await _unitOfWork.ProductLot.GetByIdAsync(id);
        return lot == null ? null : MapToDto(lot);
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

    public async Task<ProductLotDto> CreateAsync(CreateProductLotDto dto)
    {
        var lotNumber = dto.LotNumber?.Trim();
        if (string.IsNullOrWhiteSpace(lotNumber) || lotNumber.Length > 255)
            throw new BadRequestException("LotNumber is required and must not exceed 255 characters.");

        if (dto.ProductId <= 0)
            throw new BadRequestException("ProductId must be greater than 0.");

        var product = await _unitOfWork.Product.GetByIdAsync(dto.ProductId);
        if (product == null)
            throw new NotFoundException($"Product with ID {dto.ProductId} was not found.");

        var existingSameProduct = await _unitOfWork.ProductLot.GetAllAsync();
        var duplicateLot = existingSameProduct.Any(pl =>
            pl.ProductId == dto.ProductId &&
            pl.LotNumber != null &&
            pl.LotNumber.Equals(lotNumber, StringComparison.OrdinalIgnoreCase));
        if (duplicateLot)
            throw new ConflictException($"A lot with number '{lotNumber}' already exists for this product.");

        var lot = new ProductLot
        {
            ProductId = dto.ProductId,
            LotNumber = lotNumber,
            ExpirationDate = dto.ExpirationDate
        };
        await _unitOfWork.ProductLot.CreateProductLot(lot);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(lot);
    }

    public async Task<ProductLotDto> UpdateAsync(int id, CreateProductLotDto dto)
    {
        var lot = await _unitOfWork.ProductLot.GetByIdAsync(id);
        if (lot == null)
            throw new NotFoundException($"Product lot with ID {id} was not found.");

        var lotNumber = dto.LotNumber?.Trim();
        if (string.IsNullOrWhiteSpace(lotNumber) || lotNumber.Length > 255)
            throw new BadRequestException("LotNumber is required and must not exceed 255 characters.");

        if (dto.ProductId <= 0)
            throw new BadRequestException("ProductId must be greater than 0.");

        var product = await _unitOfWork.Product.GetByIdAsync(dto.ProductId);
        if (product == null)
            throw new NotFoundException($"Product with ID {dto.ProductId} was not found.");

        var existingSameProduct = await _unitOfWork.ProductLot.GetAllAsync();
        var duplicateLot = existingSameProduct.Any(pl =>
            pl.Id != id &&
            pl.ProductId == dto.ProductId &&
            pl.LotNumber != null &&
            pl.LotNumber.Equals(lotNumber, StringComparison.OrdinalIgnoreCase));
        if (duplicateLot)
            throw new ConflictException($"A lot with number '{lotNumber}' already exists for this product.");

        lot.ProductId = dto.ProductId;
        lot.LotNumber = lotNumber;
        lot.ExpirationDate = dto.ExpirationDate;

        await _unitOfWork.ProductLot.UpdateAsync(lot);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(lot);
    }

    public async Task DeleteAsync(int id)
    {
        var lot = await _unitOfWork.ProductLot.GetByIdAsync(id);
        if (lot == null)
            throw new NotFoundException($"Product lot with ID {id} was not found.");

        var inUse = await _unitOfWork.ProductLot.IsLotReferencedAsync(id);
        if (inUse)
            throw new BadRequestException("Cannot delete this lot because it is referenced by inventory, scrap orders, adjustments, or stock transactions.");

        await _unitOfWork.ProductLot.DeleteAsync(lot);
        await _unitOfWork.SaveChangesAsync();
    }

    private static ProductLotDto MapToDto(ProductLot pl)
    {
        return new ProductLotDto
        {
            Id = pl.Id,
            ProductId = pl.ProductId,
            LotNumber = pl.LotNumber,
            ExpirationDate = pl.ExpirationDate
        };
    }
}
