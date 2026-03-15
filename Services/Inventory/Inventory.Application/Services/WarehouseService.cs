using BuildingBlocks.Exceptions;
using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;

namespace Inventory.Application.Services
{
    public class WarehouseService : IWarehouseService
    {
        private readonly IUnitOfWork _unitOfWork;

        public WarehouseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<WarehouseDto>> GetAllAsync()
        {
            var warehouses = await _unitOfWork.Warehouse.GetAllAsync();
            return warehouses.Select(w => new WarehouseDto
            {
                Id = w.Id,
                WarehouseCode = w.WarehouseCode,
                Name = w.Name,
                Address = w.Address,
                Phone = w.Phone,
                Email = w.Email,
                ManagerId = w.ManagerId,
                WarehouseType = w.WarehouseType,
                AreaSqm = w.AreaSqm,
                IsActive = w.IsActive ?? false,
                Notes = w.Notes,
                CreatedAt = w.CreatedAt,
                UpdatedAt = w.UpdatedAt
            });
        }

        public async Task<PagedResultDto<WarehouseDto>> GetPaginatedAsync(int page, int pageSize, bool? isActive = null, string? search = null, int? managerId = null)
        {
            if (page < 1)
                throw new BadRequestException("[Warehouse][Get] Trang phải lớn hơn 0.");
            if (pageSize < 1 || pageSize > 100)
                throw new BadRequestException("[Warehouse][Get] Số bản ghi mỗi trang phải từ 1 đến 100.");
            if (managerId.HasValue && managerId.Value < 1)
                throw new BadRequestException("[Warehouse][Get] ManagerId phải lớn hơn 0 khi có giá trị.");

            var (items, totalCount) = await _unitOfWork.Warehouse.GetPaginatedAsync(page, pageSize, isActive, search, managerId);
            var data = items.Select(w => new WarehouseDto
            {
                Id = w.Id,
                WarehouseCode = w.WarehouseCode,
                Name = w.Name,
                Address = w.Address,
                Phone = w.Phone,
                Email = w.Email,
                ManagerId = w.ManagerId,
                WarehouseType = w.WarehouseType,
                AreaSqm = w.AreaSqm,
                IsActive = w.IsActive ?? false,
                Notes = w.Notes,
                CreatedAt = w.CreatedAt,
                UpdatedAt = w.UpdatedAt
            }).ToList();

            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PagedResultDto<WarehouseDto>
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

        public async Task<WarehouseDto?> GetByIdAsync(int id)
        {
            var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(id);
            if (warehouse == null)
            {
                return null;
            }

            return new WarehouseDto
            {
                Id = warehouse.Id,
                WarehouseCode = warehouse.WarehouseCode,
                Name = warehouse.Name,
                Address = warehouse.Address,
                Phone = warehouse.Phone,
                Email = warehouse.Email,
                ManagerId = warehouse.ManagerId,
                WarehouseType = warehouse.WarehouseType,
                AreaSqm = warehouse.AreaSqm,
                IsActive = warehouse.IsActive ?? false,
                Notes = warehouse.Notes,
                CreatedAt = warehouse.CreatedAt,
                UpdatedAt = warehouse.UpdatedAt
            };
        }

        public async Task<WarehouseDto> CreateAsync(CreateWarehouseDto dto)
        {
            var code = dto.WarehouseCode?.Trim();
            var name = dto.Name?.Trim();

            if (string.IsNullOrWhiteSpace(code) || code.Length > 15)
            {
                throw new BadRequestException("[Warehouse][Create] Mã kho không được để trống và tối đa 15 ký tự.");
            }

            if (string.IsNullOrWhiteSpace(name) || name.Length > 255)
            {
                throw new BadRequestException("[Warehouse][Create] Tên kho bắt buộc và tối đa 255 ký tự.");
            }

            if (dto.Address != null && dto.Address.Length > 500)
            {
                throw new BadRequestException("[Warehouse][Create] Địa chỉ kho tối đa 500 ký tự.");
            }

            if (dto.Phone != null && dto.Phone.Length > 50)
            {
                throw new BadRequestException("[Warehouse][Create] Số điện thoại kho tối đa 50 ký tự.");
            }

            if (dto.Email != null && dto.Email.Length > 255)
            {
                throw new BadRequestException("[Warehouse][Create] Email kho tối đa 255 ký tự.");
            }

            if (dto.WarehouseType != null && dto.WarehouseType.Length > 100)
            {
                throw new BadRequestException("[Warehouse][Create] Loại kho tối đa 100 ký tự.");
            }

            var allWarehouses = await _unitOfWork.Warehouse.GetAllAsync();
            var nameExists = allWarehouses.Any(w =>
                w.Name != null &&
                name != null &&
                w.Name.ToLower() == name.ToLower());
            if (nameExists)
            {
                throw new ConflictException($"[Warehouse][Create] Kho có tên '{name}' đã tồn tại.");
            }

            var existing = await _unitOfWork.Warehouse.GetByCodeAsync(code);
            if (existing != null)
            {
                throw new ConflictException($"[Warehouse][Create] Kho có mã '{code}' đã tồn tại.");
            }

            var warehouse = new Warehouse
            {
                WarehouseCode = code,
                Name = name,
                Address = dto.Address,
                Phone = dto.Phone,
                Email = dto.Email,
                ManagerId = dto.ManagerId,
                WarehouseType = dto.WarehouseType,
                AreaSqm = dto.AreaSqm,
                IsActive = true,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Warehouse.AddAsync(warehouse);
            await _unitOfWork.SaveChangesAsync();

            return new WarehouseDto
            {
                Id = warehouse.Id,
                WarehouseCode = warehouse.WarehouseCode,
                Name = warehouse.Name,
                Address = warehouse.Address,
                Phone = warehouse.Phone,
                Email = warehouse.Email,
                ManagerId = warehouse.ManagerId,
                WarehouseType = warehouse.WarehouseType,
                AreaSqm = warehouse.AreaSqm,
                IsActive = warehouse.IsActive ?? true,
                Notes = warehouse.Notes,
                CreatedAt = warehouse.CreatedAt,
                UpdatedAt = warehouse.UpdatedAt
            };
        }

        public async Task<WarehouseDto> UpdateAsync(int id, CreateWarehouseDto dto)
        {
            var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(id);
            if (warehouse == null)
            {
                throw new NotFoundException("[Warehouse][Update] Không tìm thấy kho.");
            }

            // Cho phép update từng phần: field nào null/empty thì giữ nguyên
            var newCode = dto.WarehouseCode?.Trim();
            var newName = dto.Name?.Trim();

            if (!string.IsNullOrWhiteSpace(newCode))
            {
                if (newCode.Length > 15)
                {
                    throw new BadRequestException("[Warehouse][Update] Mã kho tối đa 15 ký tự.");
                }

                // Chỉ check trùng khi thực sự đổi code
                if (!string.Equals(newCode, warehouse.WarehouseCode, StringComparison.OrdinalIgnoreCase))
                {
                    var existing = await _unitOfWork.Warehouse.GetByCodeAsync(newCode);
                    if (existing != null && existing.Id != id)
                    {
                        throw new ConflictException($"[Warehouse][Update] Kho có mã '{newCode}' đã tồn tại.");
                    }
                }

                warehouse.WarehouseCode = newCode;
            }

            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (newName.Length > 255)
                {
                    throw new BadRequestException("[Warehouse][Update] Tên kho tối đa 255 ký tự.");
                }

                // Chỉ check trùng khi thực sự đổi name
                if (!string.Equals(newName, warehouse.Name, StringComparison.OrdinalIgnoreCase))
                {
                    var allWarehouses = await _unitOfWork.Warehouse.GetAllAsync();
                    var duplicateName = allWarehouses.Any(w =>
                        w.Id != id &&
                        w.Name != null &&
                        w.Name.ToLower() == newName.ToLower());
                    if (duplicateName)
                    {
                        throw new ConflictException($"[Warehouse][Update] Kho có tên '{newName}' đã tồn tại.");
                    }
                }

                warehouse.Name = newName;
            }

            if (dto.Address != null)
            {
                if (dto.Address.Length > 500)
                {
                    throw new BadRequestException("[Warehouse][Update] Địa chỉ kho tối đa 500 ký tự.");
                }

                warehouse.Address = dto.Address;
            }

            if (dto.Phone != null)
            {
                if (dto.Phone.Length > 50)
                {
                    throw new BadRequestException("[Warehouse][Update] Số điện thoại kho tối đa 50 ký tự.");
                }

                warehouse.Phone = dto.Phone;
            }

            if (dto.Email != null)
            {
                if (dto.Email.Length > 255)
                {
                    throw new BadRequestException("[Warehouse][Update] Email kho tối đa 255 ký tự.");
                }

                warehouse.Email = dto.Email;
            }

            if (dto.WarehouseType != null)
            {
                if (dto.WarehouseType.Length > 100)
                {
                    throw new BadRequestException("[Warehouse][Update] Loại kho tối đa 100 ký tự.");
                }

                warehouse.WarehouseType = dto.WarehouseType;
            }

            if (dto.AreaSqm.HasValue)
            {
                warehouse.AreaSqm = dto.AreaSqm;
            }

            if (dto.Notes != null)
            {
                warehouse.Notes = dto.Notes;
            }

            if (dto.IsActive.HasValue)
            {
                if (dto.IsActive.Value == false)
                {
                    var locations = await _unitOfWork.Location.GetAllAsync();
                    var hasActiveLocation = locations.Any(l => l.WarehouseId == id && l.IsActive == true);
                    if (hasActiveLocation)
                    {
                        throw new BadRequestException("[Warehouse][Deactivate] Không thể ngừng hoạt động vì kho còn vị trí đang hoạt động.");
                    }
                }
                warehouse.IsActive = dto.IsActive.Value;
            }

            warehouse.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Warehouse.UpdateAsync(warehouse);
            await _unitOfWork.SaveChangesAsync();

            return new WarehouseDto
            {
                Id = warehouse.Id,
                WarehouseCode = warehouse.WarehouseCode,
                Name = warehouse.Name,
                Address = warehouse.Address,
                Phone = warehouse.Phone,
                Email = warehouse.Email,
                ManagerId = warehouse.ManagerId,
                WarehouseType = warehouse.WarehouseType,
                AreaSqm = warehouse.AreaSqm,
                IsActive = warehouse.IsActive ?? false,
                Notes = warehouse.Notes,
                CreatedAt = warehouse.CreatedAt,
                UpdatedAt = warehouse.UpdatedAt
            };
        }

        public async Task DeactivateAsync(int id)
        {
            var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(id);
            if (warehouse == null)
            {
                throw new NotFoundException("[Warehouse][Deactivate] Không tìm thấy kho.");
            }

            var locations = await _unitOfWork.Location.GetAllAsync();
            var hasActiveLocation = locations.Any(l => l.WarehouseId == id && l.IsActive == true);
            if (hasActiveLocation)
            {
                throw new BadRequestException("[Warehouse][Deactivate] Không thể ngừng hoạt động vì kho còn vị trí đang hoạt động.");
            }

            await _unitOfWork.Warehouse.SetActiveStatusAsync(warehouse, false);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ActivateAsync(int id)
        {
            var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(id);
            if (warehouse == null)
            {
                throw new NotFoundException("[Warehouse][Activate] Không tìm thấy kho.");
            }

            await _unitOfWork.Warehouse.SetActiveStatusAsync(warehouse, true);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(id);
            if (warehouse == null)
            {
                throw new NotFoundException("[Warehouse][Delete] Không tìm thấy kho.");
            }

            // Bắt buộc kho phải đã được deactivate trước khi xóa
            if (warehouse.IsActive == true)
            {
                throw new BadRequestException("[Warehouse][Delete] Không thể xóa vì kho đang được sử dụng.");
            }

            // Không cho xóa nếu vẫn còn location (kể cả inactive)
            var locations = await _unitOfWork.Location.GetAllAsync();
            var anyLocation = locations.Any(l => l.WarehouseId == id);
            if (anyLocation)
            {
                throw new BadRequestException("[Warehouse][Delete] Không thể xóa vì kho đang được sử dụng.");
            }

            await _unitOfWork.Warehouse.DeleteAsync(warehouse);
            await _unitOfWork.SaveChangesAsync();
        }

    }
}
