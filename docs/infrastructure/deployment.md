# Infrastructure and deployment baseline

The [CI workflow](../../.github/workflows/ci.yml) verifies
.NET SDK selection, restores backend dependencies and builds
the backend solution in Release configuration for pull requests
targeting `main`. The remaining CI and deployment capabilities
below are planned.

Shared backend build settings are defined in [Directory.Build.props](../../backend/Directory.Build.props). Compiler warnings are treated as errors by default.

Automated tests will be introduced alongside the testing infrastructure.

| Environment            | Purpose                                                                                                                                                       |
| ---------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Local                  | Run the [native development tools](../technology-stack.md#development-environment) and PostgreSQL without Docker. Start supporting services only when needed. |
| CI                     | Use GitHub Actions remote runners for [verification](../quality-assurance.md#verification-gates), disposable services and container builds.                   |
| Demo                   | Public HTTPS deployment with fictional data, sandbox payments and simulated shipping.                                                                         |
| Staging and production | Add staging when justified. Real production operations are outside the current scope.                                                                         |

## Delivery path

Build and verify changes in CI. For a release, build the ASP.NET Core and Next.js images remotely and publish immutable artifacts to GitHub Container Registry. Record image digests and deploy those exact builds. Route HTTPS through Caddy or managed ingress under one origin. Send `/api/*` and `/auth/*` to ASP.NET Core and page requests to Next.js.

Use PostgreSQL, Azure Blob Storage, Microsoft Entra External ID and Grafana Cloud as described in the [technology decisions](../technology-stack.md). Keep configuration and secrets separate by environment. Exclude production credentials from local development.

## Release checks

1. Review migrations, backup coverage, restore procedures and compatibility with the previous application version. Plan database recovery separately from image rollback.
2. Execute migrations explicitly. Check readiness, health and graceful shutdown. Verify the release's main user journey over HTTPS.
3. Record the deployed version, checks and rollback procedure. Monitor resource use, errors and cost. Scan dependencies and exercise restoration periodically.

At the first deployment, compare a Linux VPS, Azure Container Apps and managed hosting using current pricing, measured resources, worker availability and maintenance effort. Record the decision before provisioning. Introduce infrastructure as code progressively. Kubernetes is outside the MVP.
