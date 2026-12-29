# Sellow

Sellow is a marketplace for Poland designed to make it easy to publish an item, find the right offer and buy from multiple sellers in one checkout.

**Status — Backend initialization.** The ASP.NET Core application
host is operational and exposes a health endpoint. Business
functionality and frontend development have not started yet.

The [first release](docs/mvp.md#identity-and-onboarding) will
cover sign-in and personal profiles in Polish and English.

The planned stack combines a .NET 10 modular monolith, PostgreSQL and a Next.js frontend. Development and testing will run locally without Docker. The demo will use simulated payments and shipping.

## Verify your development environment

Install Git and the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Choose SDK `10.0.401` or a newer stable patch in the `10.0.4xx` feature band. These checks require no Docker, database, Node.js or application secrets.

From the repository root, run the following commands in PowerShell or a shell on Linux or macOS.

```sh
git --version
dotnet --list-sdks
dotnet --version
dotnet --info
```

Check both the selected version and the configuration path. `dotnet --version` should report the highest compatible installed patch. The `global.json file` section of `dotnet --info` should point to this checkout's [global.json](global.json). A machine with one SDK can report the expected version even when the file is missing.

If the path is missing or points elsewhere, check your working directory and the filename (`global.json` has no leading dot). If resolution fails, compare the installed SDKs with the [SDK policy](docs/technology-stack.md#net-tooling-and-dependency-management). A later feature band alone, such as `10.0.5xx`, does not satisfy this policy.

### Check repository conventions

Use an editor with [EditorConfig](.editorconfig) support enabled. The following commands inspect representative paths without creating files.

```sh
git check-ignore -v --no-index -- .env src/Api/bin/Debug/example.dll web/node_modules/react/index.js
git check-attr text eol -- README.md example.cmd example.ps1
```

The first command should show a matching [.gitignore](.gitignore) rule for each path. The second should report LF for Markdown and PowerShell and CRLF for Windows batch scripts, as defined in [.gitattributes](.gitattributes).

### Pull request checks

GitHub Actions verifies pull requests targeting `main` by:

- Resolving the .NET SDK using `global.json`.
- Restoring backend dependencies.
- Building the backend solution in Release configuration.

## Run the backend

The backend uses ASP.NET Core on .NET 10. Run the following
commands from the repository root.

### Restore and build

```sh
dotnet restore backend/Sellow.slnx
dotnet build backend/Sellow.slnx --no-restore
```

### Start the application

```sh
dotnet run --project backend/src/Sellow.Api --no-build
```

The application logs its listening addresses during startup.
Use the HTTP address displayed in the terminal to verify
the application.

### Verify application health

Send a GET request to `/health`.

| Request       | Expected response       |
| ------------- | ----------------------- |
| `GET /health` | `200 OK` with `Healthy` |
| `GET /`       | `404 Not Found`         |

The health endpoint currently verifies application availability.
External dependency checks will be introduced as infrastructure
dependencies are added.

Stop the application with `Ctrl+C`.

The current backend requires no database, Docker installation
or external services.

## Explore the project

| Question                            | Start here                                                                                                                                              |
| ----------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| What will ship first?               | [MVP and release roadmap](docs/mvp.md)                                                                                                                  |
| What is the longer-term direction?  | [Product vision](docs/product-vision.md) and [design](docs/design.md)                                                                                   |
| Why these boundaries and tools?     | [Architecture](docs/architecture/README.md), [priorities](docs/architecture/quality-attributes.md) and [technology decisions](docs/technology-stack.md) |
| How are changes built and checked?  | [Workflow](docs/development-workflow.md), [engineering standards](docs/engineering-standards.md) and [quality assurance](docs/quality-assurance.md)     |
| How will the demo run?              | [Infrastructure and deployment](docs/infrastructure/deployment.md)                                                                                      |
| How do we keep these notes current? | [Documentation conventions](docs/documentation.md)                                                                                                      |
