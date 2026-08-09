using AppEngine.EFCore.Repositories.Interfaces;
using CrudMinimalApiSample.Application.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudMinimalApiSample.Endpoints;

//TODO: clean up
public static class CrudEndpoints
{
    //public static RouteGroupBuilder MapCrud<TEntity, TKey, TReadDto, TCreateDto, TUpdateDto, TPatchDto>(this IEndpointRouteBuilder app, string routePrefix,
    //    string tags, string validationGroupName, Func<TEntity, TKey> idSelector, Func<TEntity, TReadDto> toReadDto, Func<TCreateDto, TEntity> toEntityFromCreate,
    //    Action<TEntity, TUpdateDto> applyUpdate, Action<TEntity, TPatchDto> applyPatch)
    //    where TEntity : class
    //    where TKey : notnull
    //    where TCreateDto : class
    //    where TUpdateDto : class
    //    where TPatchDto : class
    public static RouteGroupBuilder MapCrud<TEntity, TKey, TReadDto, TCreateDto, TUpdateDto, TDbContext>(this IEndpointRouteBuilder app, string routePrefix,
    string tags, string validationGroupName, Func<TEntity, TKey> idSelector, Func<TEntity, TReadDto> toReadDto, Func<TCreateDto, TEntity> toEntityFromCreate,
    Action<TEntity, TUpdateDto> applyUpdate)
    where TEntity : class
    where TKey : notnull
    where TCreateDto : class
    where TUpdateDto : class
    where TDbContext : DbContext
    {
        var entityName = typeof(TEntity).Name;
        var group = app.MapGroup(routePrefix)
            .WithTags(tags);

        // Get all
        //group.MapGet("/", async (ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        group.MapGet("/", async (IRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var items = await repo.GetAllAsync(ct);
            return Results.Ok(items.Select(toReadDto));
        })
        .WithName($"{routePrefix}_GetAll")
        .WithDescription($"Gets all {entityName} entities.")
        .WithSummary($"Gets all {entityName} entities.");

        // Get by id
        //group.MapGet("/{id}", async (TKey id, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        group.MapGet("/{id}", async (TKey id, IRepository<TEntity, TKey> repo, CancellationToken ct) =>
        {
            var item = await repo.GetByIdAsync(id, ct);
            return item is null ? Results.NotFound() : Results.Ok(toReadDto(item));
        })
        .WithName($"{routePrefix}_GetById")
        .WithDescription($"Gets a {entityName} entity by its ID.")
        .WithSummary($"Gets a {entityName} entity by its ID.");

        // Create
        //group.MapPost("/", async ([FromBody] TCreateDto dto, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        group.MapPost("/", async ([FromBody] TCreateDto dto, IRepository<TEntity, TKey> repo, TDbContext dbContext, CancellationToken ct) =>
        {
            var entity = toEntityFromCreate(dto);
            //var created = await repo.AddAsync(entity, ct);
            await repo.AddAsync(entity, ct);
            await dbContext.SaveChangesAsync(ct);

            //return Results.Created($"{routePrefix}/{idSelector(created)}", toReadDto(created));
            return Results.Created($"{routePrefix}/{idSelector(entity)}", toReadDto(entity));
        })
        .AddEndpointFilter<ValidationFilter<TCreateDto>>()
        .WithName($"{validationGroupName}_Create")
        .WithDescription($"Creates a new {entityName} entity.")
        .WithSummary($"Creates a new {entityName} entity.");

        // Update
        //group.MapPut("/{id}", async (TKey id, [FromBody] TUpdateDto dto, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        group.MapPut("/{id}", async (TKey id, [FromBody] TUpdateDto dto, IRepository<TEntity, TKey> repo, TDbContext dbContext, CancellationToken ct) =>
        {
            var entity = await repo.GetByIdAsync(id, ct);

            if (entity is null)
            {
                return Results.NotFound();
            }

            applyUpdate(entity, dto);
            //await repo.UpdateAsync(entity, ct);
            repo.Update(entity);
            await dbContext.SaveChangesAsync(ct);

            return Results.NoContent();
        })
        .AddEndpointFilter<ValidationFilter<TUpdateDto>>()
        .WithName($"{validationGroupName}_Update")
        .WithDescription($"Updates an existing {entityName} entity.")
        .WithSummary($"Updates an existing {entityName} entity.");

        // Patch - Method not implemented in this example, but you can add it similarly to the Update method.
        //group.MapPatch("/{id}", async (TKey id, [FromBody] TPatchDto dto, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        //group.MapPatch("/{id}", async (TKey id, [FromBody] TPatchDto dto, IRepository<TEntity, TKey> repo, CancellationToken ct) =>
        //{
        //    var entity = await repo.GetByIdAsync(id, ct);

        //    if (entity is null)
        //    {
        //        return Results.NotFound();
        //    }

        //    applyPatch(entity, dto);
        //    await repo.UpdateAsync(entity, ct);

        //    return Results.NoContent();
        //})
        //.AddEndpointFilter<ValidationFilter<TPatchDto>>()
        //.WithName($"{validationGroupName}_Patch")
        //.WithDescription($"Partially updates an existing {entityName} entity.")
        //.WithSummary($"Partially updates an existing {entityName} entity.");

        // Delete
        //group.MapDelete("/{id}", async (TKey id, ICrudRepository<TEntity, TKey> repo, CancellationToken ct) =>
        group.MapDelete("/{id}", async (TKey id, IRepository<TEntity, TKey> repo, TDbContext dbContext, CancellationToken ct) =>
        {
            //var deleted = await repo.DeleteAsync(id, ct);
            var entity = await repo.GetByIdAsync(id, ct);

            if (entity is null)
            {
                return Results.NotFound();
            }

            //var deleted = await repo.Delete(id, ct);
            repo.Delete(entity);
            await dbContext.SaveChangesAsync(ct);
            //return deleted ? Results.NoContent() : Results.NotFound();
            return Results.NoContent();
        })
        .WithName($"{validationGroupName}_Delete")
        .WithDescription($"Deletes an existing {entityName} entity.")
        .WithSummary($"Deletes an existing {entityName} entity.");

        return group;
    }
}