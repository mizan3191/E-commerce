# Ecommerce Project Progress

Last updated: 2026-11-29  
Project path: `E:\Our Products\Ecommerce\E-commerce`  
Old project analysis: [OLD_PROJECT_ANALYSIS.md](../../SchoolManagementInGit/SchoolManagement/OLD_PROJECT_ANALYSIS.md)

This file is the source of truth for completed work, current work, remaining work, verification, and resume instructions. Update it after every meaningful implementation or verification step.

## 1. Goal and agreed scope

Build a premium, responsive, general-purpose ecommerce shop that can sell fashion, electronics, and other product types without hardcoding every product to `Size + Color`.

Agreed scope:

- Complete storefront: home, catalog, search/filter, product details, cart, checkout, payment flow, order confirmation/history.
- Basic admin: dashboard, categories, products, dynamic variants, stock, and orders.
- Dynamic product attributes:
  - Dress/Fashion: Size + Color.
  - Electronics: Storage + Color + Warranty, or other category-specific options.
  - Any future category can define its own attributes.
- Follow the old project's .NET 10 Blazor Server + EF Core + SQL Server + Radzen foundation and UI/architecture conventions.
- Use the requested layered boundaries: Domain entities/DTOs, Common shared utilities, DataAccess interfaces/managers/DbContext, and the existing Web project for Blazor pages/routes/UI.
- Extend the existing ecommerce code; do not replace or discard it.
- Payment gateway-ready. Live gateway activation requires real credentials and production verification.
- English UI strings.
- Product imagery should use large, uncropped, natural-aspect presentation.

## 2. Current project state

### Existing stack

- ASP.NET Core Blazor Web App.
- Interactive Server rendering.
- .NET 10 (`net10.0`).
- EF Core 10 + SQL Server.
- Radzen.Blazor 12.1.5.
- Cookie authentication for customers/admin.
- Session-backed cart.
- Existing Novera visual identity.

### Implemented features

- Home, shop, search/filter, product detail, cart, checkout, payment, order detail/history.
- Customer login/register/logout and admin login/dashboard/products/categories/orders.
- COD, bKash, SSLCommerz, Nagad, and simulated payment paths.
- Dynamic attribute definitions and category attribute templates.
- Dynamic variant options and canonical option keys.
- Dynamic specification values.
- Category-driven admin product create/edit with cartesian variant generation.
- In-place variant updates; removed combinations are deactivated instead of deleted.
- Variant-aware price ranges, color swatches, stock, cart, checkout, and order snapshots.
- Admin attribute-definition and category-mapping management.
- Data-preserving EF migration with legacy Size/Color backfill.
- Demo fashion, electronics, and accessories catalog.
- Local product imagery and curated stock photography.
- Responsive premium storefront styling with natural-aspect product/gallery images.
- Transactional checkout with conditional atomic stock decrement.
- Atomic, idempotent cancellation restock tracked by `Orders.StockRestored`.
- Strict payment callback validation for provider, order, amount, currency, and gateway reference.
- Atomic payment completion that prevents duplicate callbacks and never reopens refunded payments.
- Simulated payment restricted to Simulated mode.
- Logout clears the session cart before signing out.
- Cancelled orders cannot be reopened.
- Shipped, out-for-delivery, and delivered orders cannot be cancelled.
- Core auth, checkout, order, and payment persistence is exposed through DataAccess manager interfaces.
- EF migrations and their model snapshot live in the DataAccess project.

### Current limitations and pending hardening

- Core service persistence is manager-based, but several existing Razor pages still query `AppDbContext` directly; those pages were preserved per the “Web ja ache thik ache” scope and can be migrated to managers later.

- The migrations are verified on an isolated database, but the existing `EcommerceDB` has not been migrated.
- Browser smoke tests passed at a 525 × 785 mobile viewport; desktop and tablet viewports still need verification.
- Live SSLCommerz/bKash/Nagad sandbox callbacks still require real credentials and provider verification.
- Hardcoded database/demo configuration should be moved to safe development configuration before production.
- Package vulnerability warnings remain.
- Development runtime logs show EF Core multiple-collection `Include` and MARS/savepoint warnings; query/transaction performance tuning remains pending.
- No automated test project yet.
- Some demo products intentionally reuse a category image where a second matching photo is not available.
- Renamed seed slugs may leave old demo rows in an existing database; review before reseeding.
- Refund processing for paid-order cancellations is not implemented; paid orders should be reviewed before cancellation.

### Git state

- Ecommerce repository was on `main` at the start of this work.
- `Ecommerce.Web/`, `Ecommerce.slnx`, and `vibe_images/` were untracked at the start of this work.
- Existing files are being extended in place.
- Recheck `git status` before any future destructive or staging operation.

## 3. Completed

### Discovery and architecture

- [x] Read and analyze the School Management project.
- [x] Verify its solution structure, UI system, layouts, routing, data layer, and reusable patterns.
- [x] Create `OLD_PROJECT_ANALYSIS.md`.
- [x] Inspect the existing ecommerce project without replacing it.
- [x] Verify current models, variant handling, cart, checkout, admin, and payment structure.
- [x] Confirm the existing ecommerce solution builds successfully.
- [x] Record baseline build warnings and risks.
- [x] Confirm scope, stack, dynamic-attribute approach, and extend-in-place strategy.

### Dynamic domain and migration

- [x] Add `AttributeDefinition`.
- [x] Add `CategoryAttribute`.
- [x] Add `ProductAttributeValue`.
- [x] Add `ProductVariantOption`.
- [x] Remove fixed `Size`, `Color`, and `ColorHex` from `ProductVariant`.
- [x] Add canonical `ProductVariant.OptionKey`.
- [x] Add `OrderItem.VariantOptionsJson` snapshots.
- [x] Configure EF relationships, cascade behavior, precision, and unique indexes.
- [x] Add `VariantOptionService` for canonical keys and JSON snapshots.
- [x] Add `IncludeCatalogDetails` query projection.
- [x] Create `20261129004845_DynamicProductAttributes` migration.
- [x] Backfill legacy variant options, option keys, fabric specifications, and order snapshots before dropping legacy columns.
- [x] Provide a reversible Down migration.
- [x] Generate `Ecommerce.DataAccess/Migrations/DynamicProductAttributes.sql` from `InitialCreate` to the dynamic migration.
- [x] Add `20261129010721_InventorySafety` with `Orders.StockRestored`.

### Checkout, inventory, and payments

- [x] Group duplicate cart lines and cap quantity at 20 per item.
- [x] Wrap stock validation/decrement and order creation in a database transaction.
- [x] Use conditional atomic stock updates to prevent overselling.
- [x] Make cancellation restock atomic and idempotent with `StockRestored`.
- [x] Make payment completion atomic and idempotent.
- [x] Restrict simulated payment completion to Simulated mode.
- [x] Validate SSLCommerz and bKash callback provider, order number, amount, BDT currency, and gateway reference.
- [x] Prevent failed callbacks from downgrading paid or refunded orders.
- [x] Prevent late callbacks from reopening refunded payments.
- [x] Clear the session cart on logout.

### Storefront and orders

- [x] Generalize product detail option rendering for color, size, storage, warranty, and future attributes.
- [x] Resolve selected variants from dynamic option values.
- [x] Show selected-variant price and stock.
- [x] Show active-variant price ranges on product cards.
- [x] Show dynamic color swatches on product cards.
- [x] Update related products and catalog queries.
- [x] Show dynamic option snapshots in cart, checkout, customer orders, and admin orders.
- [x] Generalize home/header/shop/footer copy beyond fashion.
- [x] Fix home hero/story image extensions.
- [x] Add real product imagery to category cards.
- [x] Replace forced product/gallery cropping with natural-aspect `object-fit: contain` presentation.
- [x] Sort catalog prices by minimum active-variant price rather than only `BasePrice`.

### Admin

- [x] Generalize admin product create/edit around category attribute mappings.
- [x] Support dynamic variant inputs and specification inputs.
- [x] Support color values with optional hex metadata.
- [x] Generate cartesian combinations with a 200-combination safety cap.
- [x] Validate option-key length and duplicate combinations.
- [x] Preserve existing variants and update them in place.
- [x] Deactivate removed variant combinations instead of deleting inventory rows.
- [x] Wrap product/variant/specification saves in a transaction.
- [x] Add `/admin/attributes` for reusable attribute definitions and category mappings.
- [x] Add Attributes navigation and page-title handling.
- [x] Use Radzen grids for admin lists.

### Assets and seed data

- [x] Copy usable `vibe_images` assets into `wwwroot/images`.
- [x] Fix copied fashion asset references from `.jpg` to `.png`.
- [x] Add curated Unsplash product photos for dress, headphones, smartwatch, and wallet.
- [x] Add curated Pexels photos for canvas tote, black midi dress, and graphite polo.
- [x] Visually inspect downloaded replacement photos.
- [x] Reject visibly branded replacement photos and keep them out of seeded products.
- [x] Align seeded product names, descriptions, colors, and image paths with accepted photos.
- [x] Seed fashion variants with Size + Color.
- [x] Seed electronics variants with Storage + Color + Warranty.
- [x] Seed accessories variants with Color.
- [x] Seed non-variant specifications for fabric, material, fit, care, model, connectivity, and power.

### Layered architecture

- [x] Add `Ecommerce.Common`, `Ecommerce.Domain`, and `Ecommerce.DataAccess` class libraries to `Ecommerce.slnx`.
- [x] Move all entities and enums into Domain.
- [x] Extract cross-layer DTOs and order-status lifecycle rules into Domain.
- [x] Move password hashing, configuration option models, and variant-option formatting into Common.
- [x] Move `AppDbContext`, query extensions, seeding, and all migrations into DataAccess.
- [x] Add DataAccess interfaces/managers for auth, checkout, orders, and payments.
- [x] Preserve claims/cookies/session/cart and payment HTTP gateway concerns in Web.
- [x] Update Web facades, dependency injection, Razor imports, endpoints, and migration metadata.
- [x] Keep migration IDs and schema mappings unchanged while relocating migration metadata.
- [x] Add a DataAccess design-time context factory and verify EF migration discovery.
- [x] Regenerate the complete SQL script from the DataAccess migration assembly.

### Verification

- [x] Restore successful solution build after dynamic model changes.
- [x] Restore successful solution build after storefront/asset changes.
- [x] Restore successful build after checkout/inventory hardening.
- [x] Restore successful build after payment callback/logout hardening.
- [x] Restore successful build after order-transition safeguards.

Latest full solution build result:

```text
Build succeeded
25 Warning(s)
0 Error(s)
```

Warnings currently consist of:

- 8 emitted package-audit warning occurrences representing 2 transitive `System.Security.Cryptography.Pkcs` 9.0.4 advisories, repeated across solution/project reporting.
- 2 unused `_message` fields in `Admin/Attributes.razor` and `Admin/Categories.razor`.
- 15 Blazor `[SupplyParameterFromForm]` initializer warnings.

## 4. In progress

- [ ] Apply the migrations to the existing development database after backup/authorization; the isolated verification database is complete.
- [ ] Optionally migrate the remaining direct `AppDbContext` Razor page queries to DataAccess managers.
- [ ] Complete desktop, tablet, and mobile browser checks in separate viewports.
- [ ] Complete keyboard/focus and remaining empty/loading/error/out-of-stock checks.
- [ ] Add automated checks for seeded image paths, variant resolution, stock, checkout, and restock.
- [ ] Move database/payment secrets to user-secrets or environment variables.
- [ ] Resolve package vulnerability warnings and remaining compiler warnings.
- [ ] Keep this progress file updated after each step.

## 5. Implemented architecture

### 5.1 Project organization

The solution now follows the requested Common/Domain/DataAccess/Web structure while preserving the existing Web project.

```text
Ecommerce.slnx
├── Ecommerce.Domain
│   ├── Entities
│   ├── Enums
│   ├── Dtos
│   └── OrderStatusFlow.cs
├── Ecommerce.Common
│   ├── Configuration
│   ├── Security
│   └── Variants
├── Ecommerce.DataAccess
│   ├── AppDbContext.cs
│   ├── Interfaces
│   ├── Managers
│   ├── DependencyInjection
│   ├── Design
│   ├── Migrations
│   ├── Queries
│   └── Seeding
└── Ecommerce.Web
    ├── Components/Pages
    ├── Components/Shared
    ├── Components/Layout
    ├── Endpoints
    ├── Services
    └── wwwroot
```

Dependency direction is one-way:

```text
Ecommerce.Domain          (no dependencies)
      ↑
Ecommerce.Common          (→ Domain)
      ↑
Ecommerce.DataAccess      (→ Common + Domain)
      ↑
Ecommerce.Web             (→ Common + Domain + DataAccess)
```

- `Domain` has no project or package references.
- `Common` references Domain for DTO/entity contracts.
- `DataAccess` references Common and Domain and owns the EF Core packages.
- `Web` references all three libraries and retains Blazor routes/UI, authentication claims/cookies, session cart, and gateway HTTP concerns.
- `IAuthManager`, `ICheckoutManager`, `IOrderManager`, and `IPaymentManager` expose core persistence through scoped implementations.
- Web service facades retain their public method shapes so existing pages continue to work.
- Existing Razor pages may still use `AppDbContext` directly; this is a documented limitation rather than a completed full-page migration.

### 5.2 Dynamic attribute model

| Entity | Responsibility |
|---|---|
| `AttributeDefinition` | Reusable attribute such as Size, Color, Storage, Warranty |
| `CategoryAttribute` | Assigns attributes to a category and controls variant/spec behavior |
| `ProductAttributeValue` | Non-variant product specifications |
| `ProductVariantOption` | One selected option value on a variant |
| `ProductVariant.OptionKey` | Canonical uniqueness key, e.g. `color=navy\|size=m` |
| `OrderItem.VariantOptionsJson` | Immutable option snapshot for cart/order/admin display |

### 5.3 Attribute behavior

Each category attribute supports:

- Display name and stable key.
- Input/display type: text, select, color, number, or boolean.
- Whether it creates variants.
- Whether it is required.
- Sort order.
- Active/inactive state through the definition.
- Admin-managed allowed values entered during product editing.

Examples:

| Category | Variant attributes | Product specifications |
|---|---|---|
| Dresses | Size, Color | Fabric, Fit, Care |
| Electronics | Storage, Color, Warranty | Model, Connectivity, Power |
| Accessories | Color | Material |

### 5.4 Variant generation and editing

Admin product editing:

1. Selects a category.
2. Loads that category's attribute template.
3. Accepts option values for variant-driving attributes.
4. Generates valid cartesian combinations with a safety cap.
5. Creates or updates variants in place with SKU, price, stock, and active state.
6. Deactivates combinations removed from the submitted option set.
7. Saves product, variants, options, and specifications in one transaction.

### 5.5 Pricing, stock, and orders

- Product cards and product pages display active variant price ranges when prices differ.
- Cart and checkout use the selected variant's price.
- Catalog price sorting uses minimum active-variant price.
- Order items store dynamic option snapshots.
- Checkout groups duplicate lines, validates stock, and atomically decrements stock inside the order transaction.
- Cancellation atomically claims the restock once and records `StockRestored`.
- Cancelled orders cannot be reopened; shipped, out-for-delivery, and delivered orders cannot be cancelled.
- Payment completion atomically claims Pending/Failed orders and records one completed gateway transaction.
- Callback validation requires the matching provider, order number, exact total, BDT currency, and gateway reference.

### 5.6 UI system

- Ivory/forest/gold palette and Fraunces/Manrope typography.
- Full-width responsive hero and category sections.
- Large product imagery with natural-aspect `contain` presentation.
- Premium cards, pills, badges, and subtle motion.
- Dynamic option controls:
  - Color swatches for color attributes.
  - Size boxes for size attributes.
  - Select/pill controls for storage, warranty, and other options.
- Radzen admin grids with filtering, sorting, and paging.
- English UI copy for fashion, electronics, accessories, and future categories.

## 6. Implementation phases

### Phase 0 — Discovery and documentation

- [x] Analyze old project.
- [x] Write old project analysis.
- [x] Inspect existing ecommerce project.
- [x] Baseline build.
- [x] Create this progress document.

### Phase 1 — Assets and baseline safety

- [x] Copy/map usable `vibe_images` into `wwwroot/images`.
- [x] Replace missing image references.
- [x] Add fashion/electronics/accessories demo images.
- [x] Verify accepted seeded image files exist.
- [ ] Run an automated check that every seeded image path resolves.
- [x] Record pre-existing source state before edits.

### Phase 2 — Dynamic domain model and migration

- [x] Add attribute/category/product/variant option entities.
- [x] Add variant option key and order-item option snapshot.
- [x] Configure EF relationships and indexes.
- [x] Create migration with legacy size/color backfill.
- [x] Remove legacy columns/indexes after backfill.
- [x] Update seed data to create dynamic options.
- [x] Build after migration changes.
- [x] Apply migration to an isolated development database and verify data.

### Phase 3 — Storefront dynamic variants

- [x] Generalize product detail option rendering.
- [x] Resolve selected variant from dynamic options.
- [x] Show variant-aware price and stock.
- [x] Update product cards for dynamic colors and price ranges.
- [x] Update related products and search projections.
- [x] Update cart lines to show option snapshots.
- [x] Update checkout summary to show option snapshots.
- [x] Generalize storefront copy and category imagery.
- [x] Browser verification.

### Phase 4 — Admin dynamic catalog

- [x] Add category attribute management.
- [x] Generalize product create/edit form.
- [x] Add dynamic option inputs and variant generation.
- [x] Generalize variant stock/price table.
- [x] Use Radzen grids for product/order lists where appropriate.
- [x] Validate duplicate option combinations and SKU generation.
- [x] Preserve existing variants during edits.
- [x] Browser verification of create/edit/attributes workflows.

### Phase 5 — Checkout, orders, and inventory correctness

- [x] Use dynamic snapshots in order creation.
- [x] Wrap stock validation/decrement and order creation in a transaction.
- [x] Add concurrency protection against overselling.
- [x] Make cancellation restock idempotent.
- [x] Block cancelled-order reopening and cancellation after shipment/delivery.
- [x] Update all order/customer/admin views.
- [x] Fix logout cart clearing and verify the runtime logout flow.
- [x] Verify payment amount/currency and callback idempotency in code and build.
- [x] Verify stock decrement/restock, repeated cancellation, and order-transition guards against a runtime database.
- [ ] Add automated tests for these flows.

### Phase 6 — Premium UI and responsive verification

- [x] Generalize branding/copy for fashion + electronics + accessories.
- [x] Improve home/category/product imagery presentation.
- [x] Use uncropped natural-aspect product and gallery images.
- [ ] Verify desktop, tablet, and mobile layouts in separate viewports.
- [x] Verify mobile layout and admin horizontal-overflow fixes at a 525px viewport.
- [ ] Check keyboard navigation and focus states.
- [ ] Check empty, loading, error, and out-of-stock states.

### Phase 7 — Hardening and tests

- [ ] Move secrets to user-secrets/environment variables.
- [ ] Resolve or explicitly accept package vulnerability warnings.
- [ ] Add automated tests for variant resolution, pricing, stock, checkout, and restock.
- [ ] Add production-safe logging/error settings.
- [ ] Verify authorization on admin and customer routes.
- [x] Implement and build payment callback validation.
- [ ] Verify payment callbacks with provider sandbox responses.
- [x] Run final restore/full build.
- [ ] Run an automated test suite once a test project is added.
- [x] Run browser smoke tests at the available mobile viewport, including storefront, checkout, logout, admin, and order guards.

### Phase 8 — Release handoff

- [x] Update this document with final completed/pending items.
- [x] Record exact run commands and demo credentials location without exposing database/payment secrets.
- [x] List remaining production tasks such as live gateway credentials, domain, hosting, backups, and refunds.
- [x] Create or update a concise resume/handoff document in section 10.

### Phase 9 — Layered architecture

- [x] Add Common, Domain, and DataAccess projects with one-way dependencies.
- [x] Move entities, enums, DTOs, shared utilities, DbContext, managers, and migrations to their requested layers.
- [x] Preserve existing Web pages/routes/UI and update service facades, imports, DI, and endpoints.
- [x] Verify DataAccess-owned EF tooling and regenerate the canonical SQL script.
- [x] Verify customer/admin auth, dynamic cart, checkout, simulated payment, order read, and order-status manager paths at runtime.
- [x] Run the final non-incremental solution build with 0 errors.

## 7. Image asset register

### Local project assets

Copied from `vibe_images`:

- `hero.png`
- `story.png`
- `panjabi-navy.png`
- `panjabi-maroon.png`
- `tshirt-white.png`
- `tshirt-black.png`
- `shirt-oxford.png`
- `shirt-linen.png`
- `hoodie.png`

### Curated Unsplash assets

- `dress-linen.jpg`: https://unsplash.com/photos/woman-in-straw-hat-and-linen-dress-stands-against-wall-CXeCybhbBvY
- `headphones.jpg`: https://unsplash.com/photos/a-pair-of-headphones-floating-in-the-air-TpDhqQCWY0s
- `smartwatch.jpg`: https://unsplash.com/photos/round-white-watch-with-white-band-2cFZ_FB08UM
- `accessories.jpg`: https://unsplash.com/photos/three-leather-wallets-lined-up-on-top-of-each-other-NV7T5CTUDpU

### Curated Pexels assets

- `canvas-tote-styled.jpg`: https://www.pexels.com/photo/canvas-tote-bag-with-books-and-dried-flowers-30382341/
- `dress-black.jpg`: https://www.pexels.com/photo/model-in-black-dress-and-boots-posing-in-studio-19745146/
- `polo-gray.jpg`: https://www.pexels.com/photo/portrait-of-a-smiling-young-man-in-polo-shirt-34091237/

Rejected because of visible third-party branding and not referenced by seeded products:

- `polo.jpg`
- `canvas-tote.jpg`
- `polo-collection.jpg`

Image-generation attempts were unavailable due to service errors, so curated local/stock photography is used. Review current source licensing and attribution requirements before production release.

## 8. Verification log

| Date | Check | Result |
|---|---|---|
| 2026-11-29 | Existing ecommerce `dotnet build` baseline | Passed, 0 errors, 4 package-audit warnings |
| 2026-11-29 | Old project structure/UI verification | Completed |
| 2026-11-29 | Existing ecommerce variant/model verification | Completed |
| 2026-11-29 | Dynamic model/services/admin implementation build | Passed, 0 errors, 21 warnings |
| 2026-11-29 | Storefront copy/assets/natural-aspect styling build | Passed, 0 errors, 21 warnings |
| 2026-11-29 | Checkout/inventory transactional hardening build | Passed, 0 errors, 21 warnings |
| 2026-11-29 | Payment callback/logout hardening build | Passed, 0 errors, 21 warnings |
| 2026-11-29 | Order-transition safeguard build | Passed, 0 errors, 19 warnings |
| 2026-11-29 | Final full non-incremental solution build | Passed, 0 errors, 21 warnings; 2 unique package advisories emitted twice |
| 2026-11-29 | Layered Common/Domain/DataAccess full solution build | Passed, 0 errors, 25 warnings |
| 2026-11-29 | EF migration discovery with DataAccess as target/startup project | Passed; all three migration IDs found |
| 2026-11-29 | Complete SQL script regenerated from DataAccess | Passed; `Ecommerce.DataAccess/Migrations/DatabaseMigrations.sql` at 21,008 bytes |
| 2026-11-29 | Layered app startup against isolated verification database | Passed; home page rendered at `http://127.0.0.1:5088` |
| 2026-11-29 | Layered admin/product/order route smoke test | Passed for admin dashboard, dynamic electronics product details, and admin order details |
| 2026-11-29 | Layered AuthManager runtime verification | Passed for customer registration, customer login/logout, and admin login |
| 2026-11-29 | Layered CheckoutManager + PaymentManager runtime verification | Passed; simulated bKash order `NV-261129-0004` confirmed and paid with one completed payment transaction |
| 2026-11-29 | Layered checkout stock verification | Passed; selected Aero variant stock 8 → 7 and the session cart was cleared after checkout |
| 2026-11-29 | Layered OrderManager runtime verification | Passed; order `NV-261129-0004` moved Confirmed → Processing with a timeline entry |
| 2026-11-29 | Final layered browser console/network check | No application errors; only development hot-reload settings 404 responses |
| 2026-11-29 | Final layered non-incremental solution build | Passed, 0 errors, 25 warnings |
| 2026-11-29 | Downloaded replacement image visual inspection | Completed; accepted tote, black dress, graphite polo |
| 2026-11-29 | Seeded image path static review | Accepted seed references match files on disk; automated check pending |
| 2026-11-29 | Migration forward/backward/forward verification | Passed on isolated legacy data: migration, rollback, clean rollback, and round trip |
| 2026-11-29 | Complete SQL migration script | Passed; `DatabaseMigrations.sql` regenerated at 21,008 bytes with all three migrations; use `--no-build` and stdout redirection |
| 2026-11-29 | Storefront/cart/checkout/simulated-payment browser smoke test | Passed at 525 × 785, including dynamic fashion and electronics options |
| 2026-11-29 | Admin browser smoke test | Passed for dashboard, orders, status update, products, product editor, categories, and attributes |
| 2026-11-29 | Mobile admin overflow verification | Passed; sidebar scrolls internally and all tested admin pages have no page-level horizontal overflow |
| 2026-11-29 | Logout runtime verification | Passed; redirects home, restores Sign in state, and clears the cart; previous HTTP 500 fixed |
| 2026-11-29 | Checkout stock decrement verification | Passed in `EcommerceDB_Verify_20261129_b2c3d4e5`: variant 26 stock 12 → 11 after COD order `NV-261129-0003` |
| 2026-11-29 | Cancellation stock restore verification | Passed: cancelling `NV-261129-0003` restored stock 11 → 12 and set `StockRestored = 1` |
| 2026-11-29 | Repeated cancellation verification | Passed: repeated cancellation left stock at 12, status Cancelled, `StockRestored = 1`, and one cancellation history entry |
| 2026-11-29 | Order-transition guards | Passed: cancelled order could not reopen; shipped order `NV-261129-0002` could not be cancelled; UI showed clear errors |
| 2026-11-29 | Browser console check | No recurring application errors; only development hot-reload settings 404 observed |
| 2026-11-29 | Login-time session exception investigation | Current clean build passed customer and admin login plus post-login layout/cart session access on the isolated database; no source change was required, so a stale running instance/binary is the leading explanation |

## 9. Risks and blockers

| Risk | Mitigation |
|---|---|
| Existing database contains legacy size/color data | Backfill in migration before dropping columns; test on a development copy first |
| Existing ecommerce source is untracked in Git | Preserve files, avoid destructive commands, consider committing before major changes |
| Cartesian variant explosion | Cap generated combinations and validate admin input |
| Overselling under concurrent checkout | Implemented transaction + conditional atomic stock update; runtime stock decrement verified, concurrent stress test still pending |
| Duplicate cancellation restock | Implemented atomic `StockRestored` claim; runtime idempotency verified |
| Duplicate or mismatched payment callbacks | Implemented provider/order/amount/currency/reference validation + atomic completion claim |
| Stock images may not match every variant color | Treat photos as representative; add per-variant imagery in a future iteration |
| Stock photo licensing/attribution | Review current source terms and retain this asset register |
| Hardcoded secrets | Move to user-secrets/environment variables |
| Payment gateway credentials unavailable | Keep simulated/development flow and mark live activation pending |
| Existing development database still needs migration | Back up/authorize first; do not modify `EcommerceDB` until the migration is approved |
| Browser viewport coverage is incomplete | Mobile checks passed at 525 × 785; desktop and tablet checks remain |
| Paid-order cancellation has no refund workflow | Review payment state manually or implement provider refunds before enabling operational cancellations |
| Transitive package vulnerability warnings | Upgrade affected dependency chain or explicitly document accepted risk |

## 10. Resume instructions

When continuing this work:

1. Read sections 3, 4, 6, 8, and 10 of this file.
2. Check the latest task state and preserve the current source files.
3. Continue from the first unchecked item in the active phase.
4. Build after each structural change.
5. Update the verification log and checkboxes immediately after completion.
6. Do not mark a phase complete if build/tests are failing or required runtime verification is still blocked.
7. Do not expose database passwords or production secrets in documentation or chat.
8. Before applying the migration, verify SQL Server availability and use a safe development database or backup.

### Current handoff snapshot

Verified on 2026-11-29:

- The layered full solution build passes with 0 errors and 25 warnings.
- The migration round trip and runtime browser smoke tests passed.
- Stock decrement/restock, cancellation idempotency, logout, mobile admin overflow, and order-transition guards passed.
- Common, Domain, and DataAccess are integrated; existing Web routes and UI are preserved.
- The verification runtime used isolated database `EcommerceDB_Verify_20261129_b2c3d4e5` at `http://127.0.0.1:5088`.
- The test app is stopped. Layered test order `NV-261129-0004` and its test customer remain only in the isolated verification database.
- The reported login-time `Session has not been configured` exception did not reproduce after a clean rebuild; customer and admin login both passed. Restart the actual `Ecommerce.Web` process after rebuilding before treating this as a code defect.
- Existing `EcommerceDB` was not migrated or modified.
- Browser coverage is currently limited to the 525 × 785 mobile viewport.
- `Ecommerce.DataAccess/Migrations/DatabaseMigrations.sql` is the canonical complete deployment script.
- Some Razor pages still query `AppDbContext` directly; core services use DataAccess managers.

### Verified commands

Build:

```bash
dotnet build "E:/Our Products/Ecommerce/E-commerce/Ecommerce.slnx" --no-incremental
```

Regenerate the idempotent SQL script after a successful build:

```bash
dotnet ef migrations script 0 InventorySafety --idempotent --no-build \
  --project "E:/Our Products/Ecommerce/E-commerce/Ecommerce.DataAccess/Ecommerce.DataAccess.csproj" \
  --startup-project "E:/Our Products/Ecommerce/E-commerce/Ecommerce.DataAccess/Ecommerce.DataAccess.csproj" \
  --context AppDbContext \
  > "E:/Our Products/Ecommerce/E-commerce/Ecommerce.DataAccess/Migrations/DatabaseMigrations.sql"
```

The `--no-build` flag and stdout redirection are required in this environment; the earlier `--output` approach produced an empty script.

Run locally with a safe development connection and simulated payments:

```bash
ConnectionStrings__Default="<safe-development-connection-string>" Payments__Mode="Simulated" ASPNETCORE_ENVIRONMENT="Development" dotnet run --no-build --project "E:/Our Products/Ecommerce/E-commerce/Ecommerce.Web/Ecommerce.Web.csproj" --urls "http://127.0.0.1:5088"
```

Do not use the existing application database for this command unless it has been backed up and migration is authorized.

### Demo account location

- Seeded demo admin/customer accounts are defined in `Ecommerce.DataAccess/Seeding/DbSeeder.cs:19` and `Ecommerce.DataAccess/Seeding/DbSeeder.cs:28`.
- Replace the seeded demo passwords and accounts before deployment.
- Database and payment secrets must stay outside source control and documentation.

### Next production tasks

1. Back up and authorize migration of the existing development database.
2. Move database/payment secrets to user-secrets or environment variables.
3. Upgrade the vulnerable package chain and clean remaining compiler warnings.
4. Add automated tests and complete desktop/tablet, keyboard, and edge-state checks.
5. Configure live payment sandboxes and verify real callback responses.
6. Define the refund workflow for paid-order cancellations.
7. Configure production logging, domain, hosting, backups, monitoring, and deployment credentials.
