# Tomei

> **"Tomei o remédio?"** (Portuguese for *"Did I take my medicine?"*) — medication treatment tracking: doses, schedule, stock and refill forecast.

🇧🇷 [Leia em português](README.md)

![status](https://img.shields.io/badge/status-in%20development-yellow) ![.NET 10](https://img.shields.io/badge/.NET-10-512BD4) ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1) ![React](https://img.shields.io/badge/React-19-61DAFB) ![MCP](https://img.shields.io/badge/MCP-server-black)

## The problem

People on injectable medication drawn from a **vial with a syringe** often track everything by hand, in a spreadsheet or a notes app: when each dose is due, how much to inject, how many units to draw on the syringe, how much is left in each vial and when to buy more.

Manual tracking fails in predictable ways:

- **Mixed units.** The dose is prescribed in mg, the vial is measured in mL and the syringe is marked in units. In the notes, all three become "a number".
- **A balance that stops adding up.** The leftover is subtracted by hand after every dose; forget to log one purchase and the math goes wrong without anyone noticing.
- **The same conversion, every time.** mg → mL → syringe units, rounded to the nearest syringe mark.

## What Tomei does

- **On dose day:** shows how much to inject in mg, mL and syringe units, with the step-by-step calculation, and logs the dose with one tap ("Tomei").
- **Schedule:** builds the upcoming doses from the regimens the user entered and flags late or early doses.
- **Stock is calculated, never typed:** each vial's leftover comes from the logged purchases and doses.
- **Refill forecast and cost:** when the stock runs out, when to buy, and the cost of each dose.
- **Fully configurable:** medication, brand, vial (mg, mL, concentration from the label) and syringe (U-100, U-40...) come from the user's settings, never from hard-coded values.
- **AI integration:** an [MCP](https://modelcontextprotocol.io) server lets you query and log doses through Claude ("when do I need to buy the next vial?").

> ⚠️ **Health notice.** Tomei only records and calculates from the values the user enters (prescribed dose, vial concentration, syringe). **It never recommends a dose and is not a substitute for medical advice.** Every dose calculation is unit-tested, shows its math and warns when the volume does not land on a syringe mark.

## Stack

| Layer | Technology |
| --- | --- |
| API | .NET 10, ASP.NET Core, EF Core, OpenAPI |
| Database | PostgreSQL |
| Tests | xUnit, WebApplicationFactory, Testcontainers |
| Front end | React 19, TypeScript, Vite, TanStack Query, Zod — mobile-first PWA |
| Front-end SDK | Kubb, generated from the OpenAPI document |
| AI | MCP server built with the official C# SDK |
| Infra | Docker Compose, GitHub Actions |

## Architecture

```
web (PWA) ──SDK generated from OpenAPI──▶ Tomei.Api ──▶ Tomei.Domain
                                              │
Tomei.Mcp (Claude) ──────── HTTP ─────────────┤
                                              ▼
                                          PostgreSQL
```

- **`Tomei.Domain`** has no dependencies: entities, unit-aware value objects (mg, mL, syringe units) and the business rules, tested without a database or HTTP.
- **`Tomei.Api`** is organized by feature, with one class per use case and EF Core's `DbContext` used directly.
- **`Tomei.Mcp`** is just another API client, so the rules live in one place.

Architecture decision records, including the rejected alternatives, are in [`docs/decisoes/`](docs/decisoes/) (in Portuguese).

## Roadmap

| Phase | Deliverable | Status |
| --- | --- | --- |
| 0 | Environment, repository and project setup | 🟡 in progress |
| 1 | Core: tested domain, REST API, PostgreSQL, CI | ⚪ |
| 2 | MCP server — `v0.1.0` | ⚪ |
| 3 | PWA, authentication and deployment — `v0.2.0` | ⚪ |
| 4 | Reminders, weight chart, RAG over the package insert | ⚪ |

Detailed plan in [`docs/PLANO.md`](docs/PLANO.md) (in Portuguese) and progress on the [project board](https://github.com/users/LucasFreitass/projects/1).

## Running locally

Coming with Phase 1 (`docker compose up -d` for PostgreSQL, `dotnet run` for the API).

## How it is built

Every task is an issue with acceptance criteria. Work happens on short-lived branches and reaches `main` through pull requests with CI and squash merge (GitHub Flow). Commits follow [Conventional Commits](https://www.conventionalcommits.org/).

## License

[MIT](LICENSE)

---

Built by [Lucas Freitas](https://www.linkedin.com/in/lucas-rfreitas).
