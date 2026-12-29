# Current project handoff

**Next milestone — v0.1.0 Identity.** Repository tooling and SDK verification are in progress. Application implementation and deployment have not started. The developer writes the code and owns Git actions. Consult the [working agreement](../AGENTS.md) before acting.

## Next working session

1. [Issue #2](https://github.com/KubaaPK/Sellow/issues/2) is in progress on `chore/2-repository-conventions`. The [setup checks](../README.md#verify-your-development-environment) passed locally on Windows with SDK 10.0.401. All 26 ignore cases passed. The developer confirmed self-review and editor checks in Rider and VS Code. Verify the [hosted SDK check](../.github/workflows/ci.yml) on the PR before merging.
2. Keep application scaffolding separate. The first user-facing goal is [Identity and onboarding](mvp.md#identity-and-onboarding). Introduce only the Users module.
3. Before frontend implementation, explore visual identity and the onboarding flow in Figma. Include recovery when the username is taken or profile creation is interrupted.

At session boundaries, replace stale status with the active issue, verified progress, checks run, unresolved decisions and next action. Link to issue or PR records when available. Recheck the working tree before relying on this snapshot.
