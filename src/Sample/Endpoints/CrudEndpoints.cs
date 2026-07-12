using CrudMinimalApiSample.Application.Abstractions.Interfaces;
using CrudMinimalApiSample.Application.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CrudMinimalApiSample.Endpoints;

public static class CrudEndpoints
{
    //private static readonly ConcurrentDictionary<Type, PropertyInfo?> idPropertyCache = new();

    //public static RouteGroupBuilder MapCrud<TEntity, TKey, TReadDto, TCreateDto, TUpdateDto, TPatchDto>(this IEndpointRouteBuilder app, string routePrefix,
    //    Func<TEntity, TReadDto> toReadDto, Func<TCreateDto, TEntity> toEntityFromCreate, Action<TEntity, TUpdateDto> applyUpdate,
    //    Action<TEntity, TPatchDto> applyPatch)
    //    where TEntity : class
    //    where TKey : notnull
    public static RouteGroupBuilder MapCrud<TEntity, TKey, TReadDto, TCreateDto, TUpdateDto, TPatchDto>(this IEndpointRouteBuilder app, string routePrefix,
        string tags, string validationGroupName, Func<TEntity, TKey> idSelector, Func<TEntity, TReadDto> toReadDto, Func<TCreateDto, TEntity> toEntityFromCreate,
        Action<TEntity, TUpdateDto> applyUpdate, Action<TEntity, TPatchDto> applyPatch)
        where TEntity : class
        where TKey : notnull
        where TCreateDto : class
        where TUpdateDto : class
        where TPatchDto : class
    {
        var entityName = typeof(TEntity).Name;
        var group = app.MapGroup(routePrefix)
            .WithTags(tags);

        // Get all
        group.MapGet("/", async (ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var items = await repo.GetAllAsync(ct);
            return Results.Ok(items.Select(toReadDto));
        })
        .WithName($"{routePrefix}_GetAll")
        .WithDescription($"Gets all {entityName} entities.")
        .WithSummary($"Gets all {entityName} entities.");

        // Get by id
        group.MapGet("/{id}", async (TKey id, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var item = await repo.GetByIdAsync(id, ct);
            return item is null ? Results.NotFound() : Results.Ok(toReadDto(item));
        })
        .WithName($"{routePrefix}_GetById")
        .WithDescription($"Gets a {entityName} entity by its ID.")
        .WithSummary($"Gets a {entityName} entity by its ID.");

        // Create
        group.MapPost("/", async ([FromBody] TCreateDto dto, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var entity = toEntityFromCreate(dto);
            var created = await repo.AddAsync(entity, ct);

            //return Results.Created($"{routePrefix}/{GetEntityId(created)}", toReadDto(created));
            return Results.Created($"{routePrefix}/{idSelector(created)}", toReadDto(created));
        })
        .AddEndpointFilter<ValidationFilter<TCreateDto>>()
        //.WithName($"{routePrefix}_Create")
        .WithName($"{validationGroupName}_Create")
        .WithDescription($"Creates a new {entityName} entity.")
        .WithSummary($"Creates a new {entityName} entity.");

        // Update
        group.MapPut("/{id}", async (TKey id, [FromBody] TUpdateDto dto, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var entity = await repo.GetByIdAsync(id, ct);

            if (entity is null)
            {
                return Results.NotFound();
            }

            applyUpdate(entity, dto);
            await repo.UpdateAsync(entity, ct);

            return Results.NoContent();
        })
        .AddEndpointFilter<ValidationFilter<TUpdateDto>>()
        //.WithName($"{routePrefix}_Update")
        .WithName($"{validationGroupName}_Update")
        .WithDescription($"Updates an existing {entityName} entity.")
        .WithSummary($"Updates an existing {entityName} entity.");

        // Patch
        group.MapPatch("/{id}", async (TKey id, [FromBody] TPatchDto dto, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var entity = await repo.GetByIdAsync(id, ct);

            if (entity is null)
            {
                return Results.NotFound();
            }

            applyPatch(entity, dto);
            await repo.UpdateAsync(entity, ct);

            return Results.NoContent();
        })
        .AddEndpointFilter<ValidationFilter<TPatchDto>>()
        //.WithName($"{routePrefix}_Patch")
        .WithName($"{validationGroupName}_Patch")
        .WithDescription($"Partially updates an existing {entityName} entity.")
        .WithSummary($"Partially updates an existing {entityName} entity.");

        // Delete
        group.MapDelete("/{id}", async (TKey id, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var deleted = await repo.DeleteAsync(id, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        //.WithName($"{routePrefix}_Delete")
        .WithName($"{validationGroupName}_Delete")
        .WithDescription($"Deletes an existing {entityName} entity.")
        .WithSummary($"Deletes an existing {entityName} entity.");

        return group;
    }

    //private static string GetEntityId<TEntity>(TEntity entity)
    //{
    //    var entityType = typeof(TEntity);
    //    var prop = idPropertyCache.GetOrAdd(entityType, type => type.GetProperty("Id"));

    //    if (prop is null)
    //    {
    //        return string.Empty;
    //    }

    //    var value = prop.GetValue(entity);
    //    return value?.ToString() ?? string.Empty;
    //}
}