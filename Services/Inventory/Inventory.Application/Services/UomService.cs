using BuildingBlocks.Exceptions;
using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;
using Inventory.Domain.Common.Constants;

namespace Inventory.Application.Services;

public class UomService : IUomService
{
    private readonly IUnitOfWork _unitOfWork;

    public UomService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<UomDto>> GetAllAsync()
    {
        var uoms = await _unitOfWork.Uom.GetAllAsync();
        return uoms.Select(MapToDto);
    }

    public Task<IReadOnlyList<string>> GetCategoriesAsync()
    {
        var categories = Enum.GetNames<UomCategory>();
        return Task.FromResult<IReadOnlyList<string>>(categories);
    }

    public async Task<PagedResultDto<UomDto>> GetPaginatedAsync(int page, int pageSize, string? category = null, bool? isBaseUnit = null, string? search = null)
    {
        if (page < 1)
            throw new BadRequestException("[UOM][Get] Trang phải lớn hơn 0.");
        if (pageSize < 1 || pageSize > 100)
            throw new BadRequestException("[UOM][Get] Số bản ghi mỗi trang phải từ 1 đến 100.");

        string? categoryStr = null;
        if (!string.IsNullOrWhiteSpace(category))
        {
            if (!Enum.TryParse<UomCategory>(category.Trim(), ignoreCase: true, out var parsedCategory))
            {
                var validValues = string.Join(", ", Enum.GetNames<UomCategory>());
                throw new BadRequestException($"[UOM][Get] Nhóm '{category}' không hợp lệ. Giá trị hợp lệ: {validValues}.");
            }
            categoryStr = parsedCategory.ToString();
        }

        var (items, totalCount) = await _unitOfWork.Uom.GetPaginatedAsync(page, pageSize, categoryStr, isBaseUnit, search);
        var data = items.Select(MapToDto).ToList();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResultDto<UomDto>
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

    public async Task<UomDto?> GetByIdAsync(int id)
    {
        var uom = await _unitOfWork.Uom.GetByIdAsync(id);
        return uom == null ? null : MapToDto(uom);
    }

    public async Task<PagedResultDto<UomDto>> GetByCategoryPaginatedAsync(string category, int page, int pageSize)
    {
        if (string.IsNullOrWhiteSpace(category))
            throw new BadRequestException("[UOM][Get] Nhóm bắt buộc.");

        if (!Enum.TryParse<UomCategory>(category.Trim(), ignoreCase: true, out var parsedCategory))
        {
            var validValues = string.Join(", ", Enum.GetNames<UomCategory>());
            throw new BadRequestException($"[UOM][Get] Nhóm '{category}' không hợp lệ. Giá trị hợp lệ: {validValues}.");
        }

        if (page < 1)
            throw new BadRequestException("[UOM][Get] Trang phải lớn hơn 0.");
        if (pageSize < 1 || pageSize > 100)
            throw new BadRequestException("[UOM][Get] Số bản ghi mỗi trang phải từ 1 đến 100.");

        var categoryStr = parsedCategory.ToString();
        var (items, totalCount) = await _unitOfWork.Uom.GetPaginatedByCategoryAsync(categoryStr, page, pageSize);
        var data = items.Select(MapToDto).ToList();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResultDto<UomDto>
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

    public async Task<UomDto> CreateBaseUnitAsync(CreateBaseUomDto dto)
    {
        if (dto == null)
            throw new BadRequestException("[UOM][Create] Dữ liệu gửi lên không được để trống.");

        var name = dto.Name?.Trim();
        var categoryStr = ValidateAndParseCategory(dto.Category, "[UOM][Create]");

        if (string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("[UOM][Create] Tên đơn vị tính bắt buộc.");
        if (name.Length > 255)
            throw new BadRequestException("[UOM][Create] Tên đơn vị tính tối đa 255 ký tự.");

        var existingBaseUnit = await _unitOfWork.Uom.GetBaseUnitByCategoryAsync(categoryStr);
        if (existingBaseUnit != null)
        {
            throw new ConflictException($"[UOM][Create] Nhóm '{categoryStr}' đã có đơn vị cơ sở ('{existingBaseUnit.Name}').");
        }

        var uom = new Uom
        {
            Name = name,
            Category = categoryStr,
            ConversionRatio = 1,
            IsBaseUnit = true
        };

        await _unitOfWork.Uom.AddAsync(uom);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(uom);
    }

    public async Task<UomDto> CreateAsync(CreateUomDto dto)
    {
        if (dto == null)
            throw new BadRequestException("[UOM][Create] Dữ liệu gửi lên không được để trống.");

        var name = dto.Name?.Trim();
        var categoryStr = ValidateAndParseCategory(dto.Category, "[UOM][Create]");

        if (string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("[UOM][Create] Tên đơn vị tính bắt buộc.");
        if (name.Length > 255)
            throw new BadRequestException("[UOM][Create] Tên đơn vị tính tối đa 255 ký tự.");
        if (dto.ConversionRatio <= 0)
            throw new BadRequestException("[UOM][Create] Tỷ lệ quy đổi phải lớn hơn 0.");

        var baseUnit = await _unitOfWork.Uom.GetBaseUnitByCategoryAsync(categoryStr);
        if (baseUnit == null)
        {
            throw new BadRequestException($"[UOM][Create] Nhóm '{categoryStr}' chưa có đơn vị cơ sở. Vui lòng tạo đơn vị cơ sở trước.");
        }

        var uom = new Uom
        {
            Name = name,
            Category = categoryStr,
            ConversionRatio = dto.ConversionRatio,
            IsBaseUnit = false
        };

        await _unitOfWork.Uom.AddAsync(uom);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(uom);
    }

    public async Task<UomDto> UpdateAsync(int id, CreateUomDto dto)
    {
        if (dto == null)
            throw new BadRequestException("[UOM][Update] Dữ liệu gửi lên không được để trống.");

        var uom = await _unitOfWork.Uom.GetByIdAsync(id);
        if (uom == null)
            throw new NotFoundException("[UOM][Update] Không tìm thấy đơn vị tính.");

        if (uom.IsBaseUnit == true)
            throw new BadRequestException("[UOM][Update] Đơn vị cơ sở phải cập nhật qua endpoint PUT /api/Uoms/{id}/base-unit.");

        var name = dto.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("[UOM][Update] Tên đơn vị tính bắt buộc.");
        if (name.Length > 255)
            throw new BadRequestException("[UOM][Update] Tên đơn vị tính tối đa 255 ký tự.");

        var categoryStr = ValidateAndParseCategory(dto.Category, "[UOM][Update]");
        if (dto.ConversionRatio <= 0)
            throw new BadRequestException("[UOM][Update] Tỷ lệ quy đổi phải lớn hơn 0.");

        var baseUnit = await _unitOfWork.Uom.GetBaseUnitByCategoryAsync(categoryStr);
        if (baseUnit == null)
        {
            throw new BadRequestException($"[UOM][Update] Nhóm '{categoryStr}' chưa có đơn vị cơ sở. Không thể gán đơn vị tính vào nhóm này.");
        }

        uom.Name = name;
        uom.Category = categoryStr;
        uom.ConversionRatio = dto.ConversionRatio;

        await _unitOfWork.Uom.UpdateAsync(uom);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(uom);
    }

    public async Task<UomDto> UpdateBaseUnitAsync(int id, UpdateBaseUomDto dto)
    {
        if (dto == null)
            throw new BadRequestException("[UOM][Update] Dữ liệu gửi lên không được để trống.");

        var uom = await _unitOfWork.Uom.GetByIdAsync(id);
        if (uom == null)
            throw new NotFoundException("[UOM][Update] Không tìm thấy đơn vị tính.");

        if (uom.IsBaseUnit != true)
            throw new BadRequestException("[UOM][Update] Đơn vị này không phải đơn vị cơ sở. Dùng PUT /api/Uoms/{id} để cập nhật đơn vị thường.");

        var name = dto.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("[UOM][Update] Tên đơn vị tính bắt buộc.");
        if (name.Length > 255)
            throw new BadRequestException("[UOM][Update] Tên đơn vị tính tối đa 255 ký tự.");

        uom.Name = name;
        await _unitOfWork.Uom.UpdateAsync(uom);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(uom);
    }

    public async Task<UomDto> UpdateBaseUnitByCategoryAsync(string category, UpdateBaseUomDto dto)
    {
        if (dto == null)
            throw new BadRequestException("[UOM][Update] Dữ liệu gửi lên không được để trống.");

        var categoryStr = ValidateAndParseCategory(category, "[UOM][Update]");

        var uom = await _unitOfWork.Uom.GetBaseUnitByCategoryAsync(categoryStr);
        if (uom == null)
            throw new NotFoundException($"[UOM][Update] Không tìm thấy đơn vị cơ sở cho nhóm '{categoryStr}'.");

        var name = dto.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("[UOM][Update] Tên đơn vị tính bắt buộc.");
        if (name.Length > 255)
            throw new BadRequestException("[UOM][Update] Tên đơn vị tính tối đa 255 ký tự.");

        uom.Name = name;
        await _unitOfWork.Uom.UpdateAsync(uom);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(uom);
    }

    public async Task DeleteAsync(int id)
    {
        var uom = await _unitOfWork.Uom.GetByIdAsync(id);
        if (uom == null)
            throw new NotFoundException("[UOM][Delete] Không tìm thấy đơn vị tính.");

        if (uom.IsBaseUnit == true)
            throw new BadRequestException("[UOM][Delete] Không thể xóa đơn vị cơ sở.");

        var isUsed = await _unitOfWork.Uom.IsUsedByProductsOrStockTransactionsAsync(id);
        if (isUsed)
        {
            throw new BadRequestException("[UOM][Delete] Không thể xóa vì đơn vị tính đang được sử dụng bởi sản phẩm hoặc phiếu kho.");
        }

        await _unitOfWork.Uom.DeleteAsync(uom);
        await _unitOfWork.SaveChangesAsync();
    }

    private static string ValidateAndParseCategory(string? category, string tag = "[UOM]")
    {
        if (string.IsNullOrWhiteSpace(category))
            throw new BadRequestException($"{tag} Nhóm bắt buộc.");

        if (!Enum.TryParse<UomCategory>(category.Trim(), ignoreCase: true, out var parsedCategory))
        {
            var validValues = string.Join(", ", Enum.GetNames<UomCategory>());
            throw new BadRequestException($"{tag} Nhóm '{category}' không hợp lệ. Giá trị hợp lệ: {validValues}.");
        }

        return parsedCategory.ToString();
    }

    private static UomDto MapToDto(Uom u)
    {
        return new UomDto
        {
            Id = u.Id,
            Name = u.Name,
            Category = u.Category,
            ConversionRatio = u.ConversionRatio,
            IsBaseUnit = u.IsBaseUnit
        };
    }
}
