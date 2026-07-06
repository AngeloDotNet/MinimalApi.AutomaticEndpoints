namespace CrudMinimalApiSample.Application.DTOs;

public sealed record ProductUpdateDto(
	string Name,
	decimal Price,
	bool IsActive
);