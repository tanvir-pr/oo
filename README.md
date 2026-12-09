# oo — Exam solutions

This repository receives full ASP.NET Core lab-exam solutions.

## Student defaults

- Neptun: `C0FMUG`
- Name base: `HasanTanvir` + exam suffix from paper (e.g. `HasanTanvirASP2B`)
- Database: `ASPNET_C0FMUG`

## How to run (after a solution is pushed)

```powershell
git clone https://github.com/tanvir-pr/oo.git
cd oo
dotnet ef database update
dotnet run
```

Open Swagger (port may vary): `http://localhost:5265/swagger`

## Workflow

1. Send exam paper photo(s) to the agent.
2. Agent implements the full solution using `AGENTS.md` rules.
3. Pull/clone this repo on the lab PC and run.
