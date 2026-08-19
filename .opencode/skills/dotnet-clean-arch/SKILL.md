---
name: dotnet-clean-arch
description: Reference for .NET 8 Clean Architecture + CQRS + MediatR + EF Core + FluentValidation. Use when scaffolding, reviewing, or refactoring C# code that follows this stack. Triggers on "MediatR handler", "CQRS", "FluentValidation", "EF Core migration", "DbContext", "IRequestHandler", "FluentAssertions", "xUnit", "WebApplicationFactory", "Clean Architecture", "Application layer", "Domain entity", "infrastructure", "Result", "ErrorOr", "ProblemDetails", "pipeline behaviour".
license: MIT
---

# .NET Clean Architecture + CQRS Reference

Deep-dive reference for the .NET 8 backend stack this user works in. Load
this when the user is writing, reviewing, or refactoring C# code in this
style. The agent prompts already cover the surface; this skill fills in
the patterns.

## Project layout

Single solution, four projects (plus tests):

```
src/
  Domain/                         # Pure C#, no dependencies.
    Common/                       # Result, Error, ValueObject, Entity base.
    Orders/                       # Feature folder.
      Order.cs                    # Aggregate root.
      OrderId.cs                  # Strongly-typed id.
      Events/OrderPlaced.cs       # Domain event.
      Specifications/             # Optional.
  Application/                    # Depends on Domain.
    Common/
      Abstractions/               # IUnitOfWork, IDateTime, ICurrentUser.
      Behaviors/                  # ValidationBehavior, LoggingBehavior, UnitOfWorkBehavior.
      Exceptions/                 # NotFoundException, ConflictException, etc.
      Mapping/                    # Mapster or AutoMapper profiles.
      Models/                     # PagedResult, PageRequest.
    Orders/                       # Feature folder.
      Commands/PlaceOrder/
        PlaceOrderCommand.cs
        PlaceOrderCommandHandler.cs
        PlaceOrderCommandValidator.cs
      Queries/GetOrderById/
        GetOrderByIdQuery.cs
        GetOrderByIdQueryHandler.cs
  Infrastructure/                 # Depends on Application + EF Core.
    Persistence/
      AppDbContext.cs             # One DbContext per bounded context. Not one mega context.
      Interceptors/               # AuditableEntitySaveChangesInterceptor, etc.
      Repositories/               # Only when there's a real reason.
      Configurations/             # IEntityTypeConfiguration per aggregate.
      Migrations/                 # Generated. Don't hand-edit applied ones.
    Services/                     # DateTime, EmailSender, external clients.
    DependencyInjection.cs        # AddInfrastructure(IServiceCollection).
  Api/                            # Depends on Application.
    Controllers/                  # OR Endpoints/ for minimal APIs.
    Middleware/                   # ExceptionHandlingMiddleware.
    Filters/                      # ValidationFilter, AuthorisationFilter.
    OpenApi/                      # Swagger configuration.
    Program.cs                    # Composition root.
    appsettings.json
    appsettings.Development.json
tests/
  Domain.Tests/                   # Pure unit tests.
  Application.Tests/              # Handler tests with mocked dependencies.
  Api.Tests/                      # WebApplicationFactory + Testcontainers DB.
  Architecture.Tests/             # NetArchTest rules. The four layers must not violate.
```

## The four-layer rule

**Domain** knows nothing about anything else. No `Microsoft.EntityFrameworkCore`,
no `MediatR`, no `Swashbuckle`. Pure C#.

**Application** depends on Domain and abstractions. It writes the
MediatR handlers, validators, and behaviour pipeline. It does NOT
configure EF Core or talk to a database.

**Infrastructure** depends on Application and Domain. It implements the
abstractions (`IUnitOfWork`, `IEmailSender`) and configures EF Core,
external services, and 3rd-party SDKs.

**Api** depends on Application. It's the composition root. It maps
requests to commands, calls `ISender`, and shapes responses. It does
NOT contain business logic.

Architecture tests (NetArchTest) enforce this. Violations fail the
build.

## CQRS via MediatR

### Command

```csharp
public sealed record PlaceOrderCommand(
    Guid CustomerId,
    IReadOnlyList<OrderLineDto> Lines) : IRequest<Result<Guid>>;

public sealed class PlaceOrderCommandHandler(
    IOrderRepository orders,
    IUnitOfWork unitOfWork,
    IDateTime clock) : IRequestHandler<PlaceOrderCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        PlaceOrderCommand request, CancellationToken ct)
    {
        var order = Order.Place(request.CustomerId, request.Lines, clock.UtcNow);
        await orders.AddAsync(order, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return order.Id.Value;
    }
}
```

### Query

```csharp
public sealed record GetOrderByIdQuery(Guid Id) : IRequest<Result<OrderDto>>;

public sealed class GetOrderByIdQueryHandler(
    IAppDbContext db) : IRequestHandler<GetOrderByIdQuery, Result<OrderDto>>
{
    public async Task<Result<OrderDto>> Handle(
        GetOrderByIdQuery request, CancellationToken ct)
    {
        var order = await db.Orders
            .AsNoTracking()
            .Where(o => o.Id == new OrderId(request.Id))
            .ProjectToDto()
            .FirstOrDefaultAsync(ct);

        return order is null
            ? Result.Failure<OrderDto>(OrderErrors.NotFound)
            : Result.Success(order);
    }
}
```

### Validator

```csharp
public sealed class PlaceOrderCommandValidator : AbstractValidator<PlaceOrderCommand>
{
    public PlaceOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Lines).NotEmpty();
        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.Sku).NotEmpty();
            line.RuleFor(l => l.Quantity).GreaterThan(0);
        });
    }
}
```

### Pipeline behaviour

```csharp
public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var context = new ValidationContext<TRequest>(request);
        var failures = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, ct)));

        var errors = failures
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToArray();

        if (errors.Length > 0)
            throw new ValidationException(errors);

        return await next(ct);
    }
}
```

### Result / ErrorOr

Pick one for the project and stay consistent. Don't mix.

- `Result<T>` from `CSharpFunctionalExtensions` — `IsSuccess`, `IsFailure`,
  `Error`.
- `ErrorOr<T>` from `ErrorOr` — `IsError`, `Errors`, factory methods
  `Error.Validation(...)`, `Error.NotFound(...)`.

Wire the global exception middleware to translate unhandled exceptions
to `ProblemDetails` with stable error codes.

## EF Core

### DbContext

```csharp
public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}
```

One DbContext per bounded context. Multiple DbContexts in one app are
fine (and encouraged) for module boundaries.

### Configuration

```csharp
public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasConversion(id => id.Value, v => new OrderId(v));
        builder.OwnsMany(o => o.Lines, line =>
        {
            line.WithOwner().HasForeignKey("OrderId");
            line.Property<Guid>("Id");
            line.HasKey("Id");
        });
        builder.Ignore(o => o.EventsRecord);
    }
}
```

OwnsMany for value-object collections. No public setters. No anemic
entities.

### Migrations

- One migration per logical change. Don't bundle unrelated schema changes.
- Never edit a migration that's already applied to a shared environment.
- Use `dotnet ef migrations script` to generate a SQL script for the
  DBA in production.
- Keep migrations deterministic. Random data in `Up()` is a bug.

### Query patterns

```csharp
// AsNoTracking for read-only queries. Always.
var orders = await db.Orders
    .AsNoTracking()
    .Where(o => o.CustomerId == customerId)
    .OrderByDescending(o => o.PlacedAt)
    .ToListAsync(ct);

// Don't load the whole aggregate if you only need a projection.
var orderTotals = await db.Orders
    .AsNoTracking()
    .Where(o => o.CustomerId == customerId)
    .Select(o => new OrderTotalDto(o.Id, o.Total))
    .ToListAsync(ct);

// Pagination
var page = await db.Orders
    .AsNoTracking()
    .Where(o => o.CustomerId == customerId)
    .OrderBy(o => o.PlacedAt)
    .Skip((request.Page - 1) * request.PageSize)
    .Take(request.PageSize)
    .ToListAsync(ct);
```

## Testing

### Unit tests (Application)

```csharp
public sealed class PlaceOrderCommandHandlerTests
{
    private readonly IOrderRepository _orders = Substitute.For<IOrderRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IDateTime _clock = Substitute.For<IDateTime>();
    private readonly PlaceOrderCommandHandler _sut;

    public PlaceOrderCommandHandlerTests()
    {
        _clock.UtcNow.Returns(new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc));
        _sut = new PlaceOrderCommandHandler(_orders, _unitOfWork, _clock);
    }

    [Fact]
    public async Task Handle_WithEmptyLines_ReturnsFailure()
    {
        var result = await _sut.Handle(
            new PlaceOrderCommand(Guid.NewGuid(), Array.Empty<OrderLineDto>()),
            CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        await _orders.DidNotReceive().AddAsync(Arg.Any<Order>(), Arg.Any<CancellationToken>());
    }
}
```

### Integration tests (Api)

```csharp
public sealed class OrdersApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    public OrdersApiTests(ApiFactory factory) => _factory = factory;

    [Fact]
    public async Task POST_Orders_CreatesOrderAndReturns201()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/orders", new { customerId = Guid.NewGuid() });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }
}
```

Use `WebApplicationFactory<TEntryPoint>` + Testcontainers for a real
SQL Server / Postgres instance. Don't use `InMemory` provider for
testing EF Core query behaviour — it diverges from real databases.

## Things that bite

- **Async void.** Never. Async Task only.
- **.Result / .Wait().** Deadlocks in tests, throughput bugs in
  production. `await` everywhere.
- **Tracking for reads.** Disable tracking on read-only queries.
- **Injecting DbContext into a singleton.** DbContext is scoped.
- **IQueryable in an interface.** The provider-specific bits leak out.
- **Auto-include mania.** Don't set `AutoInclude` for heavy
  collections. Make the consumer ask.
- **Missing indexes.** Run `dotnet ef dbcontext info` and check
  generated SQL. Add indexes that match query patterns.
- **Catching Exception broadly.** Catch the specific type, log context,
  re-throw or map to a Result.

## References

- `.NET 8` documentation: `https://learn.microsoft.com/en-us/dotnet/`
- `EF Core` documentation: `https://learn.microsoft.com/en-us/ef/core/`
- `MediatR` documentation: `https://github.com/LibermanAminelli/MediatR`
- `FluentValidation` documentation: `https://docs.fluentvalidation.net/`
- `xUnit` documentation: `https://xunit.net/`
- `Testcontainers for .NET`: `https://dotnet.testcontainers.org/`
