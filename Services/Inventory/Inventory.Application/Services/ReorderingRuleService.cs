using Inventory.Application.DTOs;
using Inventory.Application.DTOs.Common;
using Inventory.Application.DTOs.ReorderingRule;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;
using Inventory.Domain.Common.Constants;
using Inventory.Domain.Entities;
using StackExchange.Redis;

namespace Inventory.Application.Services
{
    public class ReorderingRuleService : IReorderingRuleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReorderingRuleService(IUnitOfWork unitOfWork) 
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ReOrderingRuleDto> CreateReOrderingRuleAsync(CreateReorderingRuleRequest request)
        {
            // Validate product exists
            var product = await _unitOfWork.Product.GetByIdAsync(request.ProductId);
            if (product == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy sản phẩm với ID {request.ProductId}");
            }

            //check valid location
            var location = await _unitOfWork.Location.GetByIdAsync(request.LocationId);
            if (location == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy địa điểm với ID {request.LocationId}");
            }

             // Check if rule already exists for this product and location
             var existingRule = await _unitOfWork.ReorderingRule.CheckExistingReorderRuleAsync(request.LocationId, request.ProductId);
             if (existingRule != null) 
             {
                throw new InvalidOperationException($"Quy tắc đặt hàng lại đã tồn tại cho sản phẩm ID {request.ProductId} và địa điểm ID {request.LocationId}");
             }


            // Validate trigger type
            if (!string.IsNullOrEmpty(request.TriggerType))
            {
                var validTriggerTypes = Enum.GetNames(typeof(ReorderingRuleTrigger));
                var triggerTypeValues = validTriggerTypes.Select(name => 
                {
                    var enumValue = (ReorderingRuleTrigger)Enum.Parse(typeof(ReorderingRuleTrigger), name);
                    return enumValue.ToString();
                }).ToList();

                if (!triggerTypeValues.Contains(request.TriggerType))
                {
                    throw new InvalidOperationException($"Loại kích hoạt không hợp lệ. Các loại hợp lệ là: {string.Join(", ", triggerTypeValues)}");
                }
            }

            // Validate quantities
            if (request.MinQty.HasValue && request.MaxQty.HasValue && request.MinQty >= request.MaxQty)
            {
                throw new InvalidOperationException("Số lượng tối thiểu phải nhỏ hơn số lượng tối đa");
            }
            if(request.MinQty < 0)
            {
                throw new InvalidOperationException("Số lượng tối thiểu phải lớn hơn hoặc bằng 0");
            }

            // Create new reordering rule
            var reorderingRule = new ReorderingRule
            {
                ProductId = request.ProductId,
                LocationId = request.LocationId,
                MinQty = request.MinQty,
                MaxQty = request.MaxQty,
                TriggerType = request.TriggerType ?? ReorderingRuleTrigger.Manual.ToString(),
                IsActive =  true,
                CreatedAt = DateTime.UtcNow
            };

            var createdRule = await _unitOfWork.ReorderingRule.CreateReOrderingRuleAsync(reorderingRule);
            await _unitOfWork.SaveChangesAsync();

            return new ReOrderingRuleDto
            {
                Id = createdRule.Id,
                ProductId = createdRule.ProductId.Value,
                LocationId = createdRule.LocationId.Value,
                MinQty = createdRule.MinQty,
                MaxQty = createdRule.MaxQty,
                TriggerType = createdRule.TriggerType,
                IsActive = createdRule.IsActive,
                CreatedAt = createdRule.CreatedAt
            };
        }

        public async Task<bool> DeleteReOrderingRuleAsync(int locationId, int productId)
        {
            var reorderRule = await _unitOfWork.ReorderingRule.DeleteReorderingRuleAsync(locationId, productId);
            if (reorderRule == null)
            {
                throw new KeyNotFoundException("Không tìm thấy quy tắc đặt hàng lại");
            }
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<PagedResultDto<ReOrderingRuleDto>> GetPaginatedAsync(int page, int pageSize, bool? isActive = null, string? search = null, int? locationId = null)
        {
            if (page < 1)
                throw new InvalidOperationException("Trang phải lớn hơn 0.");
            if (pageSize < 1 || pageSize > 100)
                throw new InvalidOperationException("Kích thước trang phải từ 1 đến 100.");

            var (reorderingRules, totalCount) = await _unitOfWork.ReorderingRule.GetPaginatedAsync(page, pageSize, isActive, search, locationId);
            
            var data = reorderingRules.Select(rule => new ReOrderingRuleDto
            {
                Id = rule.Id,
                ProductId = rule.ProductId,
                LocationId = rule.LocationId,
                MinQty = rule.MinQty,
                MaxQty = rule.MaxQty,
                TriggerType = rule.TriggerType,
                IsActive = rule.IsActive,
                CreatedAt = rule.CreatedAt
            }).ToList();

            var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

            return new PagedResultDto<ReOrderingRuleDto>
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

        public async Task<List<ReOrderingRuleDto>> GetReOrderingRuleByLocationIdAsync(int locationId)
        {
            var reorderRules = await _unitOfWork.ReorderingRule.GetReOrderingRuleByLocationIdAsync(locationId);
            if (reorderRules == null || !reorderRules.Any())
            {
                throw new KeyNotFoundException("Không tìm thấy quy tắc đặt hàng lại cho địa điểm này.");
            }

            return reorderRules.Select(reorderRule => new ReOrderingRuleDto
            {
                Id = reorderRule.Id,
                ProductId = reorderRule.ProductId,
                LocationId = reorderRule.LocationId,
                MinQty = reorderRule.MinQty,
                MaxQty = reorderRule.MaxQty,
                TriggerType = reorderRule.TriggerType,
                IsActive = reorderRule.IsActive,
                CreatedAt = reorderRule.CreatedAt
            }).ToList();
        }

        public async Task<bool> ReActivateReOrderingRuleAsync(int locationId, int productId)
        {
            var reorderRule = await _unitOfWork.ReorderingRule.ReActivateReOrderingRuleAsync(locationId, productId);
            if (reorderRule == null)
            {
                throw new KeyNotFoundException("Không tìm thấy quy tắc đặt hàng lại");
            }
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<ReOrderingRuleDto> UpdaReOrOrderingRuleAsync(UpdateReorderingRuleRequest request, int locationId, int productId)
        {
            var reorderRule = await _unitOfWork.ReorderingRule.GetActiveReorderingRuleAsync(locationId, productId);
            if (reorderRule == null)
            {
                throw new KeyNotFoundException("Quy tắc đặt hàng lại không tồn tại.");
            }

            // Validate trigger type
            if (!string.IsNullOrEmpty(request.TriggerType))
            {
                var validTriggerTypes = Enum.GetNames(typeof(ReorderingRuleTrigger));
                var triggerTypeValues = validTriggerTypes.Select(name =>
                {
                    var enumValue = (ReorderingRuleTrigger)Enum.Parse(typeof(ReorderingRuleTrigger), name);
                    return enumValue.ToString();
                }).ToList();

                if (!triggerTypeValues.Contains(request.TriggerType))
                {
                    throw new InvalidOperationException($"Loại kích hoạt không hợp lệ. Các loại hợp lệ là: {string.Join(", ", triggerTypeValues)}");
                }
            }

            reorderRule.MinQty = request.MinQty;
            reorderRule.MaxQty = request.MaxQty;
            reorderRule.TriggerType = request.TriggerType;

            await _unitOfWork.ReorderingRule.UpdateReOrderingRuleAsync(reorderRule);
            await _unitOfWork.SaveChangesAsync();

            return new ReOrderingRuleDto
            {
                Id = reorderRule.Id,
                ProductId = reorderRule.ProductId.Value,
                LocationId = reorderRule.LocationId.Value,
                MinQty = reorderRule.MinQty,
                MaxQty = reorderRule.MaxQty,
                TriggerType = reorderRule.TriggerType,
                IsActive = reorderRule.IsActive,
                CreatedAt = reorderRule.CreatedAt
            };
        }
    }
}
