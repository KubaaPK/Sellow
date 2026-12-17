# Sellow engineering standards

Apply these defaults alongside the [architecture](architecture/README.md) and [technology decisions](technology-stack.md). Explain deviations during review.

## Design and maintenance

Apply SOLID, KISS, DRY and YAGNI pragmatically. Keep responsibilities focused and dependencies explicit. Prefer composition, immutable values and designs that make invalid domain states difficult to represent. Introduce abstractions when they clarify a real need. Refactor incrementally and judge complexity by readability and responsibilities rather than arbitrary size limits.

Write code and technical documentation in English. Use names that express intent and comments that explain constraints or reasoning. Document non-obvious public contracts, record architectural decisions in ADRs and link actionable TODOs and intentional debt to tracked work. Remove stale comments.

## C# and naming

- Use file-scoped namespaces, nullable reference types and implicit usings. Treat compiler warnings as errors.
- Default to sealed classes, explicit minimal access and records for suitable DTOs. Use `var` when the type is apparent.
- Use PascalCase for public members, camelCase for locals, `_camelCase` for private fields, an `I` prefix for interfaces and an `Async` suffix for async methods. Propagate cancellation tokens.
- Use UTC instants represented by `DateTimeOffset` and obtain time through `TimeProvider`. Use `decimal` for money with explicit currency and rounding rules. Default to UUIDv7 for application-generated identifiers.
- Follow names such as `Sellow.Modules.Users`, `CreateProfile`, `CreateProfileCommand`, `CreateProfileHandler`, `CreateProfileValidator`, `CreateProfileEndpoint` and `ProfileCreated`. Avoid redundant qualification and introduce only the types a feature needs.

## TypeScript and React

- Enable strict mode. Use `unknown` for untrusted input and narrow it before use. Avoid `any` and unjustified assertions.
- Use focused function components and composition. Colocate feature components, hooks and tests. Add effects and memoization only for a clear purpose. Keep business rules on the backend.
- Use PascalCase components in kebab-case files, such as `ProductCard` in `product-card.tsx`. Use names such as `useShoppingCart` for hooks and `formatCurrency` for utilities.
- Prefer semantic HTML, add ARIA where needed and design loading, empty, error and success states.

## HTTP and failures

- Route resources under `/api` with plural nouns and kebab-case segments. Use camelCase JSON and ISO 8601 dates. Document contracts with OpenAPI. Introduce versioning when compatibility requires it.
- Put filters in query parameters. Bound page sizes and use deterministic ordering. Protect operations against duplicate effects when repetition could cause harm.
- Return validation results for invalid requests and typed results for expected business failures. Map missing resources and concurrency conflicts to appropriate HTTP responses. Use Problem Details with stable error codes.
- Handle unexpected exceptions centrally. Preserve diagnostic context, log at the responsible boundary and keep internal details out of responses. Never silently swallow exceptions. Apply integration-specific recovery policies and reconcile uncertain payment outcomes.

## PostgreSQL

Use snake_case names such as `user_profiles.created_at`. Each module owns its schema. Define keys, constraints and indexes deliberately. Review generated migrations before applying them. Enforce invariants with database constraints where possible.

Scope transactions to consistency boundaries. Keep external HTTP calls outside transactions. Avoid lazy loading by default, project only required data for reads and bound result sets.

## Security

Use secure defaults and least privilege. Validate requests and check authorization and resource ownership on the server. Protect cookie-authenticated mutations against CSRF. Parameterize SQL and validate uploads. Apply rate limits where appropriate.

Keep credentials out of version control and sensitive data out of logs. Monitor dependencies for vulnerabilities and review sensitive workflows for security risks.
