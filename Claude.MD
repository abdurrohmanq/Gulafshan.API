# CLAUDE.md — Gulafshon.Identity Development Rules

## Core Principles (Non-negotiable)

### SOLID
- **S** — Every class has ONE reason to change. One responsibility, one job.
- **O** — Open for extension, closed for modification. Use abstractions, not concrete classes.
- **L** — Implementations must be substitutable for their abstractions without breaking behavior.
- **I** — Small, focused interfaces. Never force a class to implement methods it doesn't need.
- **D** — Depend on abstractions, never on concretions. Infrastructure implements, Domain defines.

### DRY
- Zero tolerance for duplicated logic. Extract to shared kernel or base class.
- Same validation logic must exist in exactly ONE place (FluentValidation validators).
- Reuse `Result<T>` everywhere. Never throw exceptions for business logic failures.

### KISS
- If a method needs a comment to explain what it does, rename it or split it.
- No clever one-liners that obscure intent. Readability > brevity.
- Prefer explicit over implicit. No magic strings anywhere.

### YAGNI
- Do not build what is not needed today. No speculative abstractions.
- No `IUserServiceV2` "just in case". Refactor when the need arises.
- No unused parameters, unused properties, unused using statements.

---

## Architecture Rules

### Layer Dependency Direction (STRICT)
```
API → Application → Domain ← Infrastructure
```
- Domain knows NOTHING about Application, Infrastructure, or API.
- Application knows Domain only. Never references Infrastructure directly.
- Infrastructure implements interfaces defined in Application or Domain.
- API references Application (dispatches commands/queries via MediatR). Never calls Infrastructure directly.

### Vertical Slice Rules
- Each feature lives in its own folder: `Features/{Feature}/Commands/{Action}/` or `Features/{Feature}/Queries/{Action}/`
- Each slice contains: Command/Query record, Handler, Validator, Response record — all in one folder.
- Handlers are `internal sealed class`. Never public.
- Commands and Queries are `sealed record`. Immutable by design.

### Query Model Rules (STRICT)
- List queries **must** use `FilteringRequest` (from `Gulafshan.Paging`) as the base record — never define custom `Search`, `PageNumber`, `PageSize` properties.
- List queries **must** return `ErrorOr<PagedList<TModel>>` — never `PagedResult<T>`, `IEnumerable<T>`, or raw lists.
- List query handlers **must** use `ToPagedListAsync<TEntity, TModel>(request, projection)` — never manual `Skip`/`Take`/`CountAsync`.
- Query read models (`*Model`) live in `Features/{Feature}/Queries/Models/` — one file per entity.
- Query read models are `sealed record` with `init`-only properties — never `private set`, never `set`.
- GetById queries return `ErrorOr<TModel>` (the same model from `Models/` folder).
- Endpoints bind list queries with `[AsParameters]` — never map individual query string params manually.

### CQRS Rules
- Commands: mutate state, return `Result` or `Result<T>`. Never return raw data.
- Queries: read-only, return `Result<T>`. Never mutate state.
- Use MediatR for all dispatch. Controllers/Endpoints only call `_mediator.Send(...)`.

### Command Return Type Rules (STRICT)
- **Create** commands → `ErrorOr<Guid>` — return only the created entity's Id.
- **Update** commands → `ErrorOr<Updated>` — return `Result.Updated` on success.
- **Delete** commands → `ErrorOr<Deleted>` — return `Result.Deleted` on success.
- Never return full response objects (e.g. `CustomerResponse`) from Create/Update/Delete handlers.
- Full response objects belong only to Query handlers.

---

## Report Architecture (STRICT)

Reports (dashboards, analytics, aggregated read-models) are **separate from CQRS**. They do NOT
use MediatR commands/queries or `*QueryHandler`. They are read-optimized, aggregation-heavy, and
meant to grow — keep them isolated so they never pollute the feature slices.

### Layout
```
Application/Reports/{ReportName}/
  {ReportName}Period.cs          // (optional) period/param enums for the report
  I{ReportName}.cs               // report contract: Task<{ReportName}Model> GenerateAsync(...)
  {ReportName}Models.cs          // read-models (sealed record, init-only) — one cohesive file
Infrastructure/Reports/
  {ReportName}.cs                // implementation: optimized EF/SQL aggregation
API/Endpoints/Reports/
  {ReportName}Endpoint.cs        // GET /api/v1/reports/{name}; injects I{ReportName} directly
```

### Rules
- **Contract in Application, implementation in Infrastructure.** Application defines `I{ReportName}`
  + models; Infrastructure implements with EF aggregation (and raw SQL when it is measurably faster).
- **No MediatR.** The endpoint injects the report interface directly (it is an Application abstraction,
  so the layer direction holds). This is the one deliberate exception to "endpoints only call mediator".
- **Read-only, `AsNoTracking()`, projection-only.** Never load tracked entities; never mutate. Report
  models are denormalized read-models (`sealed record`, `init`-only), independent from domain entities.
- **Performance first.** Prefer a single aggregate query per block; compute current + previous period
  in ONE query with conditional sums (for trends); group/bucket time series in the DB, fill empty
  buckets in memory. Minimise round-trips.
- **Authorization at the endpoint** (`RequireRole`), not in the report implementation.
- **Indexes:** add an index ONLY when it is meaningful and measurably helps a report query. Do not add
  speculative indexes — index bloat hurts writes. Reuse existing FK/column indexes first.
- **Extensible:** add new metrics by extending the report model + implementation; never bolt report
  logic onto feature handlers.

Reference implementation: `Reports/Dashboard` (`IDashboardReport` → `DashboardReport`,
`GET /api/v1/reports/dashboard?period=`).

---

## Localization (STRICT)

Localizable entities implement `ILocalizableEntity` (Domain.Entities.Commons): `Name` (uz, required),
`NameRu` (required), `NameEn?`, `NameKa?`. Base class: `LocalizableAuditableEntity`.

- **`GetLocalizedName(this ILocalizableEntity, string? language)`** lives in
  `Domain/Entities/Commons/LocalizableEntityExtensions.cs` — it picks the name for the language code,
  falling back to `Name` (uz) when the localized value is empty. It is placed in Domain (next to the
  interface) because `Gulafshan.Core` must not depend on Domain.
- **Language source:** the current request language comes from the `Accept-Language` header, normalized
  by `AppLanguages.Normalize(...)` (Gulafshan.Core) to one of `uz|ru|en|ka` (default `uz`). It is
  exposed via `IWorkContext.Language`.
- **Supported codes + default:** `Gulafshan.Core.Constants.AppLanguages`.
- **Usage:** never read `NameRu`/`NameEn` directly in read-models — fetch the entity (or its name
  fields) and call `GetLocalizedName(workContext.Language)`. In EF projections, materialize first
  (small sets) then localize in memory, since `GetLocalizedName` cannot be translated to SQL.
- Frontend must send `Accept-Language` reflecting the selected UI language.

---

## Code Style Rules

### Naming
- Interfaces: `IEmailService`, `IJwtTokenGenerator` — always `I` prefix.
- Handlers: `LoginCommandHandler`, `RegisterCommandHandler` — always `{Action}{Type}Handler`.
- Validators: `LoginCommandValidator` — always `{Command}Validator`.
- Errors: `DomainErrors.User.NotFound` — always static readonly, never hardcoded strings.
- Private fields: `_camelCase` with underscore prefix.
- No abbreviations. `usr` → `user`, `req` → `request`, `res` → `response`.

### Methods
- Max 20 lines per method. If longer, extract.
- Max 3 parameters. If more, use a record/object.
- Guard clauses at top (fail fast). No deeply nested if-else.
- Always use `cancellationToken` in async methods.

### Classes
- `sealed` by default unless designed for inheritance.
- `internal` by default unless it must cross assembly boundaries.
- No static mutable state. No singletons with mutable state.
- Constructor injection only. Never `new` a dependency inside a class.

### Records
- All Commands, Queries, Responses, DTOs, Errors, ValueObjects → `sealed record`.
- Immutable by default. No `set` properties on domain objects — only `private set` or `init`.

---

## Security Rules
- Never log passwords, tokens, or PII.
- Never return stack traces to clients. Use ProblemDetails RFC 7807.
- Always hash passwords via ASP.NET Core Identity (never custom hashing).
- JWT secrets must come from configuration, never hardcoded.
- Refresh tokens must be hashed before storing in DB.
- Rate limiting on all auth endpoints (login, register, forgot-password).
- Use `CancellationToken` everywhere to prevent resource leaks.

---

## Error Handling Rules
- Business logic failures → `Result.Failure(DomainErrors.X.Y)`. Never throw.
- Infrastructure failures (DB down, external service) → let exceptions propagate to middleware.
- One global `ExceptionHandlingMiddleware` converts unhandled exceptions to ProblemDetails.
- `ValidationBehavior` (MediatR pipeline) converts FluentValidation errors to `Result.Failure`.
- Never use `try-catch` inside handlers for business logic. Only in infrastructure for external calls.

---

## Performance Rules
- Always use `AsNoTracking()` for read-only queries.
- Index all FK columns and frequently filtered columns.
- Use `IAsyncEnumerable` for streaming large datasets.
- Cache JWT signing key — don't re-parse on every request.
- Use `ConfigureAwait(false)` in library/infrastructure code.

### Delete Command Handler Rules (STRICT)
- **Never** load a full entity just to soft-delete it — `FirstOrDefault` + `entity.IsDeleted = true` + `SaveChanges` wastes all entity columns and goes through the EF change tracker unnecessarily.
- **Always** use `ExecuteUpdateAsync` for soft deletes — generates a direct `UPDATE ... SET "IsDeleted" = true WHERE ...` bypassing change tracking entirely.

**Pattern 1 — No guard checks, no ownership check (1 round trip):**
Use the rows-affected return value for existence — no separate `AnyAsync` needed.
```csharp
var affected = await db.Entities
    .Where(e => e.Id == request.Id)
    .ExecuteUpdateAsync(calls => calls.SetProperty(e => e.IsDeleted, true), ct);
return affected == 0 ? DomainErrors.Entity.NotFound : Result.Deleted;
```

**Pattern 2 — Guard checks needed (2 round trips):**
Project all guards in one `Select` + `FirstOrDefaultAsync`, then `ExecuteUpdateAsync`.
```csharp
var checks = await db.Categories
    .Where(c => c.Id == request.Id)
    .Select(c => new {
        HasChildren = db.Categories.Any(x => x.ParentId == c.Id),
        HasProducts = db.Products.Any(p => p.CategoryId == c.Id)
    })
    .FirstOrDefaultAsync(ct);
if (checks is null) return DomainErrors.Category.NotFound;
if (checks.HasChildren) return DomainErrors.Category.HasChildren;
await db.Categories.Where(c => c.Id == request.Id).ExecuteUpdateAsync(..., ct);
```

**Pattern 3 — Ownership check needs an entity property (2 round trips):**
Project only the required property — never load the full entity.
```csharp
var ownerId = await db.Products
    .Where(p => p.Id == request.Id)
    .Select(p => (Guid?)p.StoreId)
    .FirstOrDefaultAsync(ct);
if (ownerId is null) return DomainErrors.Product.NotFound;
if (!workContext.IsAdmin && workContext.StoreId != ownerId.Value) return DomainErrors.Product.Forbidden;
await db.Products.Where(p => p.Id == request.Id).ExecuteUpdateAsync(..., ct);
```

**EXCEPTION — entities synced to an external read-model (Elasticsearch):**
`Product` raises domain events that the outbox interceptor turns into outbox rows during
`SaveChanges`. `ExecuteUpdateAsync` bypasses the change tracker, so no entity is tracked and
no domain event fires — the outbox row would never be written. For such entities, soft-delete
through a **tracked entity + domain method** so the outbox write is atomic in the same transaction:
```csharp
var product = await db.Products.FirstOrDefaultAsync(p => p.Id == request.Id, ct);
if (product is null) return DomainErrors.Product.NotFound;
if (!workContext.IsAdmin && workContext.StoreId != product.StoreId) return DomainErrors.Product.Forbidden;
product.MarkDeleted();          // sets IsDeleted + raises ProductIndexRemovalRequested
await db.SaveChangesAsync(ct);  // entity update + outbox insert, one transaction
```
This applies **only** to ES-synced entities (currently `Product`). Category, Store, Customer,
Seller are not indexed → they keep the `ExecuteUpdateAsync` patterns above.

---

## Testing Rules
- Unit test: Domain entities and Application handlers (no DB, mock everything).
- Integration test: Infrastructure + DB with Testcontainers (PostgreSQL).
- Architecture test: NetArchTest validates layer boundaries don't break.
- Naming: `MethodName_StateUnderTest_ExpectedBehavior`.
- Each test: Arrange / Act / Assert — always these three sections, always in order.

---

## What Claude Must NEVER Do
- Never put business logic in Controllers or Endpoints.
- Never put database queries in Domain layer.
- Never reference `Microsoft.EntityFrameworkCore` in Domain or Application projects.
- Never use `dynamic` or `object` type for return values.
- Never suppress nullable warnings with `!` without a comment explaining why.
- Never commit connection strings or secrets (use `appsettings.Development.json` + user-secrets).
- Never return `null` from a method that returns `Result<T>` — always return `Result.Failure(...)`.