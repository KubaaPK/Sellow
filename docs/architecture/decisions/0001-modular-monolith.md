# ADR 0001 — Modular monolith for the Sellow backend

Status — Accepted

## Context

One developer is delivering Sellow incrementally on a resource-constrained laptop. The marketplace has distinct business capabilities, but their boundaries will evolve as checkout, inventory and payments take shape.

## Alternatives

A layered monolith would keep deployment simple but leave business boundaries less explicit. Independently deployed services would allow separate scaling and releases while adding network, consistency and operational costs before there is demand for them.

## Decision

Start with one ASP.NET Core deployment organized into modules by business capability. Each module owns its business rules and internal data. Modules collaborate through explicit public contracts. Next.js remains a separate frontend.

## Consequences

We can change boundaries and coordinate workflows within one process. Modules share a deployment lifecycle, resources and failure risks. We must enforce boundaries and decide which module owns each cross-module workflow. The [architecture baseline](../README.md) describes candidate boundaries, preliminary layout and transaction defaults.

Reconsider extraction when independent scaling, fault isolation, release schedules or team ownership would justify operating another service. Evaluate smaller changes such as a separate worker first.
