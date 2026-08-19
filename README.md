# NetReactBoilerplate

A `.NET 10` Clean Architecture + `React 19` monorepo designed as a
**perfect local dev pipeline for opencode** — for software engineers who want
fast iteration, real type safety, and zero-friction orchestration.

## Stack at a glance

| Layer | Tech |
|---|---|
| Backend | .NET 10, C# 13, Clean Architecture + CQRS, MediatR, FluentValidation, AutoMapper, EF Core 10 |
| Database | PostgreSQL 17 in Docker (orchestrated by Aspire) |
| Auth | ASP.NET Identity + JWT (`MapIdentityApi`) |
| API docs | Scalar |
| Orchestration | .NET Aspire App Host — one `dotnet run` starts API + Postgres + Vite |
| Frontend | Vite + React 19 + TypeScript strict, TanStack Router + TanStack Query, shadcn/ui + Tailwind v3, Biome |
| Tests | NUnit + Shouldly + Moq + Respawn + Testcontainers; Playwright (acceptance); Vitest (frontend) |
| Tooling | pnpm workspace, Husky + lint-staged, dotnet format, Biome |
| AI | opencode — see `.opencode/` for agents, commands, and skills |

## Prerequisites

- Windows 11, PowerShell 5.1+
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (`10.0.201+`)
- [Node.js 20.11+](https://nodejs.org/)
- [pnpm](https://pnpm.io/) — `npm install -g pnpm`
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for PostgreSQL via Aspire)

## Quick start

```powershell
# Clone (once published)
git clone <repo-url> NetReactBoilerplate
cd NetReactBoilerplate

# Install everything (root + workspace packages)
pnpm install

# Build the .NET side
dotnet build NetReactBoilerplate.slnx

# Run the full stack: API + Postgres + Vite dev server
dotnet run --project src\AppHost
```

When the App Host is up, it prints three URLs:

- **Web (React + Vite)**: <http://localhost:5173>
- **API (Scalar docs)**: see the Aspire dashboard
- **Aspire Dashboard**: <http://localhost:15000>

Default credentials (seeded on first start): `administrator@localhost` / `Administrator1!`

## Daily commands

| Task | Command |
|---|---|
| Run the full app | `dotnet run --project src\AppHost` |
| Build everything | `dotnet build NetReactBoilerplate.slnx && pnpm -r build` |
| Type-check | `dotnet build --no-restore -p:TreatWarningsAsErrors=true` and `pnpm -r typecheck` |
| Format all | `pnpm format && dotnet format NetReactBoilerplate.slnx` |
| Run .NET tests | `dotnet test` |
| Run frontend tests | `pnpm test` |
| Run E2E (Playwright) | `dotnet test tests\Web.AcceptanceTests` |
| Add EF migration | see `/db-migrate` in opencode |

## Project layout

```
.
├── .opencode/                   # opencode configuration
│   ├── agents/                  #   6 specialist agents
│   ├── commands/                #  10 slash commands
│   └── skills/                  #   2 stack skills (dotnet-clean-arch, react-tanstack)
├── .husky/                      # Pre-commit hooks
├── src/
│   ├── AppHost/                 # Aspire orchestrator
│   ├── ServiceDefaults/         # Shared Aspire service config
│   ├── Domain/                  # Entities, value objects, events
│   ├── Application/             # CQRS, MediatR, validators, behaviours
│   ├── Infrastructure/          # EF Core, Identity, JWT, interceptors
│   ├── Shared/                  # Constants shared between AppHost and Web
│   └── Web/                     # Minimal API endpoints + auth + Scalar
│       └── ClientApp/           # Vite + React frontend
├── tests/                       # Unit, functional, integration, acceptance
├── Directory.Build.props        # Common MSBuild properties
├── Directory.Packages.props     # Centralized NuGet versions
├── NetReactBoilerplate.slnx     # Solution
├── NuGet.config                 # Source mapping
├── global.json                  # SDK pinning
├── package.json                 # pnpm workspace root + scripts + lint-staged
├── pnpm-workspace.yaml
├── biome.json                   # Frontend lint/format config
└── opencode.jsonc               # opencode project config
```

## opencode configuration

The `.opencode/` directory ships with everything tuned for this stack:

- **Agents** (`.opencode/agents/`):
  - `backend-dev` — .NET Clean Architecture + CQRS
  - `frontend-dev` — Vite + React 19 + TanStack + shadcn
  - `fullstack-dev` — contract-first feature work
  - `code-reviewer` — read-only review
  - `db-migrator` — EF Core migrations
  - `docs-writer` — README, ADRs

- **Commands** (`.opencode/commands/`):
  - `/new-feature`, `/new-entity`, `/new-endpoint`
  - `/db-migrate`, `/run-tests`, `/format`, `/typecheck`
  - `/run-app`, `/e2e`, `/review`

- **Skills** (`.opencode/skills/`):
  - `dotnet-clean-arch` — full-stack .NET patterns
  - `react-tanstack` — React 19 + TanStack + shadcn patterns

## Conventions

### Backend
- `Domain` has **no** project references.
- `Application` depends only on `Domain`.
- `Infrastructure` depends on `Application`; `Web` depends on `Application + Infrastructure`.
- Centralized package versions in `Directory.Packages.props`. Never hardcode versions in `.csproj`.
- Every endpoint is a minimal API group implementing `IEndpointGroup`.
- Commands/queries are single records with FluentValidation validators.
- Use the `Result` model in `Application/Common/Models` for command results.

### Frontend
- One feature per folder: `src/features/<name>/{components,hooks,api,types}.ts`.
- All data fetching goes through TanStack Query.
- All routes go through TanStack Router code-gen.
- Use shadcn primitives; no hand-rolled UI.
- Tailwind only; no inline styles or CSS modules.
- Path alias `@/` for imports from `src/`.

## License

MIT (or whatever you choose — this is a template).
