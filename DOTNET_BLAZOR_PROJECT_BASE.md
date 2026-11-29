# .NET Blazor Project Base Guide

A reusable engineering baseline for ASP.NET Core, Blazor Web App, EF Core, SQL Server, and Radzen applications.

This guide is based on the Novera ecommerce solution, but it is intentionally project-neutral. Replace `<ProjectName>`, `<SolutionName>`, and other placeholders before using it in a new repository.

---

## 1. How to use this guide

1. Copy this file into the new repository root.
2. Rename it to `PROJECT_BASE.md` or keep the current name.
3. Replace placeholders with the new project name and stack.
4. Add project-specific rules, protected files, and business modules.
5. Give this file to any coding assistant before implementation.
6. Keep a separate `PROJECT_PROGRESS.md` for live work status.

When asking an AI assistant to work on a project, use this instruction:

> Follow `DOTNET_BLAZOR_PROJECT_BASE.md`. Inspect the existing project before editing. Preserve the current structure and unrelated code. Return complete, paste-ready code. Do not expose secrets, modify protected files, or run destructive commands without explicit approval. Build and verify the affected flow after changes.

---

## 2. Reference stack

Use a consistent, supported stack across all projects in the solution.

| Area | Baseline |
|---|---|
| Runtime | .NET 10 or the current supported LTS/STS release |
| Web | ASP.NET Core Blazor Web App |
| Rendering | Static SSR by default; Interactive Server only where required |
| ORM | EF Core |
| Database | SQL Server |
| UI components | Radzen.Blazor |
| Styling | Plain CSS with design tokens; avoid unnecessary CSS frameworks |
| Architecture | Common, Domain, DataAccess, Web |
| Dependency direction | Domain ← Common ← DataAccess ← Web |
| API style | Async methods, DTO boundaries, manager interfaces |
| Authentication | Cookie authentication or ASP.NET Core Identity |
| Session | ASP.NET Core distributed session |
| Configuration | `appsettings.json` plus user-secrets/environment variables |
| Logging | Built-in `ILogger<T>` with structured logs |

For a new project, use current supported package versions. Do not copy an old vulnerable version simply because it appears in an older project.

---

## 3. Non-negotiable architecture rules

1. `Domain` must not reference EF Core, ASP.NET Core, Radzen, or DataAccess.
2. `Common` may reference `Domain`, but not Web or DataAccess.
3. `DataAccess` owns EF Core, repositories/managers, queries, migrations, seeding, and the `DbContext`.
4. `Web` references Common, Domain, and DataAccess.
5. Web pages should call application services or managers, not contain business logic.
6. Business rules belong in Domain or DataAccess managers, not in Razor markup.
7. EF entities must not leak into public HTTP APIs. Use DTOs at API boundaries.
8. Keep dependencies one-way. Never create a project-reference cycle.
9. Prefer editing existing files over creating parallel implementations.
10. Do not mix authentication, payment, cart, checkout, and admin logic into one service.

---

## 4. Recommended solution structure

```text
<SolutionName>.slnx
├── <ProjectName>.Common
│   ├── Configuration
│   ├── Security
│   ├── Utilities
│   └── Variants
├── <ProjectName>.Domain
│   ├── Entities
│   ├── Dtos
│   ├── Enums
│   └── Rules
├── <ProjectName>.DataAccess
│   ├── DependencyInjection
│   ├── Design
│   ├── Interfaces
│   ├── Managers
│   ├── Migrations
│   ├── Queries
│   ├── Seeding
│   └── AppDbContext.cs
└── <ProjectName>.Web
    ├── Components
    │   ├── Layout
    │   └── Pages
    ├── Endpoints
    ├── Services
    ├── wwwroot
    ├── Program.cs
    └── appsettings.json
```

Optional test projects:

```text
tests/
├── <ProjectName>.Domain.Tests
├── <ProjectName>.DataAccess.IntegrationTests
└── <ProjectName>.Web.Tests
```

---

## 5. Project setup commands

Run these from the repository root and replace the placeholders.

```bash
dotnet new sln --name <SolutionName>
dotnet new classlib --name <ProjectName>.Domain
dotnet new classlib --name <ProjectName>.Common
dotnet new classlib --name <ProjectName>.DataAccess
dotnet new web --name <ProjectName>.Web

dotnet sln <SolutionName>.slnx add <ProjectName>.Domain
dotnet sln <SolutionName>.slnx add <ProjectName>.Common
dotnet sln <SolutionName>.slnx add <ProjectName>.DataAccess
dotnet sln <SolutionName>.slnx add <ProjectName>.Web

dotnet add <ProjectName>.Common reference <ProjectName>.Domain
dotnet add <ProjectName>.DataAccess reference <ProjectName>.Domain
dotnet add <ProjectName>.DataAccess reference <ProjectName>.Common
dotnet add <ProjectName>.Web reference <ProjectName>.Domain
dotnet add <ProjectName>.Web reference <ProjectName>.Common
dotnet add <ProjectName>.Web reference <ProjectName>.DataAccess
```

All class libraries should enable:

```xml
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <ImplicitUsings>enable</ImplicitUsings>
  <Nullable>enable</Nullable>
</PropertyGroup>
```

---

## 6. Naming conventions

| Item | Convention | Example |
|---|---|---|
| Project | `<ProjectName>.<Layer>` | `Novera.DataAccess` |
| Namespace | Match project and folder | `Novera.DataAccess.Managers` |
| Class | PascalCase singular noun | `OrderManager` |
| Interface | `I` + PascalCase | `IOrderManager` |
| Method | PascalCase verb phrase | `PlaceOrderAsync` |
| Async method | `Async` suffix | `GetCustomerAsync` |
| Property | PascalCase | `StockQuantity` |
| Private field | `_camelCase` | `_dbContext` |
| Local variable | `camelCase` | `orderNumber` |
| Parameter | `camelCase` | `customerId` |
| Constant | PascalCase | `DefaultPageSize` |
| DTO | Singular purpose | `CheckoutForm` |
| Record | Immutable value object | `CartLine` |
| Razor page | Feature-based name | `ProductDetail.razor` |
| Route | Lowercase/kebab-case | `/product-details` |
| Form name | Unique kebab-case | `customer-login` |
| DbSet | Plural | `Orders`, `Products` |
| Migration | Verb + change | `AddOrderStatusIndex` |

Small, closely related entities may share a file. Split them when the file becomes difficult to navigate.

---

## 7. Domain layer

### Responsibilities

- Entities
- Enums
- DTOs
- Domain validation
- Status-transition rules
- Pure calculations that do not require database access

### Rules

- No EF Core attributes or `DbContext` references.
- No HTTP, cookie, session, or UI concerns.
- Initialize string properties with `""`.
- Initialize collections with `new()` or collection expressions.
- Use nullable reference types correctly.
- Keep money as `decimal`.
- Use UTC for persisted timestamps unless local time is explicitly required.

### Entity template

```csharp
namespace <ProjectName>.Domain.Entities;

public class SampleEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Slug { get; set; } = "";
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### DTO templates

```csharp
namespace <ProjectName>.Domain.Dtos;

public sealed record CartLine(int ItemId, int Quantity);

public class SampleForm
{
    public string Name { get; set; } = "";
    public string? Note { get; set; }

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            return "Name is required.";

        return null;
    }
}
```

### Enum template

```csharp
namespace <ProjectName>.Domain.Enums;

public enum SampleStatus
{
    Pending,
    Active,
    Completed,
    Cancelled
}
```

### Status-flow template

```csharp
namespace <ProjectName>.Domain.Rules;

public static class SampleStatusFlow
{
    public static readonly SampleStatus[] Steps =
    [
        SampleStatus.Pending,
        SampleStatus.Active,
        SampleStatus.Completed
    ];

    public static bool IsTerminal(SampleStatus status) =>
        status is SampleStatus.Completed or SampleStatus.Cancelled;

    public static int StepIndex(SampleStatus status) =>
        Array.IndexOf(Steps, status);
}
```

---

## 8. Common layer

### Responsibilities

- Strongly typed configuration options
- Cross-cutting utilities
- Password hashing or token helpers
- Formatting and normalization helpers
- Shared variant/option logic

### Rules

- Keep utilities static and focused.
- Do not turn Common into a dumping ground.
- Do not place business workflows here.
- Do not read configuration directly from `appsettings.json`; inject `IOptions<T>`.

### Options template

```csharp
namespace <ProjectName>.Common.Configuration;

public sealed class AppOptions
{
    public string Name { get; set; } = "";
    public string SupportEmail { get; set; } = "";
    public decimal DefaultFee { get; set; }
}
```

Register configuration in Web:

```csharp
builder.Services.Configure<AppOptions>(
    builder.Configuration.GetSection("App"));
```

### Password hashing guidance

For new authentication systems, prefer ASP.NET Core Identity or the framework password hasher.

If the project already uses a custom PBKDF2 implementation:

- Generate a random salt per password.
- Use a high iteration count.
- Use SHA-256 or a stronger approved hash.
- Compare hashes with a fixed-time comparison.
- Store algorithm, iteration count, salt, and hash together.
- Never store plaintext passwords.
- Never log passwords or password hashes.

---

## 9. DataAccess layer

### Responsibilities

- `AppDbContext`
- Manager interfaces
- Manager implementations
- Reusable EF queries
- Migrations
- Design-time factory
- Seeding
- Transactions and concurrency control

### Rules

- One manager per business area.
- Managers return Domain entities or DTOs.
- Use async EF methods.
- Use `AsNoTracking()` for read-only queries.
- Use projections when the full entity is not required.
- Avoid loading entire tables into memory.
- Use transactions for multi-step writes.
- Use conditional `ExecuteUpdateAsync` for atomic inventory/status changes.
- Never edit an already-applied migration; create a new migration.
- Never run destructive migrations against production without backup and approval.

### Interface template

```csharp
using <ProjectName>.Domain.Entities;

namespace <ProjectName>.DataAccess.Interfaces;

public interface ISampleManager
{
    Task<SampleEntity?> GetAsync(int id);
    Task<(SampleEntity? Item, string? Error)> CreateAsync(string name, decimal price);
}
```

### Manager template

```csharp
using Microsoft.EntityFrameworkCore;
using <ProjectName>.DataAccess.Interfaces;
using <ProjectName>.Domain.Entities;

namespace <ProjectName>.DataAccess.Managers;

public class SampleManager : ISampleManager
{
    private readonly AppDbContext _db;

    public SampleManager(AppDbContext db) => _db = db;

    public Task<SampleEntity?> GetAsync(int id) =>
        _db.SampleEntities
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

    public async Task<(SampleEntity? Item, string? Error)> CreateAsync(string name, decimal price)
    {
        name = name.Trim();

        if (string.IsNullOrWhiteSpace(name))
            return (null, "Name is required.");

        if (price < 0)
            return (null, "Price cannot be negative.");

        var normalized = name.ToLowerInvariant();

        if (await _db.SampleEntities.AnyAsync(x => x.Name.ToLower() == normalized))
            return (null, "An item with this name already exists.");

        var item = new SampleEntity
        {
            Name = name,
            Slug = normalized.Replace(' ', '-'),
            Price = price
        };

        _db.SampleEntities.Add(item);
        await _db.SaveChangesAsync();

        return (item, null);
    }
}
```

### DbContext template

```csharp
using Microsoft.EntityFrameworkCore;
using <ProjectName>.Domain.Entities;

namespace <ProjectName>.DataAccess;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<SampleEntity> SampleEntities => Set<SampleEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SampleEntity>(entity =>
        {
            entity.HasIndex(x => x.Slug).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(200);
            entity.Property(x => x.Slug).HasMaxLength(220);
            entity.Property(x => x.Price).HasPrecision(18, 2);
        });
    }
}
```

### Query extension template

```csharp
using Microsoft.EntityFrameworkCore;
using <ProjectName>.Domain.Entities;

namespace <ProjectName>.DataAccess.Queries;

public static class SampleQueryExtensions
{
    public static IQueryable<SampleEntity> IncludeDetails(this IQueryable<SampleEntity> query) =>
        query
            .Include(x => x.Category)
            .Include(x => x.Images);
}
```

### Dependency injection template

```csharp
using Microsoft.Extensions.DependencyInjection;
using <ProjectName>.DataAccess.Interfaces;
using <ProjectName>.DataAccess.Managers;

namespace <ProjectName>.DataAccess.DependencyInjection;

public static class DataDependencyInjection
{
    public static IServiceCollection AddDataAccessManagers(this IServiceCollection services)
    {
        services.AddScoped<ISampleManager, SampleManager>();
        return services;
    }
}
```

### Design-time factory

DataAccess should own EF tooling. Add `Microsoft.EntityFrameworkCore.Design` as a private asset and implement `IDesignTimeDbContextFactory<AppDbContext>`.

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace <ProjectName>.DataAccess.Design;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Default");

        if (string.IsNullOrWhiteSpace(connection))
            connection = "Server=(localdb)\\MSSQLLocalDB;Database=<ProjectName>Design;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connection)
            .Options;

        return new AppDbContext(options);
    }
}
```

### EF commands

```bash
dotnet ef migrations add <MigrationName> \
  --project "<ProjectName>.DataAccess" \
  --startup-project "<ProjectName>.DataAccess" \
  --context AppDbContext

dotnet ef database update \
  --project "<ProjectName>.DataAccess" \
  --startup-project "<ProjectName>.DataAccess" \
  --context AppDbContext

dotnet ef migrations script 0 <LastMigration> --idempotent --no-build \
  --project "<ProjectName>.DataAccess" \
  --startup-project "<ProjectName>.DataAccess" \
  --context AppDbContext
```

Do not redirect migration-script output into the source file until the command succeeds and the file is verified as non-empty.

---

## 10. Web layer

### Responsibilities

- Blazor pages and layouts
- HTTP endpoints
- Cookie authentication
- Session access
- Thin application-service facades
- View-model binding
- Navigation and UI feedback

### Rules

- Keep Razor pages thin.
- Put persistence and business rules behind managers.
- Use `Web/Services` as facades when Web-specific concerns are required.
- Do not duplicate manager logic in services.
- Use static SSR forms for authentication and simple POST workflows.
- Use Interactive Server only for genuinely interactive UI.
- Do not access `HttpContext.Session` from an active Blazor Server circuit. Use circuit state, a scoped state container, or an API endpoint instead.
- Use `EmptyLayout` for login/logout pages when the main layout would access cart/session state unnecessarily.

### Service facade template

```csharp
using <ProjectName>.DataAccess.Interfaces;
using <ProjectName>.Domain.Entities;

namespace <ProjectName>.Web.Services;

public class SampleService
{
    private readonly ISampleManager _manager;

    public SampleService(ISampleManager manager) => _manager = manager;

    public Task<SampleEntity?> GetAsync(int id) =>
        _manager.GetAsync(id);

    public Task<(SampleEntity? Item, string? Error)> CreateAsync(string name, decimal price) =>
        _manager.CreateAsync(name, price);
}
```

### Program.cs baseline

```csharp
using <ProjectName>.Common.Configuration;
using <ProjectName>.DataAccess;
using <ProjectName>.DataAccess.DependencyInjection;
using <ProjectName>.Web.Components;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddRadzenComponents();

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

builder.Services.Configure<AppOptions>(builder.Configuration.GetSection("App"));

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromDays(10);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddDataAccessManagers();
builder.Services.AddScoped<SampleService>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
        options.Cookie.Name = "<ProjectName>.auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseStaticFiles();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
```

Important middleware rule:

```text
UseSession → UseAuthentication → UseAuthorization → endpoint mapping
```

For production scale, replace `AddDistributedMemoryCache()` with a distributed cache such as Redis. Enforce HTTPS and secure cookies in production.

### Static SSR form page template

```razor
@page "/samples/create"
@inject SampleService Samples
@inject NavigationManager Nav
@using System.ComponentModel.DataAnnotations

<PageTitle>Create sample</PageTitle>

<h1>Create sample</h1>

@if (_error is not null)
{
    <div class="form-error">@_error</div>
}

<EditForm Model="Input" FormName="sample-create" OnValidSubmit="CreateAsync" method="post">
    <DataAnnotationsValidator />
    <ValidationSummary />

    <div class="field">
        <label for="name">Name</label>
        <InputText id="name" class="input" @bind-Value="Input.Name" />
    </div>

    <div class="field">
        <label for="price">Price</label>
        <InputNumber id="price" class="input" @bind-Value="Input.Price" />
    </div>

    <button class="btn btn-primary" type="submit">Create</button>
</EditForm>

@if (_created)
{
    <div class="form-success">Sample created successfully.</div>
}

@code {
    [SupplyParameterFromForm(FormName = "sample-create")]
    private SampleInput Input { get; set; } = default!;

    private string? _error;
    private bool _created;

    private sealed class SampleInput
    {
        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = "";

        [Range(0, 1000000, ErrorMessage = "Enter a valid price.")]
        public decimal Price { get; set; }
    }

    private async Task CreateAsync()
    {
        Input ??= new SampleInput();
        _error = null;
        _created = false;

        var (item, error) = await Samples.CreateAsync(Input.Name, Input.Price);

        if (item is null)
        {
            _error = error;
            return;
        }

        _created = true;
        Nav.NavigateTo($"/samples/{item.Id}", forceLoad: true);
    }
}
```

### Session-backed state template

Use session only during HTTP requests. The session feature must be configured by middleware before access.

```csharp
private ISession Session =>
    _http.HttpContext?.Session
    ?? throw new InvalidOperationException("Session is not available in this context.");
```

If the framework reports `Session has not been configured for this application or request`, verify:

1. `AddDistributedMemoryCache()` or another `IDistributedCache` is registered.
2. `AddSession()` is registered.
3. `UseSession()` appears before authentication and endpoint execution.
4. The running process is using the latest build.
5. The code is not executing inside an interactive Blazor circuit.

Do not hide a missing session configuration by silently returning an empty cart.

---

## 11. Business workflow patterns

### Expected business failures

Return a result tuple for expected failures:

```csharp
Task<(Order? Order, string? Error)> PlaceOrderAsync(...);
```

Use exceptions only for unexpected failures.

### Validation

Validate at both levels where appropriate:

- UI validation for immediate feedback.
- Manager/domain validation for correctness and security.
- Never trust client-side validation alone.

### Transactions

Use a transaction when an operation must succeed or fail as one unit:

```csharp
await using var transaction = await _db.Database.BeginTransactionAsync();

try
{
    // Write all related records.
    await _db.SaveChangesAsync();
    await transaction.CommitAsync();
}
catch (DbUpdateException)
{
    return (null, "The operation could not be completed. Please try again.");
}
```

### Atomic stock update

Do not use read-then-save for inventory under concurrency.

```csharp
var updated = await _db.ProductVariants
    .Where(v => v.Id == variantId && v.StockQuantity >= quantity)
    .ExecuteUpdateAsync(set => set.SetProperty(
        v => v.StockQuantity,
        v => v.StockQuantity - quantity));

if (updated != 1)
    return (null, "Stock changed. Please review the cart.");
```

### Idempotency

Payment callbacks, cancellations, webhooks, and retried jobs must be idempotent.

- Use a unique provider reference or idempotency key.
- Claim the operation atomically.
- Ignore duplicate completion.
- Record enough history to audit retries.

### Immutable snapshots

Orders should store snapshots of:

- Product name
- SKU
- Variant options
- Unit price
- Quantity
- Image URL

Later product edits must not rewrite historical orders.

### Status transitions

- Define allowed transitions in Domain.
- Reject invalid transitions in the manager.
- Append status history.
- Prevent reopening terminal states unless explicitly supported.
- Restock at most once after cancellation.

---

## 12. Dynamic product and variant pattern

For shops that sell clothing, electronics, accessories, and future categories, avoid hardcoded `Size` and `Color` columns.

Use this model:

```text
AttributeDefinition
    ↓
CategoryAttribute
    ↓
Product
    ├── ProductAttributeValue
    └── ProductVariant
            └── ProductVariantOption
```

Recommended entities:

- `AttributeDefinition`: reusable attribute such as Size, Color, Storage, RAM, Material, Warranty.
- `CategoryAttribute`: which attributes apply to a category and whether they create variants.
- `ProductAttributeValue`: non-variant product specifications.
- `ProductVariant`: sellable combination with SKU, price, and stock.
- `ProductVariantOption`: selected values for one variant.

Rules:

- Attribute keys must be stable and unique.
- A variant must have a unique option combination per product.
- A variant must have a unique SKU.
- Required variant options must be validated before add-to-cart.
- Cart lines should store `VariantId`, not free-text options.
- Order items should serialize the selected options as an immutable snapshot.

---

## 13. Security baseline

### Secrets

- Never commit SQL passwords, payment secrets, API keys, or tokens.
- Use user-secrets for local development.
- Use environment variables or a secret manager in production.
- Keep only safe placeholders in committed `appsettings.json`.
- Never print a connection string or password in logs, terminal output, or documentation.

### Authentication and authorization

- Hash passwords with a proven implementation.
- Use HttpOnly cookies.
- Use an appropriate SameSite policy.
- Enforce HTTPS in production.
- Use role-based authorization for admin areas.
- Deny access by default for protected pages.
- Validate return URLs to allow only local paths.
- Add rate limiting or lockout for repeated login attempts.

### Input and output

- Use EF parameters; never concatenate SQL.
- Keep antiforgery validation enabled for forms.
- Validate file type, size, and storage path for uploads.
- Rely on Razor encoding; avoid `MarkupString` for untrusted input.
- Validate enums, IDs, quantities, prices, and callback signatures at system boundaries.

### Payments and callbacks

- Verify provider, order, amount, currency, and reference.
- Do not trust client-supplied payment success.
- Make callback completion atomic and idempotent.
- Store raw payloads only when necessary and protect sensitive data.
- Never expose provider secrets to the browser.

### Logging

- Log errors with correlation/request information.
- Do not log passwords, full connection strings, card data, or tokens.
- Do not expose stack traces to end users in production.

---

## 14. UI and UX conventions

### General

- Use English UI strings unless the product requires another language.
- Write clear validation, empty, loading, error, and success messages.
- Use semantic HTML.
- Every input needs a label.
- Preserve visible keyboard focus.
- Support mobile, tablet, and desktop layouts.
- Avoid page-level horizontal overflow.
- Use responsive images with correct aspect ratios.
- Do not crop product images unnecessarily; use contain/lightbox when needed.

### Visual style

- Use CSS custom properties for colors, spacing, radius, shadow, and fonts.
- Prefer full-width cards and generous spacing for premium storefronts.
- Keep typography consistent: one body font and one display font.
- Use subtle borders and shadows rather than heavy effects.
- Maintain sufficient color contrast.
- Avoid excessive gradients, rounded pills, and animations.

Example design tokens:

```css
:root {
    --bg: #f6f3ec;
    --surface: #fffdf8;
    --ink: #17191c;
    --muted: #6b7280;
    --line: #e5e7eb;
    --brand: #173a2f;
    --danger: #b42318;
    --success: #177a4c;
    --radius: 16px;
    --shadow: 0 20px 45px -28px rgba(23, 25, 28, .45);
    --font-body: "Segoe UI", system-ui, sans-serif;
    --font-display: Georgia, serif;
}
```

### Radzen grids

For admin lists:

- Use `RadzenDataGrid`.
- Enable paging, sorting, and filtering where useful.
- Set a reasonable page size.
- Provide clear column titles.
- Provide `EmptyText`.
- Keep actions visible and labeled.
- Check mobile overflow.
- Do not load the entire database when server-side paging is appropriate.

---

## 15. Error handling and user feedback

- Show expected business errors next to the relevant form or section.
- Use one consistent error style.
- Do not show raw exception messages to end users.
- Log unexpected exceptions with context.
- Preserve user input after validation failure.
- Clear cart/session state only after successful order creation.
- Redirect after successful POST operations to avoid duplicate submissions.

---

## 16. Testing and verification checklist

### Build

```bash
dotnet build <SolutionName>.slnx --no-incremental
```

### Domain tests

- Validation rules
- Status transitions
- Price and quantity calculations
- Option formatting and normalization
- Idempotency rules

### DataAccess integration tests

- Manager success paths
- Duplicate/unique constraint behavior
- Transaction rollback
- Atomic stock decrement
- Concurrent stock safety
- Payment callback idempotency
- Cancellation restock idempotency

### Migration tests

- Forward migration on a clean database
- Forward migration on representative legacy data
- Rollback on a disposable database
- Forward/rollback/forward round trip
- Generated SQL script is non-empty and complete

### Browser tests

- Customer registration
- Customer login/logout
- Admin login/logout
- Storefront navigation
- Product details and dynamic variants
- Add/update/remove cart items
- Checkout
- Simulated payment callback
- Order confirmation
- Admin order status update
- Mobile, tablet, and desktop layouts
- Keyboard navigation and focus
- Console and network errors

Never run destructive tests against the existing application database. Use an isolated database with a distinct name.

---

## 17. Change-safety rules

Before editing:

1. Inspect the current file.
2. Check for uncommitted or unfamiliar changes.
3. Identify protected files.
4. Keep the change scoped to the request.
5. Prefer in-place updates over delete-and-reinsert.
6. Preserve existing routes, UI, and public behavior unless the task requires change.

Before database work:

1. Confirm the target database.
2. Back up production or shared data.
3. Get authorization.
4. Prefer a disposable copy for testing.
5. Never expose credentials during diagnostics.

Before committing:

1. Review the exact staged files.
2. Check for secrets and large binaries.
3. Run the build and relevant tests.
4. Follow the repository commit style.
5. Do not commit unless requested.

---

## 18. Definition of done

A task is complete only when:

- The requested behavior is implemented.
- Existing architecture and dependency rules are preserved.
- No unrelated refactor was introduced.
- No secrets were exposed.
- The solution builds with zero errors.
- Relevant manager/service tests pass.
- The affected UI flow is manually verified.
- Mobile/desktop regressions are checked when UI changed.
- Database changes have a new migration and verified script.
- `PROJECT_PROGRESS.md` is updated.
- Remaining risks or follow-up work are documented.

---

## 19. PROJECT_PROGRESS.md template

Keep a live progress file in every substantial project.

```markdown
# <ProjectName> Progress

## 1. Goal
- What is being built?
- Who is it for?
- What is explicitly out of scope?

## 2. Architecture
- Solution structure
- Dependency direction
- Main modules
- Protected files

## 3. Completed work
- [x] Item

## 4. Remaining work
- [ ] Item

## 5. Current phase
- Objective
- Files involved
- Expected result

## 6. Verification log
| Date | Check | Result |
|---|---|---|

## 7. Risks and blockers
| Risk | Mitigation |
|---|---|

## 8. Resume instructions
1. Read the progress file.
2. Check current source and runtime state.
3. Continue from the first unfinished item.
4. Build after structural changes.
5. Update progress immediately after verification.

## 9. Current handoff
- Last verified build
- Last verified runtime flow
- Database used for testing
- App running/stopped state
- Next action
```

---

## 20. AI collaboration rules

When using this guide with an AI coding assistant:

- Ask it to inspect before editing.
- Require complete methods/pages instead of isolated snippets when implementing a feature.
- Tell it to preserve the existing structure.
- Tell it not to rewrite loops, cursors, layouts, auth, middleware, or DI unless required.
- Require a build after code changes.
- Require runtime verification for UI changes.
- Tell it to update the progress file.
- Tell it never to expose secrets.
- Tell it to stop and ask before destructive or shared-system actions.
- Tell it to distinguish verified facts from hypotheses.

### Suggested project kickoff prompt

```text
Project: <ProjectName>
Stack: .NET 10, Blazor Web App, EF Core, SQL Server, Radzen
Architecture: Common, Domain, DataAccess, Web

Read DOTNET_BLAZOR_PROJECT_BASE.md and PROJECT_PROGRESS.md first.
Inspect the existing code before making changes.
Preserve current routes, UI, naming, and unrelated code.
Use complete paste-ready code.
Do not expose secrets.
Do not run destructive commands or modify shared databases without approval.
After implementation, build the solution, verify the affected flow, and update PROJECT_PROGRESS.md.
```

---

## 21. Quick start checklist for a new project

- [ ] Create Common, Domain, DataAccess, and Web projects.
- [ ] Configure one-way project references.
- [ ] Enable nullable reference types and implicit usings.
- [ ] Add EF Core to DataAccess only.
- [ ] Add Radzen to Web only.
- [ ] Create Domain entities, DTOs, and enums.
- [ ] Create `AppDbContext` with Fluent API configuration.
- [ ] Add a design-time DbContext factory.
- [ ] Create manager interfaces and implementations.
- [ ] Add DataAccess DI extension.
- [ ] Configure DbContext factory and scoped DbContext in Web.
- [ ] Configure options, authentication, session, and middleware order.
- [ ] Create thin Web service facades.
- [ ] Add static SSR forms with antiforgery protection.
- [ ] Add Radzen grids for admin lists.
- [ ] Add responsive CSS tokens and accessible components.
- [ ] Move secrets to user-secrets/environment variables.
- [ ] Create initial migration and verify it on an isolated database.
- [ ] Add tests and browser verification checklist.
- [ ] Create `PROJECT_PROGRESS.md`.
- [ ] Build the complete solution with zero errors.
