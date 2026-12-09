# ASP.NET Lab Exam — Agent Instructions

When the user sends **exam paper photo(s)** (or PDF), solve the **full practical exam** and put a **complete runnable Web API project** in this repository (`https://github.com/tanvir-pr/oo`).

## Fixed student identity (unless user overrides)

- **Neptun code:** `C0FMUG`
- **Project / solution name format:** `LastnameFirstname` + exam suffix from the paper  
  - Example Group B: `HasanTanvirASP2B`  
  - Always use the **exact suffix from the exam sheet** (`ASP2B`, `ASPZH`, etc.)
- **Database name:** `ASPNET_C0FMUG`
- Prefer name **`HasanTanvir`** + required suffix from the paper.

## Non-negotiable exam rules

1. Use **ASP.NET Core Web API** template.
2. Framework **.NET 10.0**.
3. Database: **PostgreSQL** + **EF Core Code First**.
4. NuGet packages version **10.x** (Npgsql.EF, EF Design, EF Tools, Swashbuckle).
5. **Exact class/method/property names** from the paper (case sensitive). Wrong names = lost points.
6. Project + solution name must match the paper format (case sensitive, no accents).
7. **Zero compile errors**. Syntax errors = 0 points.
8. Include `.sln`, `.csproj`, `Migrations/`, Swagger setup, seed data, DTOs, controller attributes.

## Standard build order (always)

1. Create solution/project with the required name.
2. Install NuGet packages (v10).
3. Folders: `Models`, `Data`, `DTOs`, `Controllers`.
4. Entity models with constraints (Data Annotations and/or Fluent API — **follow the paper**).
5. `*DbContext` + relationships + seed (counts/ranges from paper).
6. `appsettings.json` connection string:  
   `Host=localhost;Port=5432;Database=ASPNET_C0FMUG;Username=postgres;Password=pass`  
   (If local Postgres uses another port like 5433, still keep paper-default 5432 in submitted code unless paper says otherwise; document in README if needed.)
7. `Program.cs`: DbContext + Swagger in Development.
8. `Add-Migration InitialCreate` (commit Migration files).
9. DTOs exactly as named in the paper.
10. Controller with DI of DbContext; endpoints + attributes exactly as required (Produces, ProducesResponseType, Consumes, 200/201/400/404).
11. Put Summary/custom routes **before** `{id}` routes when relevant.
12. Build must succeed. Push all source + migrations to this repo. Exclude `bin/`, `obj/`, `.vs/`.

## Pattern reminder (entities change, structure stays)

Typical paper structure:

- 2 related entities (parent–child, FK)
- DbContext + seed
- Connection string + migration
- Swagger
- Controller: `GetAll`, `GetById`, often `POST Create`, often a summary/aggregate endpoint
- Response DTOs + request DTO with validation
- Attributes for JSON + status codes

Replace names/fields/logic from the **photo**, keep this architecture.

## When user only sends pictures

1. Read every page of the exam carefully.
2. Extract: project name rule, entities, constraints, seed rules, endpoints, DTO names, attributes, points.
3. Implement the **entire** assignment, not partial.
4. Commit with a clear message (e.g. `Solve Group B property exam`).
5. Ensure repo root contains the solution (`.sln` at root or one clean project folder).
6. Reply with: project name, how to run (`dotnet ef database update`, `dotnet run`, swagger URL), and any assumptions.

## Do NOT

- Invent different class/method names than the paper.
- Leave WeatherForecast as the only API.
- Skip migrations, seed, Swagger, or attributes.
- Commit secrets beyond the placeholder connection string pattern required by the course.
- Stop after models only — deliver the full scored solution.
