using AppEngine.EFCore.Entities;

namespace CrudMinimalApiSample.Domain.Entities;

public class Product : BaseEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}