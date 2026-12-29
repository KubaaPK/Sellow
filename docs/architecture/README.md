# Sellow architecture

The backend starts as a [modular monolith](decisions/0001-modular-monolith.md) with one ASP.NET Core deployment and a separate Next.js frontend. Use the [MVP priorities](quality-attributes.md) to resolve trade-offs and the [technology decisions](../technology-stack.md) for tooling.

## Candidate modules

Introduce modules as the [release roadmap](../mvp.md) requires them. Start with Users for Identity. Revisit these boundaries as business rules emerge.

| Module        | Responsibility                                    |
| ------------- | ------------------------------------------------- |
| Users         | Onboarding, profiles and account management       |
| Catalog       | Products, categories, attributes and variants     |
| Listings      | Seller offers and publication                     |
| Inventory     | Stock and reservations                            |
| Shopping      | Shopping carts                                    |
| Ordering      | Checkout, order history and purchase coordination |
| Payments      | Payment lifecycle and refunds                     |
| Shipping      | Shipments and delivery                            |
| Notifications | Transactional communication                       |

## Feature design

Organize each module into vertical slices by use case. Apply Clean Architecture dependency principles by keeping domain rules independent of HTTP and infrastructure. Use rich models for complex behavior and simple CRUD for straightforward features.

Use entities for identity, value objects for meaningful concepts and aggregates for rules that must hold together in a transaction. Use domain services when behavior has no natural entity owner. Raise domain events for meaningful business changes. Keep shared domain concepts minimal and justify shared abstractions and base classes.

Separate commands from queries logically, with explicit handlers and a shared database. Start with native dependency injection and direct calls. Leave out MediatR, custom mediators and event sourcing. Thin Minimal API endpoints validate requests with FluentValidation, invoke handlers and map results explicitly. Represent expected business failures with typed results. Handle unexpected exceptions centrally and return Problem Details with stable error codes.

## Persistence and communication

Use one PostgreSQL database initially. Each established module owns its schema, EF Core DbContext and migrations. Use direct LINQ projections for reads and aggregate-specific repositories where useful. Avoid generic repositories and an extra unit of work abstraction initially.

Communicate through public contracts. Keep dependencies acyclic. Use direct in-process calls for immediate answers and asynchronous events when delayed propagation is acceptable. Use a transactional outbox for durable delivery and make handlers idempotent. Avoid internal HTTP, access to module internals, cross-module table access and cross-module foreign keys by default.

Prefer local transactions. Coordinate transactions across modules when a business invariant requires atomic changes. Choose concurrency controls per invariant. Document the concrete transaction strategy when designing each workflow.

## Repository and governance

The preliminary layout places the hosts under `src/Sellow.Api` and `src/Sellow.Web`, business modules under `src/Modules` and justified shared code under `src/Shared`. Group backend tests under `tests/Architecture`, `tests/Integration` and `tests/Modules` as needed. Refine project and assembly boundaries with the first slice.

Use compiler boundaries first and architecture tests for gaps. Review boundaries with each feature. Record significant decisions and intentional exceptions in [architecture decision records](decisions/).

- [ADR 0001 — Modular Monolith](decisions/0001-modular-monolith.md)

- [ADR 0002 — Module project boundaries and application composition](decisions/0002-module-project-boundaries.md)
