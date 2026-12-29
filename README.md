# UrbanApi · Citizen service requests for city halls (.NET 8)

> **Portfolio case** by [Victor Tavares](https://github.com/tavares51) · Backend developer (C#/.NET & Python) · Available for freelance and remote contracts
> 🇧🇷 [Resumo em português](#-resumo-em-português)

A REST API for municipal service requests: citizens open tickets (a broken streetlight, a pothole, garbage collection), each ticket is routed to a city department, staff move it through a status workflow, and managers follow it all on KPI endpoints.

---

## What it does

| Area | Features |
| --- | --- |
| **Tickets** (`/api/Chamado`) | Create, edit, delete, list all or by citizen, change status with history |
| **Status workflow** | Draft → Pending → In progress → Resolved / Cancelled, every change recorded in `HistoricoStatus` |
| **Departments** (`/api/Setor`) | Create departments, assign a head, add staff members |
| **Categories** (`/api/Categoria`) | Ticket categories and severity levels |
| **Users & roles** (`/api/Usuario`) | Admin, manager, staff and citizen profiles, login, lookup by document number |
| **KPIs** (`/api/kpis/Kpi`) | Tickets by status, by severity and by category, top 5 citizens by number of tickets |

## Architecture

```mermaid
flowchart LR
    C[Citizen app / admin panel] --> CT[Controllers]
    CT --> S[Services<br/>workflow rules, KPIs]
    S --> R[Repositories<br/>EF Core]
    R --> DB[(PostgreSQL)]
```

```
UrbanApi/
├── Controllers/    HTTP endpoints per resource
├── Services/       business rules (ticket workflow, KPI aggregation)
├── Repositories/   data access with Entity Framework Core
├── DTOs/           input/output contracts and mappers
├── Models/         domain entities (Chamado, Setor, Categoria, Usuario, HistoricoStatus)
└── Utils/          enums for status, severity and roles
```

## Tech stack

C# · .NET 8 · ASP.NET Core Web API · Entity Framework Core · PostgreSQL (Npgsql) · Swagger / OpenAPI · Docker

## Run it

```bash
# 1. Point the API to your Postgres (never commit real credentials)
dotnet user-secrets --project UrbanApi set "ConnectionStrings:DefaultConnection" \
  "Host=localhost;Port=5432;Database=urbanapi;Username=postgres;Password=postgres"
# or: export ConnectionStrings__DefaultConnection="..."

# 2. Create the database
dotnet tool restore
dotnet ef database update --project UrbanApi

# 3. Start
dotnet run --project UrbanApi    # Swagger UI at /swagger
```

Docker: `docker build -f UrbanApi/Dockerfile -t urbanapi . && docker run -p 8080:8080 -e ConnectionStrings__DefaultConnection="..." urbanapi`

## What this case demonstrates

- Modeling a **public-sector workflow** (tickets, departments, roles, audit history), the same kind of domain I worked on in projects for DETRAN-SP.
- **Clean layering** in ASP.NET Core with dependency injection, DTOs and repositories.
- **Management reporting** built into the API, ready to feed a dashboard.

---

## 🇧🇷 Resumo em português

API em **.NET 8** para **chamados de zeladoria urbana**: o munícipe abre um chamado (iluminação, buraco, coleta), ele é direcionado ao setor responsável, a equipe atualiza o status com histórico e a gestão acompanha indicadores por status, gravidade e categoria. Arquitetura em camadas com Entity Framework Core, PostgreSQL e Swagger.

---

## Work with me · Trabalhe comigo

I build backend systems and integrations for companies and public-sector projects in Brazil and abroad. **Need a system like this?**

📧 [vhstavares@gmail.com](mailto:vhstavares@gmail.com) · 💼 [LinkedIn](https://www.linkedin.com/in/victor-hugo-soares-tavares-642255160/) · 🌐 [V2 Aliança](https://v2alianca.com.br/quem-somos)
