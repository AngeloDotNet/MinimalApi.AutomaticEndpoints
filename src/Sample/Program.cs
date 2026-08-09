using AppEngine.EFCore.DependencyInjection;
using CrudMinimalApiSample.Application.DTOs;
using CrudMinimalApiSample.Application.Mapping;
using CrudMinimalApiSample.Application.Validation;
using CrudMinimalApiSample.Domain.Entities;
using CrudMinimalApiSample.Endpoints;
using CrudMinimalApiSample.Infrastructure.Persistence;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace CrudMinimalApiSample;

//TODO: clean up
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Configuration.AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: true);

        builder.Services.AddOpenApi();
        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnection"));
        });

        //builder.Services.AddScoped<ICrudRepository<Product, Guid>, CrudRepository<Product, Guid>>();
        builder.Services.AddPersistence<Product, Guid, AppDbContext>();
        builder.Services.AddValidatorsFromAssemblyContaining<ProductCreateDtoValidator>();

        var app = builder.Build();

        app.MapOpenApi();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", $"{app.Environment.ApplicationName} v1");
        });

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (!db.Products.Any())
            {
                db.Products.AddRange(
                    new Product
                    {
                        Id = Guid.NewGuid(),
                        Name = "Keyboard",
                        Price = 49.90m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new Product
                    {
                        Id = Guid.NewGuid(),
                        Name = "Mouse",
                        Price = 19.90m,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                );

                db.SaveChanges();
            }
        }

        //app.MapCrud<Product, Guid, ProductDto, ProductCreateDto, ProductUpdateDto, ProductPatchDto>(
        //	routePrefix: "/api/products",
        //	toReadDto: ProductMapping.ToDto,
        //	toEntityFromCreate: ProductMapping.FromCreateDto,
        //	applyUpdate: ProductMapping.ApplyUpdate,
        //	applyPatch: ProductMapping.ApplyPatch
        //);

        app.MapCrud<Product, Guid, ProductDto, ProductCreateDto, ProductUpdateDto, AppDbContext>(routePrefix: "/api/products", tags: "Products Endpoints",
            validationGroupName: "Products", idSelector: p => p.Id,
            //toReadDto: entity => app.Services.GetRequiredService<AutoMapper.IMapper>().Map<ProductDto>(entity),
            toReadDto: ProductMapping.ToDto,
            //toEntityFromCreate: dto => app.Services.GetRequiredService<AutoMapper.IMapper>().Map<Product>(dto),
            toEntityFromCreate: ProductMapping.FromCreateDto,
            applyUpdate: ProductMapping.ApplyUpdate
        //applyUpdate: (entity, dto) =>
        //{
        //    var mapper = app.Services.GetRequiredService<AutoMapper.IMapper>();
        //    mapper.Map(dto, entity);
        //},
        //applyPatch: ProductMapping.ApplyPatch => method not found
        //applyPatch: (entity, dto) =>
        //{
        //    if (dto.Name is not null) entity.Name = dto.Name;
        //    if (dto.Price.HasValue) entity.Price = dto.Price.Value;
        //    if (dto.IsActive.HasValue) entity.IsActive = dto.IsActive.Value;
        //}
        );

        app.Run();
    }
}