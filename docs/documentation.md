# Documentation conventions

Write in English. Help contributors reproduce the work, reviewers evaluate decisions and future sessions resume from verified progress. Label proposals and separate planned capabilities from delivered ones.

- Keep the [README](../README.md) current. As features ship, include verified setup and test commands, CI status, limitations, screenshots and a working demo link. Keep private learning notes and credentials out of public documents.
- Update the relevant source document with each change. Link to it from other guides. Add CONTRIBUTING.md, CHANGELOG.md, a domain glossary, module notes, setup, troubleshooting and operations guides when there is concrete material to share.
- Record significant choices in numbered [architecture decision records](architecture/decisions/). Include a title, status, context, alternatives, decision, consequences and reconsideration criteria. Preserve superseded decisions and link to their successors.
- Use version-controlled Mermaid diagrams. Follow C4 for system context, containers and components. Use sequence, state and entity relationship diagrams where they clarify workflows, lifecycles or data relationships.
- Publish case studies under `docs/case-studies/` when evidence exists. Explain the problem, constraints, alternatives, implementation, verification, measured results, limitations and lessons. Include reproducible comparisons for performance claims.
