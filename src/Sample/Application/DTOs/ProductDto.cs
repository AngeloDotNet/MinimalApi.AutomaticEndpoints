namespace CrudMinimalApiSample.Application.DTOs;

public sealed record ProductDto(
	Guid Id,
	string Name,
	decimal Price,
	bool IsActive,
	DateTime CreatedAt
);