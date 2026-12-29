# ADR 0002 — Module project boundaries and application composition

## Status

Accepted

## Context

Sellow uses a modular monolith architecture with a single
ASP.NET Core application host.

The application requires clear business module boundaries,
controlled dependencies and maintainable organization while
keeping development and deployment straightforward.

Introducing multiple architectural projects for every module
from the beginning would increase maintenance costs before
their responsibilities are established.

## Decision

Maintain a single backend solution at `backend/Sellow.slnx`.

Use `Sellow.Api` as the application host and composition root.
The host owns application startup, module registration,
middleware configuration and endpoint composition.

Each business module initially consists of one implementation
project organized around business capabilities and vertical
slices.

Introduce a separate contracts project when another module
requires access to its public integration surface.

### Dependency rules

- The application host may reference module implementation projects.
- Modules must not directly reference other module implementations.
- Cross-module dependencies use explicit public contracts.
- Contracts must remain independent of their implementations.
- Implementation types are internal by default.
- Module entry points expose explicit registration methods.
- Business logic must remain outside the composition root.

### Repository organization

The following structure illustrates the intended organization
as business modules are introduced.

    backend/
    ├── Sellow.slnx
    ├── src/
    │   ├── Sellow.Api/
    │   └── Modules/
    │       └── Users/
    │           ├── src/
    │           │   ├── Sellow.Modules.Users/
    │           │   └── Sellow.Modules.Users.Contracts/
    │           └── tests/
    └── tests/

Module-specific tests reside alongside their respective modules.
System-wide tests reside under `backend/tests/`.

Create projects and directories only when required by an
implemented capability.

### Application composition

Use Minimal APIs as the primary HTTP programming model.

Register module dependencies and endpoints explicitly through
module-owned extension methods.

Keep HTTP endpoints focused on transport responsibilities.
Application handlers coordinate use cases, while domain objects
enforce business invariants where applicable.

## Alternatives considered

### Single assembly for the entire backend

Simplifies initial development but provides limited compiler-
enforced isolation between business modules.

### Separate architectural projects for every module

Provides stronger compile-time boundaries between internal
layers but introduces additional projects, dependency management
and navigation overhead.

### Reflection-based module discovery

Reduces explicit registration code but introduces runtime
discovery complexity and reduces dependency visibility.

## Consequences

### Positive

- Explicit and discoverable module dependencies.
- Compiler-enforced encapsulation through assembly visibility.
- Incremental introduction of architectural complexity.
- High cohesion through vertical slice organization.
- Straightforward application composition.

### Negative

- Internal layer boundaries require engineering discipline.
- The application host references module implementations.
- Additional contracts projects require maintenance.
- Explicit registration requires updates when modules are added.

## Enforcement

Use project references, accessibility modifiers, code review
and future architecture tests to enforce module boundaries.

## Reconsideration criteria

Revisit this decision when:

- A module's complexity justifies stronger internal boundaries.
- Cross-module dependency management becomes difficult.
- Independent deployment becomes a demonstrated requirement.
- Explicit module registration becomes a significant
  maintenance burden.
