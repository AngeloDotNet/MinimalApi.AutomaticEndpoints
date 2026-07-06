namespace CrudMinimalApiSample.Application.DTOs;

public sealed record ProductCreateDto(
	string Name,
	decimal Price,
	bool IsActive
);