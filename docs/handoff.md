# Current project handoff

**Next milestone — v0.1.0 Identity.** Discovery is complete. Application implementation, CI and deployment have not started. The developer writes the code and owns Git actions. Consult the [working agreement](../AGENTS.md) before acting.

## Next working session

1. The rules protecting `main` and all fourteen GitHub labels were verified. The labels match the [issue forms](../.github/ISSUE_TEMPLATE/) and [workflow](development-workflow.md). Use the [pull request template](../.github/PULL_REQUEST_TEMPLATE.md) manually for the first PR from `chore/configure-issue-templates`. After merging, verify rendering, labels, project auto-add, initial status and milestone grouping with the first issue.
2. Prepare the first focused development issue using the [workflow](development-workflow.md). Start with a reproducible repository setup and minimal CI checks. The first user-facing goal is [Identity and onboarding](mvp.md#identity-and-onboarding). Introduce only the Users module.
3. Before frontend implementation, explore visual identity and the onboarding flow in Figma. Include recovery when the username is taken or profile creation is interrupted.

At session boundaries, replace stale status with the active issue, verified progress, checks run, unresolved decisions and next action. Link to issue or PR records when available. Recheck the working tree before relying on this snapshot.
