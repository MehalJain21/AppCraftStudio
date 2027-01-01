# AppCraft Studio

An app builder where users design, generate, test, publish and rebuild apps without writing code.

**Live demo:** https://appcraftstudio.onrender.com

> Free hosting, so the first load can take about a minute. Please use fake data only.
> Running generated tests is switched off on the live demo for safety.

## ⭐ Rebuild Rehearsal

Replays users' old actions on a new design using fake data, then shows what will fail, why, and how to fix it.

## Features

- Register and login with JWT
- Projects with copy, delete and templates
- Teams and invites
- Data designer for tables, fields and links
- Drag and drop page builder with preview
- Code generator for backend, React and tests
- One-to-many table links and unique rules in generated apps
- Code viewer and ZIP download
- AI helper to suggest tables and explain errors (Gemini)
- One-click tests with sample data
- Publish with a live log and app link
- Version history and restore
- Dashboard for usage, activity and publish errors
- Publish runs Rebuild Rehearsal first and blocks changes that would break

## Tech Stack

- **Backend:** .NET 10 Web API, CQRS with Clean Architecture, own handlers
- **Data:** PostgreSQL, Dapper (read), EF Core (save)
- **Frontend:** React, TypeScript, Vite
- **Deployment:** Docker, Render, Neon
- **Other:** Scriban, SignalR, Gemini API, xUnit, GitHub Actions

## Run Locally

You need the .NET 10 SDK, Node.js and PostgreSQL.

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Database=appcraft;Username=postgres;Password=YOUR_PASSWORD" --project src/AppCraft.Api
dotnet user-secrets set "Jwt:Key" "A_LONG_RANDOM_KEY_OF_32_OR_MORE_CHARACTERS" --project src/AppCraft.Api
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_KEY" --project src/AppCraft.Api

dotnet tool install --global dotnet-ef
dotnet ef database update --project src/AppCraft.Infrastructure --startup-project src/AppCraft.Api

dotnet run --project src/AppCraft.Api
```

In a second terminal:

```powershell
cd client
npm install
npm run dev
```

Open http://localhost:5173

## Planned

- Many-to-many links
- Login in generated apps
- Keep the user's own code changes on rebuild