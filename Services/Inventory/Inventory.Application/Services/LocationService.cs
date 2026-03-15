using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Entities;
using BuildingBlocks.Exceptions;

namespace Inventory.Application.Services
{
    public class LocationService : ILocationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LocationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        
        public async Task<LocationDto> CreateAsync(CreateLocationDto dto)
        {
            var name = dto.Name?.Trim();
            var type = dto.Type?.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new BadRequestException("[Location][Create] Tên vị trí bắt buộc.");
            }

            if (name.Length > 255)
            {
                throw new BadRequestException("[Location][Create] Tên vị trí tối đa 255 ký tự.");
            }

            if (string.IsNullOrWhiteSpace(type))
            {
                throw new BadRequestException("[Location][Create] Loại vị trí bắt buộc.");
            }

            if (type.Length > 255)
            {
                throw new BadRequestException("[Location][Create] Loại vị trí tối đa 255 ký tự.");
            }

            var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(dto.WarehouseId);
            if (warehouse == null)
            {
                throw new NotFoundException("[Location][Create] Không tìm thấy kho.");
            }

            if (warehouse.IsActive != true)
            {
                throw new BadRequestException("[Location][Create] Không thể tạo vị trí vì kho chưa kích hoạt. Vui lòng kích hoạt kho trước.");
            }

            if (dto.ParentId.HasValue)
            {
                var parent = await _unitOfWork.Location.GetByIdAsync(dto.ParentId.Value);
                if (parent == null)
                {
                    throw new NotFoundException("[Location][Create] Không tìm thấy vị trí cấp trên.");
                }

                if (parent.IsActive != true)
                {
                    throw new BadRequestException("[Location][Create] Không thể chọn vị trí chưa kích hoạt làm vị trí cấp trên. Vui lòng kích hoạt vị trí cấp trên trước.");
                }

                if (parent.WarehouseId != dto.WarehouseId)
                {
                    throw new BadRequestException("[Location][Create] Vị trí cấp trên phải thuộc cùng kho.");
                }
            }

            var allLocations = await _unitOfWork.Location.GetByWarehouseIdAsync(dto.WarehouseId);
            var duplicateName = allLocations.Any(l =>
                l.Name != null &&
                l.Name.ToLower() == name.ToLower());
            if (duplicateName)
            {
                throw new ConflictException($"[Location][Create] Vị trí có tên '{name}' đã tồn tại trong kho này.");
            }

            var location = new Location
            {
                Name = name,
                Type = type,
                WarehouseId = dto.WarehouseId,
                ParentId = dto.ParentId,
                IsActive = true
            };

            await _unitOfWork.Location.AddRangeAsync(new[] { location });
            await _unitOfWork.SaveChangesAsync();

            return new LocationDto
            {
                Id = location.Id,
                Name = location.Name,
                Type = location.Type,
                ParentId = location.ParentId,
                WarehouseId = location.WarehouseId,
                IsActive = location.IsActive ?? true
            };
        }

        public async Task<IEnumerable<LocationDto>> GetAllAsync()
        {
            var locations = await _unitOfWork.Location.GetAllAsync();
            return locations.Select(l => new LocationDto
            {
                Id = l.Id,
                Name = l.Name,
                Type = l.Type,
                ParentId = l.ParentId,
                WarehouseId = l.WarehouseId,
                IsActive = l.IsActive ?? false
            });
        }

        public async Task<IEnumerable<LocationDto>> GetByWarehouseIdAsync(int warehouseId)
        {
            var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(warehouseId);
            if (warehouse == null)
            {
                throw new NotFoundException("[Location][Get] Không tìm thấy kho.");
            }

            var locations = await _unitOfWork.Location.GetByWarehouseIdAsync(warehouseId);
            return locations.Select(l => new LocationDto
            {
                Id = l.Id,
                Name = l.Name,
                Type = l.Type,
                ParentId = l.ParentId,
                WarehouseId = l.WarehouseId,
                IsActive = l.IsActive ?? false
            });
        }

        public async Task<PagedResultDto<LocationDto>> GetPaginatedAsync(int page, int pageSize, int? warehouseId = null, bool? isActive = null, string? search = null, bool? isParent = null, int? parentId = null, int? managerId = null)
        {
            if (page < 1)
                throw new BadRequestException("[Location][Get] Trang phải lớn hơn 0.");
            if (pageSize < 1 || pageSize > 100)
                throw new BadRequestException("[Location][Get] Số bản ghi mỗi trang phải từ 1 đến 100.");
            if (parentId.HasValue && parentId.Value < 1)
                throw new BadRequestException("[Location][Get] ParentId phải lớn hơn 0 khi có giá trị.");
            if (managerId.HasValue && managerId.Value < 1)
                throw new BadRequestException("[Location][Get] ManagerId phải lớn hơn 0 khi có giá trị.");

            if (warehouseId.HasValue)
            {
                var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(warehouseId.Value);
                if (warehouse == null)
                {
                    throw new NotFoundException("[Location][Get] Không tìm thấy kho.");
                }
            }

            var (items, totalCount) = await _unitOfWork.Location.GetPaginatedAsync(page, pageSize, warehouseId, isActive, search, isParent, parentId, managerId);
            var data = items.Select(l => new LocationDto
            {
                Id = l.Id,
                Name = l.Name,
                Type = l.Type,
                ParentId = l.ParentId,
                WarehouseId = l.WarehouseId,
                IsActive = l.IsActive ?? false
            }).ToList();

            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PagedResultDto<LocationDto>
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

        public async Task<LocationDto?> GetByIdAsync(int id)
        {
            var location = await _unitOfWork.Location.GetByIdAsync(id);
            if (location == null)
            {
                return null;
            }

            return new LocationDto
            {
                Id = location.Id,
                Name = location.Name,
                Type = location.Type,
                ParentId = location.ParentId,
                WarehouseId = location.WarehouseId,
                IsActive = location.IsActive ?? false
            };
        }

        public async Task<LocationDto> UpdateAsync(int id, LocationDto dto)
        {
            var location = await _unitOfWork.Location.GetByIdAsync(id);
            if (location == null)
            {
                throw new NotFoundException("[Location][Update] Không tìm thấy vị trí.");
            }

            var newName = dto.Name?.Trim();
            var newType = dto.Type?.Trim();

            if (!string.IsNullOrWhiteSpace(newName) && newName.Length > 255)
            {
                throw new BadRequestException("[Location][Update] Tên vị trí tối đa 255 ký tự.");
            }

            if (!string.IsNullOrWhiteSpace(newType) && newType.Length > 255)
            {
                throw new BadRequestException("[Location][Update] Loại vị trí tối đa 255 ký tự.");
            }

            // Validate parent cùng warehouse (nếu có)
            if (dto.ParentId.HasValue)
            {
                var parent = await _unitOfWork.Location.GetByIdAsync(dto.ParentId.Value);
                if (parent == null)
                {
                    throw new NotFoundException("[Location][Update] Không tìm thấy vị trí cấp trên.");
                }

                if (parent.WarehouseId != location.WarehouseId)
                {
                    throw new BadRequestException("[Location][Update] Vị trí cấp trên phải thuộc cùng kho.");
                }

                // Chống tạo vòng (cycle) trong cây location
                var currentParentId = dto.ParentId;
                while (currentParentId.HasValue)
                {
                    if (currentParentId.Value == id)
                    {
                        throw new BadRequestException("[Location][Update] Cấu trúc không hợp lệ: không thể chọn vị trí cấp dưới làm vị trí cấp trên.");
                    }

                    var currentParent = await _unitOfWork.Location.GetByIdAsync(currentParentId.Value);
                    if (currentParent == null || currentParent.ParentId == null)
                    {
                        break;
                    }

                    currentParentId = currentParent.ParentId;
                }

                location.ParentId = dto.ParentId;
            }

            if (!string.IsNullOrWhiteSpace(newName))
            {
                // Chỉ check trùng khi thực sự đổi name
                if (!string.Equals(newName, location.Name, StringComparison.OrdinalIgnoreCase))
                {
                    var allLocations = await _unitOfWork.Location.GetAllAsync();
                    var duplicate = allLocations.Any(l =>
                        l.Id != id &&
                        l.WarehouseId == location.WarehouseId &&
                        l.Name != null &&
                        l.Name.ToLower() == newName.ToLower());

                    if (duplicate)
                    {
                        throw new ConflictException($"[Location][Update] Vị trí có tên '{newName}' đã tồn tại trong kho này.");
                    }
                }

                location.Name = newName;
            }

            if (!string.IsNullOrWhiteSpace(newType))
            {
                location.Type = newType;
            }

            if (dto.IsActive == true && location.IsActive != true)
            {
                if (location.WarehouseId.HasValue)
                {
                    var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(location.WarehouseId.Value);
                    if (warehouse != null && warehouse.IsActive != true)
                    {
                        throw new BadRequestException("[Location][Update] Không thể kích hoạt vị trí vì kho chưa kích hoạt. Vui lòng kích hoạt kho trước.");
                    }
                }
            }

            location.IsActive = dto.IsActive;

            await _unitOfWork.Location.UpdateAsync(location);
            await _unitOfWork.SaveChangesAsync();

            return new LocationDto
            {
                Id = location.Id,
                Name = location.Name,
                Type = location.Type,
                ParentId = location.ParentId,
                WarehouseId = location.WarehouseId,
                IsActive = location.IsActive ?? false
            };
        }

        public async Task DeactivateAsync(int id)
        {
            var location = await _unitOfWork.Location.GetByIdAsync(id);
            if (location == null)
            {
                throw new NotFoundException("[Location][Deactivate] Không tìm thấy vị trí.");
            }

            await _unitOfWork.Location.SetActiveStatusAsync(location, false);
            await _unitOfWork.SaveChangesAsync();
        }


        public async Task ActivateAsync(int id)
        {
            var location = await _unitOfWork.Location.GetByIdAsync(id);
            if (location == null)
            {
                throw new NotFoundException("[Location][Activate] Không tìm thấy vị trí.");
            }

            if (location.WarehouseId.HasValue)
            {
                var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(location.WarehouseId.Value);
                if (warehouse == null)
                {
                    throw new NotFoundException("[Location][Activate] Không tìm thấy kho của vị trí này.");
                }

                if (warehouse.IsActive != true)
                {
                    throw new BadRequestException("[Location][Activate] Không thể kích hoạt vị trí vì kho chưa kích hoạt. Vui lòng kích hoạt kho trước.");
                }
            }

            await _unitOfWork.Location.SetActiveStatusAsync(location, true);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var location = await _unitOfWork.Location.GetByIdAsync(id);
            if (location == null)
            {
                throw new NotFoundException("[Location][Delete] Không tìm thấy vị trí.");
            }

            // Yêu cầu phải deactivate trước khi xóa để tránh nhầm lẫn
            if (location.IsActive == true)
            {
                throw new BadRequestException("[Location][Delete] Không thể xóa vị trí đang hoạt động. Vui lòng ngừng hoạt động trước.");
            }

            // Không cho xóa nếu còn location con
            var allLocations = await _unitOfWork.Location.GetAllAsync();
            var hasChildren = allLocations.Any(l => l.ParentId == id);
            if (hasChildren)
            {
                throw new BadRequestException("[Location][Delete] Không thể xóa vì còn vị trí cấp dưới. Vui lòng xóa hoặc gán lại vị trí cấp dưới trước.");
            }

            await _unitOfWork.Location.DeleteAsync(location);
            await _unitOfWork.SaveChangesAsync();
        }

    }
}
