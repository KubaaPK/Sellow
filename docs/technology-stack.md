# Sellow technology decisions

## Development environment

Use JetBrains Rider for backend development and Visual Studio Code for frontend development. Keep builds, tests, formatting and migrations reproducible from the command line. Share project conventions through `.editorconfig` and keep personal IDE preferences out of source control.

### .NET tooling and dependency management

Use `Sellow.slnx` for the solution. Set the SDK baseline in `global.json` to `10.0.401` with `rollForward` set to `latestPatch` and `allowPrerelease` set to `false`. This permits newer installed patches in the same feature band. Review feature band changes explicitly.

Share build settings through `Directory.Build.props` and manage NuGet versions centrally in `Directory.Packages.props`. Keep package references in the projects that consume them. Track project tools such as `dotnet-ef` in a local `dotnet-tools.json` manifest and restore them with `dotnet tool restore`.

Commit `packages.lock.json` for executable applications and restore in locked mode in CI. Prefer stable releases. Review licensing, maintenance, security, overlap and breaking changes before adopting or updating dependencies. Verify upgrades independently.

### Backend formatting and static analysis

Use `.editorconfig`, `dotnet format`, .NET SDK analyzers and nullable reference types from the start. Run `dotnet format --verify-no-changes` in CI and include xUnit analyzers with the test infrastructure. Add third-party analyzers selectively for gaps in coverage, considering duplicate diagnostics and build time. Document the reason for suppressions.

### Node.js and package management

Use Node.js 24 LTS and pnpm. Record the selected Node.js version in `.node-version` and pin pnpm in the `packageManager` field of `package.json`. Use the same versions locally and in CI. Commit `pnpm-lock.yaml` and run `pnpm install --frozen-lockfile` in CI.

Use project-local development dependencies and keep a single package manager. Introduce workspaces when multiple JavaScript packages justify them. Review major upgrades separately from feature changes.

### Frontend formatting and static analysis

Use ESLint with Next.js rules for static analysis, Prettier for formatting and the TypeScript compiler in strict mode for type checking. Use `eslint-config-prettier` to avoid conflicting formatting rules and `prettier-plugin-tailwindcss` for automatic class sorting. Run lint, formatting checks and type checks through pnpm scripts locally and in CI.

### API development tools

Use Rider HTTP Client for manual API checks. Keep reusable `.http` examples in version control and exclude credentials, session cookies and private environment values. Render the ASP.NET Core OpenAPI document with Scalar in development only.

### Database management

Use Rider Database Tools for everyday SQL work, schema inspection and query plans. Use PostgreSQL's native `psql`, `pg_dump` and `pg_restore` for terminal workflows, backups and restoration. Keep persistent application schema changes reproducible through EF Core migrations.

### Local development automation

Start with native .NET CLI, PostgreSQL utilities and pnpm scripts. Document common commands and add lightweight PowerShell scripts when multi-step workflows repeat. Keep individual components independently runnable and start only the supporting services a task needs. Keep local development Docker-free.

Check prerequisites and report actionable errors. Avoid silent system-wide installs and automatic database resets. Run migrations explicitly. In CI, use native commands or shared scripts verified on the runner platform.

## Backend runtime and language

Use .NET 10 LTS and C# 14 for the backend. The target framework is `net10.0`.

The team chose a mature runtime that meets the MVP requirements. Revisit the baseline when a concrete dependency or feature requires a newer release, or ahead of [the end of Microsoft support](https://dotnet.microsoft.com/en-us/platform/support/policy).

## Web framework and API style

Use ASP.NET Core and a resource-oriented REST API with JSON over HTTP. The marketplace can expose profiles, listings and orders through standard HTTP operations.

Use native Minimal APIs with lightweight, feature-oriented conventions. Keep route definitions near the relevant use case and keep application startup focused on wiring features together. Follow the [HTTP conventions](engineering-standards.md#http-and-failures). Endpoint registration details remain open.

## Database

Use PostgreSQL as Sellow's sole application database. It supports the transactional inventory and ordering workflows and offers flexible deployment and licensing options.

Use SQL Server for occasional educational comparisons, particularly when discussing indexing, query plans and concurrency. Keep migrations, integration tests and deployment focused on PostgreSQL.

Use native PostgreSQL 18 locally. Keep local development and testing Docker-free and minimize background services. Use containers in CI and for deployment without requiring a local container runtime.

## Data access

Use Entity Framework Core 10 with the Npgsql EF Core 10 provider for PostgreSQL. Manage schema changes through EF Core migrations. Use LINQ by default and inspect generated SQL when evaluating query behavior.

Use parameterized SQL through EF Core when a query is difficult to express clearly in LINQ or measurements show that the generated SQL is inefficient. Reconsider Dapper only if a concrete use case justifies another dependency.

## Customer authentication

Use Microsoft Entra External ID in an external tenant for customer registration, sign-in, email verification and account recovery. Use the hosted flows in Polish and English. Sellow owns marketplace profiles, onboarding and authorization.

ASP.NET Core acts as the OpenID Connect client using authorization code flow with PKCE. It handles redirects, callbacks, sign-out and application sessions. Use Secure, HttpOnly authentication cookies. Keep OAuth tokens server-side and enforce CSRF protection for cookie-authenticated requests that change state.

Store authentication tickets in PostgreSQL behind ASP.NET Core's `ITicketStore`. The browser's authentication cookie carries a protected session identifier. This supports revoking individual sessions and reuses the existing database at the cost of a lookup on authenticated requests and cleanup of expired tickets.

Expose Next.js pages and ASP.NET Core endpoints (`/api/*` and `/auth/*`) under one public origin. When rendering private pages, Next.js forwards only the required session cookie to the trusted Sellow API.

## Backend validation

Use FluentValidation for request validation in Minimal APIs. Keep validators close to their features. Use stable error codes so the frontend can localize feedback. Start with explicit validation and revisit shared integration when repetition warrants it.

The domain enforces business invariants and the database enforces data integrity. For example, a validator can check username format, while a database uniqueness constraint protects against concurrent registrations.

## Object mapping

Use manual mapping exclusively. Write explicit C# transformations close to the feature that uses them. For reads, project directly into response types with LINQ where appropriate. Keep domain entities separate from API contracts, construct them through their intended creation methods and keep business logic out of mappings.

## Frontend testing

Use Vitest and React Testing Library with jsdom, jest-dom and user-event for unit and component tests. Prefer accessible queries and check observable behavior, including keyboard interaction, validation and recovery from errors. Introduce Mock Service Worker when API-dependent tests justify it.

Use browser tests for flows involving asynchronous Server Components and behavior that a simulated DOM cannot reliably reproduce.

## End-to-end testing

Use Playwright with TypeScript for critical user journeys. Run focused Chromium tests locally with one worker and no Docker. Run critical Chromium scenarios in pull request CI and cover Chromium, Firefox and WebKit in extended CI. Keep visual regression checks in a controlled CI environment.

Use separate browser contexts for buyer and seller interactions. Verify concurrency guarantees in backend integration tests as well.

## Performance testing

Introduce Grafana k6 for application-level load tests and BenchmarkDotNet for targeted .NET benchmarks when a concrete performance question arises. Record the workload, environment and baseline so results can be compared after changes.

Keep local measurements lightweight. Run heavy tests separately from pull request checks using remote workers against a controlled Sellow environment. Simulate third-party services during load tests, including identity and payment providers.

## Backend testing

Use xUnit.net v3 for backend unit and integration tests. Use fixtures to share expensive infrastructure where appropriate and isolate mutable test data between tests.

Use xUnit's built-in assertions across backend tests. Prefer specific assertions that describe the expected behavior and provide useful failure details.

Prefer real implementations and simple handwritten test doubles. Introduce NSubstitute only when it simplifies a specific test. Verify observable behavior and reserve interaction checks for calls that are part of the expected outcome. Test PostgreSQL behavior against PostgreSQL, including uniqueness under concurrent profile creation.

### Integration testing

Host ASP.NET Core with `WebApplicationFactory`. Run the same suite against a dedicated local test database and a disposable PostgreSQL 18 instance in CI. Configure the connection per environment and apply the application's EF Core migrations.

Use test-only credentials with write access limited to the test database. Before migrations or cleanup, verify the connected database and role against the expected test target. Abort on missing or mismatched configuration. Never fall back to the application connection string.

Reset test data between tests. Serialize tests sharing mutable database state while allowing concurrent requests within a single test. Evaluate Respawn when implementing cleanup.

### Test data

Keep values that determine the expected outcome and boundary cases explicit. When setup becomes repetitive, use handwritten test data builders with deterministic defaults and scenario factories for complex workflows. Create domain objects through their normal creation methods.

Use Bogus when realistic generated data benefits development seeds, demonstrations or performance tests. Keep generated datasets reproducible and separate development seeds from automated test fixtures.

### Architecture tests

Enforce boundaries through project references and C# accessibility first. Use analyzers for appropriate static checks. Once the architecture is defined, consider ArchUnitNET for important dependency rules the compiler cannot enforce. Verify compatibility with xUnit.net v3 before adoption. Document the consequence each rule prevents and leave contextual decisions to code review.

## Observability

Use Grafana Cloud as the initial hosted platform for logs, metrics and traces. Export via OTLP after excluding sensitive data. Keep remote export optional during local development. Revisit self-hosting only as a future infrastructure learning exercise.

Start with structured logging through Microsoft.Extensions.Logging and `ILogger<T>`. Introduce OpenTelemetry progressively for collection and export. Use message templates and consistent log levels. Correlate logs with request and trace identifiers, avoid duplicate exception reports and keep audit records separate.

Minimize personal data in logs. Exclude passwords, tokens, session cookies and sensitive payment information.

### Distributed tracing

Use OpenTelemetry instrumentation for ASP.NET Core requests, outgoing HTTP calls and Npgsql queries. Add manual spans through .NET `ActivitySource` for significant business operations when infrastructure spans leave a diagnostic gap. Propagate trace context across service and background work boundaries.

Start with HTTP and database tracing for Identity. Enable console export on demand without requiring a local telemetry service. Extend tracing to Next.js as needed. Configure sampling per environment and keep sensitive data out of span attributes.

### Metrics

Collect built-in ASP.NET Core HTTP and .NET runtime metrics through OpenTelemetry. Add business metrics with `System.Diagnostics.Metrics` as workflows emerge. Choose bounded dimensions such as payment method and exclude individual identifiers. Establish baselines before setting alert thresholds.

Use metrics for monitoring. Keep financial records and authoritative business reports independent of telemetry.

### Error tracking and alerting

Start with Grafana Cloud for error investigation and alerting. Consider Sentry only if a concrete investigation need remains unmet. Base alerts on measured behavior and include a clear response, useful diagnostic context and no sensitive information.

## Background processing

Start with native .NET background services for periodic maintenance such as expired session cleanup. Persist work in PostgreSQL when it must survive restarts. Use a transactional outbox when a business change and its pending event must commit together.

Design durable processing for retries, duplicate delivery, concurrent workers and visible failures. Revisit dedicated scheduling tools if scheduling requirements outgrow native services.

Host workers inside the ASP.NET Core API initially. Keep processing logic separate from the host, test it independently and support cancellation and graceful shutdown. Extract a dedicated worker process when resource contention, scaling or independent deployment needs justify it.

## Messaging

Start with direct contracts and in-process communication. Use the PostgreSQL transactional outbox for events that must survive a restart and make handlers safe to retry. Introduce a dedicated broker only when a concrete need such as independent consumer scaling or cross-service delivery justifies its operational cost.

## File and image storage

Store file contents in Azure Blob Storage and keep metadata, ownership and business relationships in PostgreSQL. Run Azurite through npm for local storage development without Docker. Use isolated storage for integration tests and an Azurite container in CI.

### Uploads

Route uploads through ASP.NET Core initially. Stream larger files where appropriate. Consider direct browser uploads to Azure Blob Storage with short-lived, narrowly scoped upload permissions when measured bandwidth or scaling needs justify the extra complexity.

For either path, authorize the uploader, generate storage keys on the server, enforce size and count limits and validate actual file contents before publication. Keep pending uploads private. Handle cancellation, retries and cleanup of abandoned files, including blobs left behind after a database failure.

### Image processing

Use SkiaSharp in a background worker to correct orientation, remove unnecessary metadata including location data and generate optimized variants. Keep uploads private until processing succeeds. Limit decoded image size and processing concurrency, especially on local machines. Use small fixtures during development.

Choose variant dimensions during UI design. Avoid repeating the same transformations in Next.js. Revisit external image processing if measured demand justifies it.

### Image delivery

Serve published public image variants directly from Azure Blob Storage initially. Use responsive image sizes in Next.js and a custom loader where appropriate to select existing variants. Reserve layout space and use versioned URLs with explicit cache policies for replaceable images.

Keep temporary uploads and restricted files outside public delivery paths. Require authorization for private downloads. Introduce a CDN when measured latency or origin traffic justifies the extra cost and cache management.

## Caching

Start without application-level data caching. Measure representative workloads before adding HybridCache and compare the results afterward. Start with in-process memory. Add Redis only when a shared cache across instances is justified.

For each cached value, define acceptable staleness and how updates invalidate it. Verify stock and prices against authoritative data at checkout.

Assign caching ownership per resource across the browser, CDN, Next.js, ASP.NET Core output cache and application data cache. Add overlapping layers only for a demonstrated benefit and define how invalidation reaches each layer after a successful change. Exclude private and authentication responses from shared caches. Test invalidation and cache failure behavior.

## Search

Start with PostgreSQL for listing search, filters and sorting. Evaluate full-text search, trigram similarity and diacritic normalization against realistic Polish queries. Measure relevance, latency and the effect on transactional workloads before introducing a dedicated search engine.

## External integrations

### Payments

Use hosted Stripe Checkout in sandbox mode for v0.6.0. Confirm payment on the server through verified, idempotent webhook handling even when the buyer never returns to Sellow. Keep Stripe-specific integration details outside the order and payment domain.

Introduce Stripe Connect for simulated seller transfers and payouts when implementing advanced settlements. Keep all payment flows in the sandbox.

### Transactional email

Send Sellow's transactional emails through an application delivery interface backed by MailKit and SMTP. Use Mailpit as a standalone Windows executable for local capture without Docker or external delivery. Use Azure Communication Services Email for deployed delivery. Entra External ID handles verification and password recovery.

Use test doubles for routine checks and Mailpit for selected SMTP integration tests. Deliver notifications in the background and use the transactional outbox when delivery must survive a restart.

Render HTML emails in the .NET backend with Razor Components and `HtmlRenderer`. Use strongly typed models and reusable layouts. Provide Polish and English content with plain-text alternatives. Test rendering independently and preview emails in Mailpit, including narrow layouts and blocked images.

### Shipping

Use an internal carrier simulator for MVP fulfillment in v0.7.0. Retain it for local development, automated tests and portfolio demonstrations. After the MVP, integrate InPost ShipX in its sandbox first. Map carrier events to Sellow shipment states and keep the simulator for scenarios the sandbox cannot reproduce.

### Business verification

After the MVP, use simulated registry responses and administrative review for the [business verification workflow](product-vision.md#business-verification). Introduce CEIDG and KRS integrations later. Keep registration lookup separate from the decision about the applicant's authority.

### Integration resilience

Choose policies per operation. Prefer suitable provider SDK policies, use Microsoft.Extensions.Http.Resilience for HTTP clients and use Polly directly for custom pipelines when needed. Avoid stacking retries. Set timeouts, respect cancellation and limit retries to transient failures with backoff and jitter.

Treat a timeout after submitting a change as an unknown outcome. Reuse a provider-supported idempotency key or reconcile the original operation before retrying. Test interrupted connections and duplicate delivery. Keep optional integrations off critical paths.

## Frontend

Use Next.js with React and TypeScript. Server rendering and listing-specific metadata support public product discovery and link previews. The trade-off is an additional runtime for dynamic rendering and more care around caching.

Next.js owns page rendering, frontend routing, layouts, metadata and presentation logic. ASP.NET Core owns business rules, domain validation, authorization, database access, transactions and background processing.

### Routing and rendering

Use the Next.js App Router. Start with Server Components and introduce Client Components for interactivity or browser APIs. Choose rendering, data fetching and caching per feature. Keep private user data out of shared caches.

For example, a product page can render its description on the server and use an interactive gallery. Evaluate price and stock freshness separately. ASP.NET Core must check both again at checkout.

### Styling

Use Tailwind CSS by default. Share semantic design tokens for colors, spacing and typography. Use CSS Modules for component-specific styles when scoped CSS expresses the behavior more clearly than utility classes. Keep layouts responsive and keyboard focus visible.

### UI components

Adopt shadcn/ui primitives selectively and customize them using Sellow's design tokens. Review the source and keyboard behavior of each adopted component. Build marketplace-specific components such as listing cards and checkout forms from these primitives. Keep marketplace rules out of shared UI components.

### Server state and data fetching

Start with native Next.js and React data fetching for Identity. Fetch initial page data from the ASP.NET Core API in Server Components where appropriate. Introduce TanStack Query when a browser interaction needs client-side caching, background refresh or optimistic updates.

For each workflow, decide which layer owns the displayed data and how it refreshes after a change. Avoid duplicate requests and independently maintained copies of the same data.

### Client state

Start with native React state. Keep state near its consumers, lift it to a common parent when needed and use context for values shared across a subtree. Derive values where possible. Keep shareable search filters and pagination in the URL.

Introduce Zustand only when shared client state becomes difficult to manage with React alone. Keep server data in the existing data-fetching layer.

### Forms and validation

Use React Hook Form for form state and submission and Zod for client-side validation. Trivial forms may use native HTML and React when a schema adds little value. Provide accessible feedback and preserve user input when submission fails.

ASP.NET Core validates incoming requests and enforces business rules independently. For example, the onboarding form can show username availability, but the backend must enforce uniqueness when creating the profile.

### API client and type generation

Generate TypeScript definitions from the ASP.NET Core OpenAPI document with `openapi-typescript`. Use `openapi-fetch` for typed HTTP requests. Regenerate definitions from the contract instead of editing them by hand. In CI, check for stale definitions and type-check the frontend against regenerated types.

Keep API contracts separate from domain entities. Define form schemas around user input when it differs from the request payload. Generated types do not validate responses at runtime.

### Internationalization

Use `next-intl` for Polish and English interfaces with `/pl` and `/en` route prefixes. Remember the user's language preference. Keep transaction currency fixed at PLN regardless of language. Organize translations by feature, use locale-aware formatting and pluralization, and test layouts in both languages.

The frontend translates stable API error codes and client-side validation messages. The backend localizes transactional emails. Preserve seller-authored content in its original language. Translation of URL segments beyond the locale prefix remains open.

### Icons and motion

Use Lucide React for interface icons and custom SVGs for brand-specific graphics. Keep icon sizing and strokes consistent. Give icon-only controls accessible names and pair ambiguous icons with visible text.

Use CSS and Tailwind for routine transitions. Introduce Motion for React only when complex layout changes or gestures justify it. Use animation to communicate state changes, respect reduced-motion preferences and keep feedback understandable without motion.
