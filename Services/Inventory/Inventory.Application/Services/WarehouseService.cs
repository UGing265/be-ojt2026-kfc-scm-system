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
        private readonly ILocationService _locationService;

        public WarehouseService(IUnitOfWork unitOfWork, ILocationService locationService)
        {
            _unitOfWork = unitOfWork;
            _locationService = locationService;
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
                ManagerName = w.ManagerName,
                WarehouseType = w.WarehouseType,
                AreaSqm = w.AreaSqm,
                IsActive = w.IsActive ?? false,
                Notes = w.Notes,
                CreatedAt = w.CreatedAt,
                UpdatedAt = w.UpdatedAt
            });
        }

        public async Task<PagedResultDto<WarehouseDto>> GetPaginatedAsync(int page, int pageSize, bool? isActive = null, string? search = null)
        {
            if (page < 1)
                throw new BadRequestException("Page must be greater than 0.");
            if (pageSize < 1 || pageSize > 100)
                throw new BadRequestException("PageSize must be between 1 and 100.");

            var (items, totalCount) = await _unitOfWork.Warehouse.GetPaginatedAsync(page, pageSize, isActive, search);
            var data = items.Select(w => new WarehouseDto
            {
                Id = w.Id,
                WarehouseCode = w.WarehouseCode,
                Name = w.Name,
                Address = w.Address,
                Phone = w.Phone,
                Email = w.Email,
                ManagerName = w.ManagerName,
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

        public async Task<IEnumerable<WarehouseDto>> GetActivesAsync()
        {
            var warehouses = await _unitOfWork.Warehouse.GetAllAsync();
            var filtered = warehouses.Where(w => w.IsActive == true);

            return filtered.Select(w => new WarehouseDto
            {
                Id = w.Id,
                WarehouseCode = w.WarehouseCode,
                Name = w.Name,
                Address = w.Address,
                Phone = w.Phone,
                Email = w.Email,
                ManagerName = w.ManagerName,
                WarehouseType = w.WarehouseType,
                AreaSqm = w.AreaSqm,
                IsActive = w.IsActive ?? false,
                Notes = w.Notes,
                CreatedAt = w.CreatedAt,
                UpdatedAt = w.UpdatedAt
            });
        }

        public async Task<IEnumerable<WarehouseDto>> GetInactivesAsync()
        {
            var warehouses = await _unitOfWork.Warehouse.GetAllAsync();
            var filtered = warehouses.Where(w => w.IsActive != true);

            return filtered.Select(w => new WarehouseDto
            {
                Id = w.Id,
                WarehouseCode = w.WarehouseCode,
                Name = w.Name,
                Address = w.Address,
                Phone = w.Phone,
                Email = w.Email,
                ManagerName = w.ManagerName,
                WarehouseType = w.WarehouseType,
                AreaSqm = w.AreaSqm,
                IsActive = w.IsActive ?? false,
                Notes = w.Notes,
                CreatedAt = w.CreatedAt,
                UpdatedAt = w.UpdatedAt
            });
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
                ManagerName = warehouse.ManagerName,
                WarehouseType = warehouse.WarehouseType,
                AreaSqm = warehouse.AreaSqm,
                IsActive = warehouse.IsActive ?? false,
                Notes = warehouse.Notes,
                CreatedAt = warehouse.CreatedAt,
                UpdatedAt = warehouse.UpdatedAt
            };
        }

        public async Task CreateAsync(CreateWarehouseDto dto)
        {
            dto.WarehouseCode = dto.WarehouseCode.Trim();
            dto.Name = dto.Name.Trim();

            if (string.IsNullOrWhiteSpace(dto.WarehouseCode) || dto.WarehouseCode.Length > 15)
            {
                throw new BadRequestException("WarehouseCode cannot be empty and must not exceed 15 characters.");
            }

            if (dto.Name.Length > 255)
            {
                throw new BadRequestException("Warehouse name cannot exceed 255 characters.");
            }

            if (dto.Address != null && dto.Address.Length > 500)
            {
                throw new BadRequestException("Warehouse address cannot exceed 500 characters.");
            }

            if (dto.Phone != null && dto.Phone.Length > 50)
            {
                throw new BadRequestException("Warehouse phone cannot exceed 50 characters.");
            }

            if (dto.Email != null && dto.Email.Length > 255)
            {
                throw new BadRequestException("Warehouse email cannot exceed 255 characters.");
            }

            if (dto.ManagerName != null && dto.ManagerName.Length > 255)
            {
                throw new BadRequestException("Warehouse manager name cannot exceed 255 characters.");
            }

            if (dto.WarehouseType != null && dto.WarehouseType.Length > 100)
            {
                throw new BadRequestException("Warehouse type cannot exceed 100 characters.");
            }

            var allWarehouses = await _unitOfWork.Warehouse.GetAllAsync();
            var nameExists = allWarehouses.Any(w =>
                w.Name != null &&
                dto.Name != null &&
                w.Name.ToLower() == dto.Name.ToLower());
            if (nameExists)
            {
                throw new ConflictException(
                    $"Conflict: A warehouse with the name '{dto.Name}' already exists.");
            }

            var existing = await _unitOfWork.Warehouse.GetByCodeAsync(dto.WarehouseCode);
            if (existing != null)
            {
                throw new ConflictException($"Conflict: A warehouse with the code '{dto.WarehouseCode}' already exists.");
            }

            var warehouse = new Warehouse
            {
                WarehouseCode = dto.WarehouseCode,
                Name = dto.Name,
                Address = dto.Address,
                Phone = dto.Phone,
                Email = dto.Email,
                ManagerName = dto.ManagerName,
                WarehouseType = dto.WarehouseType,
                AreaSqm = dto.AreaSqm,
                IsActive = true,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Warehouse.AddAsync(warehouse);
            await _locationService.CreateDefaultLocations(warehouse);
        }

        public async Task<WarehouseDto> CreateWithoutDefaultLocationsAsync(CreateWarehouseDto dto)
        {
            dto.WarehouseCode = dto.WarehouseCode.Trim();
            dto.Name = dto.Name.Trim();

            if (string.IsNullOrWhiteSpace(dto.WarehouseCode) || dto.WarehouseCode.Length > 15)
            {
                throw new BadRequestException("WarehouseCode cannot be empty and must not exceed 15 characters.");
            }

            if (dto.Name.Length > 255)
            {
                throw new BadRequestException("Warehouse name cannot exceed 255 characters.");
            }

            if (dto.Address != null && dto.Address.Length > 500)
            {
                throw new BadRequestException("Warehouse address cannot exceed 500 characters.");
            }

            if (dto.Phone != null && dto.Phone.Length > 50)
            {
                throw new BadRequestException("Warehouse phone cannot exceed 50 characters.");
            }

            if (dto.Email != null && dto.Email.Length > 255)
            {
                throw new BadRequestException("Warehouse email cannot exceed 255 characters.");
            }

            if (dto.ManagerName != null && dto.ManagerName.Length > 255)
            {
                throw new BadRequestException("Warehouse manager name cannot exceed 255 characters.");
            }

            if (dto.WarehouseType != null && dto.WarehouseType.Length > 100)
            {
                throw new BadRequestException("Warehouse type cannot exceed 100 characters.");
            }

            var allWarehouses = await _unitOfWork.Warehouse.GetAllAsync();
            var nameExists = allWarehouses.Any(w =>
                w.Name != null &&
                dto.Name != null &&
                w.Name.ToLower() == dto.Name.ToLower());
            if (nameExists)
            {
                throw new ConflictException(
                    $"Conflict: A warehouse with the name '{dto.Name}' already exists.");
            }

            var existing = await _unitOfWork.Warehouse.GetByCodeAsync(dto.WarehouseCode);
            if (existing != null)
            {
                throw new ConflictException($"Conflict: A warehouse with the code '{dto.WarehouseCode}' already exists.");
            }

            var warehouse = new Warehouse
            {
                WarehouseCode = dto.WarehouseCode,
                Name = dto.Name,
                Address = dto.Address,
                Phone = dto.Phone,
                Email = dto.Email,
                ManagerName = dto.ManagerName,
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
                ManagerName = warehouse.ManagerName,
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
                throw new NotFoundException($"The warehouse with ID {id} was not found.");
            }

            // Cho phép update từng phần: field nào null/empty thì giữ nguyên
            var newCode = dto.WarehouseCode?.Trim();
            var newName = dto.Name?.Trim();

            if (!string.IsNullOrWhiteSpace(newCode))
            {
                if (newCode.Length > 15)
                {
                    throw new BadRequestException("WarehouseCode cannot exceed 15 characters.");
                }

                // Chỉ check trùng khi thực sự đổi code
                if (!string.Equals(newCode, warehouse.WarehouseCode, StringComparison.OrdinalIgnoreCase))
                {
                    var existing = await _unitOfWork.Warehouse.GetByCodeAsync(newCode);
                    if (existing != null && existing.Id != id)
                    {
                        throw new ConflictException($"Conflict: A warehouse with the code '{newCode}' already exists.");
                    }
                }

                warehouse.WarehouseCode = newCode;
            }

            if (!string.IsNullOrWhiteSpace(newName))
            {
                if (newName.Length > 255)
                {
                    throw new BadRequestException("Warehouse name cannot exceed 255 characters.");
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
                        throw new ConflictException(
                            $"Conflict: A warehouse with the name '{newName}' already exists.");
                    }
                }

                warehouse.Name = newName;
            }

            if (dto.Address != null)
            {
                if (dto.Address.Length > 500)
                {
                    throw new BadRequestException("Warehouse address cannot exceed 500 characters.");
                }

                warehouse.Address = dto.Address;
            }

            if (dto.Phone != null)
            {
                if (dto.Phone.Length > 50)
                {
                    throw new BadRequestException("Warehouse phone cannot exceed 50 characters.");
                }

                warehouse.Phone = dto.Phone;
            }

            if (dto.Email != null)
            {
                if (dto.Email.Length > 255)
                {
                    throw new BadRequestException("Warehouse email cannot exceed 255 characters.");
                }

                warehouse.Email = dto.Email;
            }

            if (dto.ManagerName != null)
            {
                if (dto.ManagerName.Length > 255)
                {
                    throw new BadRequestException("Warehouse manager name cannot exceed 255 characters.");
                }

                warehouse.ManagerName = dto.ManagerName;
            }

            if (dto.WarehouseType != null)
            {
                if (dto.WarehouseType.Length > 100)
                {
                    throw new BadRequestException("Warehouse type cannot exceed 100 characters.");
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
                        throw new BadRequestException("Cannot deactivate this warehouse because it still has active locations. Please deactivate all locations of this warehouse first.");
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
                ManagerName = warehouse.ManagerName,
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
                throw new NotFoundException($"The warehouse with ID {id} was not found.");
            }

            var locations = await _unitOfWork.Location.GetAllAsync();
            var hasActiveLocation = locations.Any(l => l.WarehouseId == id && l.IsActive == true);
            if (hasActiveLocation)
            {
                throw new BadRequestException("Cannot deactivate this warehouse because it still has active locations. Please deactivate all locations of this warehouse first.");
            }

            await _unitOfWork.Warehouse.SetActiveStatusAsync(warehouse, false);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task ActivateAsync(int id)
        {
            var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(id);
            if (warehouse == null)
            {
                throw new NotFoundException($"The warehouse with ID {id} was not found.");
            }

            await _unitOfWork.Warehouse.SetActiveStatusAsync(warehouse, true);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var warehouse = await _unitOfWork.Warehouse.GetByIdAsync(id);
            if (warehouse == null)
            {
                throw new NotFoundException($"The warehouse with ID {id} was not found.");
            }

            // Bắt buộc kho phải đã được deactivate trước khi xóa
            if (warehouse.IsActive == true)
            {
                throw new BadRequestException("Cannot hard delete an active warehouse. Please deactivate it first.");
            }

            // Không cho xóa nếu vẫn còn location (kể cả inactive)
            var locations = await _unitOfWork.Location.GetAllAsync();
            var anyLocation = locations.Any(l => l.WarehouseId == id);
            if (anyLocation)
            {
                throw new BadRequestException("Cannot delete this warehouse because it still has locations. Please delete all locations of this warehouse first.");
            }

            await _unitOfWork.Warehouse.DeleteAsync(warehouse);
            await _unitOfWork.SaveChangesAsync();
        }

    }
}
