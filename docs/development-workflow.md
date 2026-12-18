# Sellow development workflow

## Plan and track work

Use GitHub Issues for features, bugs and technical tasks. Organize releases with GitHub Milestones and track issues in GitHub Projects. Move work through Backlog → Ready → In Progress → In Review → Done. Use Blocked when progress depends on an unresolved issue. Start with one primary task in progress.

Classify each issue with one `type:` label for its primary purpose and one or more `area:` labels for the parts of Sellow it touches. For example, profile onboarding can be a single `type: feature` issue covering `area: frontend` and `area: backend`.

Give each significant issue a clear title, business context, scope, exclusions, testable acceptance criteria, technical considerations, failure cases, testing expectations and dependencies. Include a user story when it clarifies the outcome. Keep private learning notes separate.

### Definition of Ready

- [ ] The purpose, requirements and scope are clear enough to implement in one manageable change.
- [ ] Acceptance criteria are testable.
- [ ] Dependencies are identified and significant technical uncertainties addressed.
- [ ] Relevant [designs](design.md) are available.

## Implement and review

Select a ready issue, confirm the technical approach and create a short-lived branch from main. Use GitHub Flow without a long-lived development branch. Name branches by type and short description, including the issue number when available, for example `feat/12-create-user-profile` or `fix/23-prevent-duplicate-orders`.

Implement and test the change. Inspect staged changes before committing. Use Conventional Commits with an English imperative description, for example `feat(users): add profile onboarding`. Common types include `feat`, `fix`, `refactor`, `test`, `docs`, `chore` and `ci`. Keep commits cohesive, explain significant decisions in the body and exclude secrets, local settings and unrelated artifacts.

Self-review the diff and open a focused pull request against main. Link the issue, explain what changed and why, summarize decisions and tests, and identify migrations and known limitations. Include screenshots for visible changes.

Obtain a [formal review](../AGENTS.md#reviews), resolve blockers and request re-review. The assistant's verdict is separate from GitHub's native approval. After approval and required CI checks pass, squash merge, verify the result, close the issue and delete the merged remote branch. The developer owns Git, GitHub and deployment actions under the [working agreement](../AGENTS.md#ownership-and-permissions).

### Definition of Done

- [ ] Acceptance criteria are met and the change follows the [engineering standards](engineering-standards.md).
- [ ] Relevant [verification gates](quality-assurance.md#verification-gates) pass.
- [ ] Security and failure scenarios have been considered.
- [ ] Relevant documentation is current.
- [ ] Applicable UI changes have been reviewed for usability, accessibility and localization.
- [ ] Developer self-review and formal approval are complete. All blocking findings are resolved.
- [ ] The pull request is merged and the result verified.

## Release

Follow the [release roadmap](mvp.md#release-roadmap). Use semantic versions, Git tags such as `v0.1.0` and GitHub Releases. Describe delivered capabilities, significant technical changes, breaking changes and known limitations. Record deployment verification and include screenshots or demos when useful.
