# CrudMinimalApiSample

Progetto di esempio in **.NET 10** con **Minimal API**, **Repository Pattern**, **AutoMapper**, **FluentValidation**, **EF Core SQL Server**, **migrazioni**, **Swagger** e **endpoint CRUD generici**.

L’obiettivo è mostrare come costruire una base riutilizzabile per esporre operazioni CRUD su qualsiasi entità, mantenendo separati:

- dominio
- DTO
- mapping
- validazione
- persistenza
- endpoint HTTP

---

## Funzionalità

- **GET all**
- **GET by id**
- **POST**
- **PUT**
- **PATCH**
- **DELETE**
- Repository generico
- Mapping con AutoMapper
- Validazione automatica con FluentValidation
- Endpoint filter per validazione
- EF Core con SQL Server
- Migrazioni database
- Swagger / OpenAPI

---

## Stack

- **Runtime**: .NET 10
- **API**: ASP.NET Core Minimal API
- **Persistenza**: Entity Framework Core 10
- **Database**: SQL Server
- **Mapping**: AutoMapper
- **Validazione**: FluentValidation
- **Documentazione API**: Swagger / Swashbuckle

<!--
---

## Struttura del progetto

```text
CrudMinimalApiSample/
├─ CrudMinimalApiSample.csproj
├─ Program.cs
├─ appsettings.json
├─ Domain/
│  └─ Entities/
│     └─ Product.cs
├─ Application/
│  ├─ Abstractions/
│  │  └─ ICrudRepository.cs
│  ├─ DTOs/
│  │  ├─ ProductDto.cs
│  │  ├─ ProductCreateDto.cs
│  │  ├─ ProductUpdateDto.cs
│  │  └─ ProductPatchDto.cs
│  ├─ Mapping/
│  │  └─ ProductProfile.cs
│  └─ Validation/
│     ├─ ProductCreateDtoValidator.cs
│     ├─ ProductUpdateDtoValidator.cs
│     └─ ProductPatchDtoValidator.cs
├─ Infrastructure/
│  └─ Persistence/
│     ├─ AppDbContext.cs
│     └─ CrudRepository.cs
└─ Api/
   ├─ Endpoints/
   │  ├─ CrudEndpoints.cs
   │  └─ ValidationFilter.cs
   └─ Extensions/
      └─ ServiceCollectionExtensions.cs
-->