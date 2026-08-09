using CrudMinimalApiSample.Application.DTOs;
using CrudMinimalApiSample.Domain.Entities;

namespace CrudMinimalApiSample.Application.Mapping;

//TODO: clean up
public static class ProductMapping
{
    public static ProductDto ToDto(Product entity)
        => new(entity.Id, entity.Name, entity.Price, entity.IsActive, entity.CreatedAt);

    public static Product FromCreateDto(ProductCreateDto dto)
        => new()
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Price = dto.Price,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };

    public static void ApplyUpdate(Product entity, ProductUpdateDto dto)
    {
        entity.Name = dto.Name;
        entity.Price = dto.Price;
        entity.IsActive = dto.IsActive;
        // CreatedAt non si tocca
    }

    //public static void ApplyPatch(Product entity, ProductPatchDto dto)
    //{
    //	if (dto.Name is not null)
    //	{
    //		entity.Name = dto.Name;
    //	}

    //	if (dto.Price.HasValue)
    //	{
    //		entity.Price = dto.Price.Value;
    //	}

    //	if (dto.IsActive.HasValue)
    //	{
    //		entity.IsActive = dto.IsActive.Value;
    //	}
    //}
}