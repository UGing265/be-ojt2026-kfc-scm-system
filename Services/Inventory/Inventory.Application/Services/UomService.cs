using Inventory.Application.DTOs;
using Inventory.Application.IRepositories;
using Inventory.Application.IServices;

namespace Inventory.Application.Services;

public class UomService : IUomService
{
    private readonly IUomRepository _uomRepository;

    public UomService(IUomRepository uomRepository)
    {
        _uomRepository = uomRepository;
    }

    public async Task<IEnumerable<UomDto>> GetAllAsync()
    {
        var uoms = await _uomRepository.GetAllAsync();

        return uoms.Select(u => new UomDto
        {
            Id = u.Id,
            Name = u.Name,
            Category = u.Category,
            ConversionRatio = u.ConversionRatio,
            IsBaseUnit = u.IsBaseUnit
        });
    }
}
