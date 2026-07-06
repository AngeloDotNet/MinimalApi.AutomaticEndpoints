namespace CrudMinimalApiSample.Application.DTOs;

public sealed record ProductPatchDto(
	string? Name,
	decimal? Price,
	bool? IsActive
);