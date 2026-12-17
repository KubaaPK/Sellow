# MVP architectural priorities

Use this order to evaluate trade-offs between designs.

1. **Security.** A seller can change only listings they are authorized to manage.
2. **Data integrity and correctness.** Concurrent buyers cannot both reserve the last unit. Checkout preserves the agreed price.
3. **Reliability.** A payment confirmation can be processed again after a failure without charging the buyer twice or consuming stock twice.
4. **Development velocity.** Deliver small, testable workflows and automate repetitive work.
5. **Extensibility for planned features.** Keep changes for known upcoming features local. Adding InPost should leave order rules intact.

Maintainability supports sustained delivery. During reviews, check whether a developer can locate a rule, change it in one place and verify it with a focused test. Prefer simple boundaries and defer abstractions for speculative requirements.

## Lower priorities for the MVP

Defer scaling for hypothetical traffic and performance tuning without evidence. Keep core workflows responsive at representative MVP loads. Check for regressions and investigate measured bottlenecks before adding infrastructure. Correctness under concurrent requests remains essential even at low traffic.
