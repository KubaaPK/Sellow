# Quality assurance

Test observable behavior against acceptance criteria. Prioritize security, business invariants and recovery from failure. Keep tests deterministic and independent. Follow the [testing tools and isolation rules](technology-stack.md#backend-testing).

## Development loop

Use red, green, refactor for domain rules, calculations and state transitions. First see the test fail for the intended reason, then implement the smallest satisfactory solution and refactor with passing tests. Start bug fixes with a regression test when practical. Prefer integration tests first for concurrency and test authorization in both allowed and denied cases.

Exercise external integrations through controlled scenarios, UI through user interactions and infrastructure through verification checks. Allow exploratory prototypes to evolve before formalizing their behavior.

## Test boundaries

- Group backend tests by feature and owning module under `tests/Modules`. Use `tests/Integration` for cross-module workflows, `tests/Architecture` for dependency rules and `tests/Performance` for load scenarios. Refine the layout as projects emerge.
- Use unit tests for isolated rules. Exercise database constraints, transactions and contention against PostgreSQL. Use contract tests where external compatibility matters.
- Colocate frontend component tests with features. Cover critical journeys in `src/Sellow.Web/e2e`. Check keyboard and assistive technology behavior alongside the [design baseline](design.md).
- Name tests for observable outcomes, such as `Should_prevent_concurrent_profile_creation` or `preserves form values after submission fails`. Use Arrange–Act–Assert where useful. Keep each test focused on one coherent behavior.

## Coverage and failure scenarios

Review coverage reports for gaps in critical behavior. Cover all identified business invariants, financial boundaries, authorization outcomes, API interactions and meaningful UI states. Exclude generated code and skip dedicated tests for data-only DTOs. Set no global percentage until a meaningful baseline exists.

Exercise duplicate onboarding, revoked permissions, expired sessions, racing purchases, failed commits, payment timeouts, duplicate or reordered webhooks, interrupted uploads, network failures, worker retries and restarts as those capabilities arrive. Record significant failures, causes and fixes.

## Verification gates

Introduce checks as the relevant code lands. Keep heavy workloads on remote runners.

| When | Checks |
| --- | --- |
| Every PR, backend | Restore dependencies, build, verify formatting, run static analysis, unit, PostgreSQL integration and architecture tests |
| Every PR, frontend | Install from the lockfile, type-check, lint, verify formatting, run component tests and build for production |
| Every PR, shared | Check OpenAPI synchronization, critical Chromium journeys and dependency vulnerabilities |
| Extended verification | Cross-browser journeys, visual regression, accessibility and security audits, performance, migration checks and backup restoration exercises |

Before [formal review](development-workflow.md#implement-and-review), explain the behavior delivered, scenarios tested, failure conditions considered, evidence of correctness and remaining gaps. The reviewer independently checks the change and reports the limits of verification.
