using CrudMinimalApiSample.Application.Abstractions.Interfaces;
using CrudMinimalApiSample.Application.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CrudMinimalApiSample.Endpoints;

public static class CrudEndpoints
{
    //public static RouteGroupBuilder MapCrud<TEntity, TKey, TReadDto, TCreateDto, TUpdateDto, TPatchDto>(this IEndpointRouteBuilder app, string routePrefix,
    //    Func<TEntity, TReadDto> toReadDto, Func<TCreateDto, TEntity> toEntityFromCreate, Action<TEntity, TUpdateDto> applyUpdate,
    //    Action<TEntity, TPatchDto> applyPatch)
    //    where TEntity : class
    //    where TKey : notnull
    public static RouteGroupBuilder MapCrud<TEntity, TKey, TReadDto, TCreateDto, TUpdateDto, TPatchDto>(this IEndpointRouteBuilder app, string routePrefix,
        //string validationGroupName, Func<TEntity, TKey> idSelector,
        Func<TEntity, TReadDto> toReadDto, Func<TCreateDto, TEntity> toEntityFromCreate, Action<TEntity, TUpdateDto> applyUpdate, Action<TEntity, TPatchDto> applyPatch)
        where TEntity : class
        where TKey : notnull
        where TCreateDto : class
        where TUpdateDto : class
        where TPatchDto : class
    {
        var group = app.MapGroup(routePrefix);

        group.MapGet("/", async (ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var items = await repo.GetAllAsync(ct);
            return Results.Ok(items.Select(toReadDto));
        })
        .WithName($"{routePrefix}_GetAll");

        group.MapGet("/{id}", async (TKey id, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var item = await repo.GetByIdAsync(id, ct);
            return item is null ? Results.NotFound() : Results.Ok(toReadDto(item));
        })
        .WithName($"{routePrefix}_GetById");

        group.MapPost("/", async ([FromBody] TCreateDto dto, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var entity = toEntityFromCreate(dto);
            var created = await repo.AddAsync(entity, ct);

            return Results.Created($"{routePrefix}/{GetEntityId(created)}", toReadDto(created));
        })
        .AddEndpointFilter<ValidationFilter<TCreateDto>>()
        .WithName($"{routePrefix}_Create");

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
        .WithName($"{routePrefix}_Update");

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
        .WithName($"{routePrefix}_Patch");

        group.MapDelete("/{id}", async (TKey id, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var deleted = await repo.DeleteAsync(id, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName($"{routePrefix}_Delete");

        return group;
    }

    private static string GetEntityId<TEntity>(TEntity entity)
    {
        var prop = typeof(TEntity).GetProperty("Id");

        if (prop is null)
        {
            return string.Empty;
        }

        var value = prop.GetValue(entity);
        return value?.ToString() ?? string.Empty;
    }
}