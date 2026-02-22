# Clean Architecture Reference

A **Product & Category API** with shopping basket, built with **Clean Architecture**, **CQRS**, **MediatR**, **EF Core**, and **Redis**. Use it as a reference or starting point for .NET Web API projects.

## Table of Contents

- [Getting Started](#getting-started)
- [What's Included](#whats-included)
- [API Endpoints](#api-endpoints)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Concepts & Components](#concepts--components)
- [Design patterns](#design-patterns)
- [Global exception handler](#global-exception-handler)

---

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (local or Docker)
- Redis (optional; required for basket features)

### 1. Configure

Edit `src/CleanArchitecture.Reference.Api/appsettings.json` (or `appsettings.Development.json`):

- **DefaultConnection** — SQL Server connection string. Replace **`YOUR_SQL_PASSWORD`** with your actual SQL Server password (e.g. the `sa` password or your database user password).
- **RedisSettings:ConnectionString** — Redis server address and port:
  - **Local Redis:** use `localhost:6379`.
  - **Remote Redis:** use the server IP and port, e.g. `192.168.1.100:6379` or `10.0.0.5:6379`.
  - Omit or leave blank if you're not using the basket.

### 2. Build (optional)

```bash
dotnet build CleanArchitecture.Reference.sln
```

### 3. Run

```bash
cd src/CleanArchitecture.Reference.Api
dotnet run
```

Open **Swagger** at `https://localhost:7xxx/swagger` (port in console). The app uses `EnsureCreated()` on startup; for production, use EF Core migrations.

---

## What's Included

| Area | Description |
|------|-------------|
| **Categories** | CRUD, list with optional product count, filter by active. |
| **Products** | CRUD, paged list with search, filters, sorting; price as `Money` (amount + currency). |
| **Basket** | Stored in Redis: get basket, add/remove items, delete basket. |

---

## API Endpoints

### Categories — `/api/category`

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/category` | List categories (query: `activeOnly`) |
| GET | `/api/category/{id}` | Get by ID (query: `includeProducts`) |
| POST | `/api/category` | Create (body: Name, Description, ImageUrl) |
| PUT | `/api/category/{id}` | Update |
| DELETE | `/api/category/{id}` | Delete (soft delete) |

### Products — `/api/product`

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/product` | Paginated list (PageNumber, PageSize, SearchTerm, CategoryId, MinPrice, MaxPrice, SortBy, SortDescending, IsActive) |
| GET | `/api/product/{id}` | Get by ID |
| POST | `/api/product` | Create |
| PUT | `/api/product/{id}` | Update |
| DELETE | `/api/product/{id}` | Delete |

### Basket — `/api/Basket`

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/Basket/{id}` | Get basket (default id: `developer`) |
| POST | `/api/Basket/addItem/{basketId}` | Add item (body: ProductId, Quantity) |
| DELETE | `/api/Basket/removeItem` | Remove/decrease item (body: Id, ProductId, Quantity) |
| DELETE | `/api/Basket/{id}` | Delete basket |
| GET | `/api/Basket/users` | List basket IDs (e.g. for dev) |

Responses use a `Result<T>` style: check `IsSuccess`; on failure, `Error` or `Errors` hold the message(s). Validation errors return **400** with a standard JSON shape.

---

## Tech Stack

- **.NET 9** — ASP.NET Core Web API  
- **Entity Framework Core 9** — SQL Server  
- **MediatR** — CQRS / mediator  
- **FluentValidation** — request validation  
- **AutoMapper** — entity ↔ DTO mapping  
- **Redis** (StackExchange.Redis) — basket storage  
- **Serilog** — logging (console + file)  
- **Swagger** — API docs  

---

## Architecture

The solution follows **Clean Architecture**: dependencies point inward; the Domain has no dependencies on outer layers.

| Layer | Project | Role |
|-------|---------|------|
| **Domain** | CleanArchitecture.Reference.Domain | Entities, value objects (e.g. Money), events, exceptions, base types (BaseEntity, ValueObject) |
| **Application** | CleanArchitecture.Reference.Application | Commands, queries, handlers, DTOs, validators, behaviors, repository and unit-of-work interfaces |
| **Persistence** | CleanArchitecture.Reference.Persistence | EF Core DbContext, generic repository + Unit of Work implementations, Redis, migrations |
| **Web API** | CleanArchitecture.Reference.Api | Controllers, middleware, Swagger, Serilog |

The API is wired to **Persistence** for data access and Redis. A separate **Infrastructure** project exists in the solution; see `Program.cs` and `AddPersistenceServices` for which implementation is used.

---

## Project Structure

```
src/
├── CleanArchitecture.Reference.Api/          # Web API, controllers, middleware
├── CleanArchitecture.Reference.Application/  # Commands, queries, handlers, DTOs, behaviors
├── CleanArchitecture.Reference.Domain/       # Entities, events, value types, exceptions
├── CleanArchitecture.Reference.Infrastructure/  # Alternative implementations (optional)
└── CleanArchitecture.Reference.Persistence/  # DbContext, repositories, Unit of Work, Redis
```

- **Api** — Controllers (Categories, Products, Basket), ExceptionHandlingMiddleware, Program.cs, Swagger.  
- **Application** — Features (Categories, Products) with Commands, Queries, EventHandlers; Behaviors (Validation, Logging); Common (Result, PagedResult); DTOs; Interfaces (IRepository, IUnitOfWork, etc.).  
- **Domain** — AggregateModels (Category, Product, CustomerBasket, BasketItem), Events, Exceptions, SeedWork (BaseEntity, ValueObject), ValueObjects (Money).  
- **Persistence** — ApplicationDbContext, repository implementations, UnitOfWork, Redis extension, EF configurations, migrations.

---

## Concepts & Components

Short reference for the main building blocks.

### Domain

- **IAggregateRoot** — Marker interface on root entities (Category, Product, CustomerBasket); used for repositories and consistency boundaries.
- **BaseEntity** — Base class for entities: Id, audit fields, IsDeleted, and a list of domain events. Use `AddDomainEvent(...)`; the DbContext publishes them after `SaveChangesAsync`.
- **ValueObject** — Base class for value objects (e.g. Money): equality by components via `GetEqualityComponents()`, immutable by convention. No identity; defined only by its attributes.
- **BaseDomainEvent** — Base for events (MediatR `INotification`); has OccurredOn, EventId. Concrete events are published after a successful save.

### Handlers

- **CommandHandlers** — Handle create/update/delete. Implement `IRequestHandler<TCommand, TResponse>`. Called via `_mediator.Send(command)`.
- **QueryHandlers** — Handle read operations. Implement `IRequestHandler<TQuery, TResponse>`. Called via `_mediator.Send(query)`.
- **EventHandlers** — React to domain events (e.g. CategoryCreated). Implement `INotificationHandler<TEvent>`. Called after save via `_mediator.Publish(event)`. Use for side effects only (logging, notifications, cache), not for changing the entity.

### Pipeline behaviors

- **ValidationBehavior** — Runs before the handler. Uses FluentValidation; on failure throws ValidationException → **400** with error details.
- **LoggingBehavior** — Logs request name and duration around the handler.

### Result & value objects

- **Result / Result&lt;T&gt;** — Handlers return success or failure; controllers map to HTTP status (e.g. 404, 400).
- **Money** — Value object (inherits `ValueObject`): immutable product price (Amount + Currency); equality by value; enforces non-negative amount and valid currency.

---

## Design patterns

Data access and application structure use common Clean Architecture patterns.

### Generic Repository

A **generic repository** abstracts persistence so the Application layer does not depend on EF Core.

| Piece | Location | Description |
|-------|----------|-------------|
| **`IRepository<T>`** | Application/Interfaces | Generic contract: `GetByIdAsync`, `GetAllAsync`, `GetAsync` (predicate, orderBy, includes), `AddAsync`, `UpdateAsync`, `DeleteAsync`, `CountAsync`, `ExistsAsync`. |
| **`RepositoryBase<T>`** | Persistence | EF Core implementation using `DbContext.Set<T>()`, with `AsNoTracking` and `Include` support. |
| **`ICategoryRepository`** | Application | Extends `IRepository<Category>`; adds `GetCategoryByNameAsync`, `GetActiveCategoriesAsync`, `GetCategoryWithProductsAsync`. |
| **`IProductRepository`** | Application | Extends `IRepository<Product>`; adds `GetProductByIdWithCategoryAsync`, `GetProductsByCategoryAsync`, paged `GetProductsAsync`, `SearchProductsAsync`. |
| **`IBasketRepository`** | Application | Redis-only: get/update/delete basket, add/remove items. |

Implementations are registered in Persistence (e.g. `AddScoped(typeof(IRepository<>), typeof(RepositoryBase<>))`).

### Other patterns

- **CQRS** — Separate commands and queries; one handler per use case (MediatR).
- **Mediator** — Controllers use `IMediator.Send`; no direct handler references.
- **Result pattern** — Handlers return `Result` / `Result<T>`; controllers map to HTTP status (see [Result & value objects](#result--value-objects)).
- **Pipeline behaviors** — Validation and logging wrap every request (see [Pipeline behaviors](#pipeline-behaviors)).
- **Domain events** — Entities raise events; DbContext publishes after save for side effects (logging, cache, etc.).

---

## Global exception handler

**ExceptionHandlingMiddleware** centralizes error handling: unhandled exceptions are caught and returned as JSON with an appropriate status code.

| Exception type | HTTP status |
|----------------|-------------|
| ValidationException | 400 |
| NotFoundException | 404 |
| DomainException | 400 |
| UnauthorizedAccessException | 401 |
| Other | 500 |
