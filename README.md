# Clay & Fire Studio — .NET Aspire Workshop

A hands-on workshop project demonstrating how **.NET Aspire** makes it easy to run a distributed application locally with lightweight dependencies and deploy the same code to the cloud with production-grade infrastructure — with minimal changes.

The example app is **Clay & Fire Studio**, a management system for a public pottery studio where artists track their pieces, log kiln firings, upload photos, and get notified when their work is ready to pick up.

---

## What You'll Learn

- How Aspire's **AppHost** describes your entire service topology in one file
- How **service discovery** works between a Blazor frontend and a .NET API
- How **local dependencies** (SQLite, Azurite) swap for **cloud resources** (Azure SQL, Azure Blob Storage) with a single line of code
- How **ASP.NET Core Identity** integrates with a Blazor Server app
- How to write **end-to-end Playwright tests** that spin up the full Aspire stack automatically

---

## Prerequisites

Install all of the following before the workshop.

### 1 — .NET 10 SDK

Download from [dot.net](https://dotnet.microsoft.com/download/dotnet/10.0).

Verify:
```bash
dotnet --version
# should show 10.x.x
```

### 2 — EF Core CLI Tools

```bash
dotnet tool install --global dotnet-ef
```

Verify:
```bash
dotnet ef --version
```

### 3 — Docker Desktop

Required for **step5** onwards (Azurite storage emulator) and the `main` branch (SQL Server container). Install from [docker.com](https://www.docker.com/products/docker-desktop/).

- **Windows**: Docker Desktop for Windows
- **Mac**: Docker Desktop for Mac

Make sure Docker is running before starting the AppHost on those branches.

### 4 — A Code Editor

Any of the following work well:

| Editor | Notes |
|--------|-------|
| **Visual Studio 2022** (v17.9+) | Best Aspire dashboard integration; free Community edition works |
| **VS Code** | Install the [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) extension |
| **JetBrains Rider** | Full support from Rider 2024.1+ |

---

## Getting Started

### Clone the repository

```bash
git clone <repo-url>
cd AspirePottery
```

### Check out the first branch

```bash
git checkout step1
```

### Restore and build

```bash
dotnet restore
dotnet build
```

---

## Running the App

The **AppHost** project is the single entry point. It starts all services, wires up dependencies, and opens the Aspire dashboard.

### From the command line

```bash
dotnet run --project AspirePottery.AppHost
```

The Aspire dashboard opens automatically. From there, click the URL next to the **webfrontend** resource to open the app.

### From Visual Studio

1. Set `AspirePottery.AppHost` as the startup project (right-click → Set as Startup Project)
2. Press **F5**

### From VS Code

Open the Run & Debug panel (`Ctrl+Shift+D` / `Cmd+Shift+D`), select **Run AppHost**, and press **F5**.

Or use the integrated terminal:
```bash
dotnet run --project AspirePottery.AppHost
```

### From JetBrains Rider

1. Open `AspirePottery.sln`
2. Select `AspirePottery.AppHost` in the run configuration dropdown
3. Press **Shift+F10**

---

## Demo Login

A demo account is seeded automatically on first startup:

| Field | Value |
|-------|-------|
| Email | `demo@clayandfirestudio.com` |
| Password | `demo123` |

---

## Workshop Branches

Work through the branches in order. Each one builds on the previous.

---

### `step1` — Aspire Scaffold + Pottery Features

The foundation. A working Aspire application with a split frontend/backend architecture and a real database.

**What's here:**
- .NET Aspire AppHost, ServiceDefaults, ApiService (REST API), and Blazor Web frontend
- Pottery inventory and kiln firing log — full CRUD
- EF Core with SQLite — just a file, no infrastructure to set up
- Seed data that populates automatically on first run
- Service discovery: Blazor frontend calls the API using `https+http://apiservice`

**Key files to explore:**
- `AspirePottery.AppHost/AppHost.cs` — the entire topology in ~15 lines
- `AspirePottery.ApiService/Program.cs` — minimal API endpoints
- `AspirePottery.Web/PotteryApiClient.cs` — typed HTTP client using service discovery
- `AspirePottery.ServiceDefaults/Extensions.cs` — OpenTelemetry and health checks, wired once

**Docker required:** No

```bash
git checkout step1
dotnet run --project AspirePottery.AppHost
```

---

### `step2` — Authentication

Adds user login and access control.

**What's added:**
- ASP.NET Core Identity with its own SQLite database (`identity.db`)
- Login and registration pages (Razor Pages — not Blazor, for an important reason)
- All pottery and kiln pages protected with `[Authorize]`
- Home page shows a login prompt for anonymous visitors and the studio dashboard when signed in
- Demo account seeded automatically

> **Why Razor Pages for login?**  
> Setting an auth cookie requires a real HTTP response. The Blazor SignalR circuit can't issue one — so login and logout live in traditional Razor Pages outside the Blazor component tree.

**Key files to explore:**
- `AspirePottery.Web/Pages/Account/` — Login, Register, Logout
- `AspirePottery.Web/Data/ApplicationDbContext.cs` and `IdentitySeeder.cs`
- `AspirePottery.Web/Components/Routes.razor` — `AuthorizeRouteView` + `RedirectToLogin`
- `AspirePottery.AppHost/AppHost.cs` — `identity-db` wired to the Web project

**Docker required:** No

```bash
git checkout step2
dotnet run --project AspirePottery.AppHost
```

---

### `step3` — Automated UI Tests

Adds a Playwright test that logs in and verifies the pottery list — driven by a real browser against the full running stack.

**What's added:**
- `AspirePottery.Tests` project using `Aspire.Hosting.Testing`
- The entire Aspire app (API + Web + databases) starts automatically inside the test run
- Isolated test databases so tests never touch development data
- `appsettings.json` controls `Headless` and `SlowMo` — no code changes needed to watch the browser

**One-time setup — install Playwright browsers:**

On **Windows** (PowerShell):
```powershell
dotnet build
pwsh AspirePottery.Tests/bin/Debug/net10.0/playwright.ps1 install chromium
```

On **Mac/Linux** (bash):
```bash
dotnet build
bash AspirePottery.Tests/bin/Debug/net10.0/playwright.sh install chromium
```

**Run the tests:**
```bash
dotnet test AspirePottery.Tests
```

**Watch the browser run (useful during development):**

Edit `AspirePottery.Tests/appsettings.json`:
```json
{
  "PlaywrightOptions": {
    "Headless": false,
    "SlowMo": 1000
  }
}
```

**Docker required:** No

```bash
git checkout step3
dotnet run --project AspirePottery.AppHost
```

---

### `step4` — SMS Notifications

Adds a notification when a piece comes out of the kiln, demonstrating a clean service abstraction that swaps between local and production implementations.

**What's added:**
- `ReadyForPickup` status between `Fired` and `Complete`
- **"Out of Kiln"** button on the pottery list for `Fired` pieces
- `ContactPhone` field on each pottery piece
- `ISmsService` with two implementations:
  - `ConsoleSmsService` — logs to the Aspire dashboard (no phone or account needed locally)
  - `TwilioSmsService` — a ready-to-wire stub for production
- The API detects the `Fired → ReadyForPickup` transition and sends the notification only once

> **Locally**, "SMS" messages appear in the Aspire dashboard log stream in real time.  
> **In production**, set `Sms:AccountSid`, `Sms:AuthToken`, and `Sms:FromNumber` in your configuration — the Twilio implementation is registered automatically. No code changes required.

**Key files to explore:**
- `AspirePottery.ApiService/Sms/ISmsService.cs`
- `AspirePottery.ApiService/Sms/ConsoleSmsService.cs` and `TwilioSmsService.cs`
- The `MapPut("/pottery/{id:int}")` endpoint in `AspirePottery.ApiService/Program.cs`

**Docker required:** No

```bash
git checkout step4
dotnet run --project AspirePottery.AppHost
```

---

### `step5` — Photo Storage

Adds photo upload and display using Azure Blob Storage, with Azurite running automatically in Docker for local development.

**What's added:**
- Photo upload and thumbnail display for each pottery piece
- Azurite (Azure Storage emulator) starts automatically in Docker when you run the AppHost
- Azure Blob Storage used in the cloud with no code changes
- A picture proxy endpoint in the Web project — the browser fetches images through the Web host, never connecting to storage directly

**The entire local/cloud difference:**
```csharp
var storage = builder.AddAzureStorage("storage");
if (builder.ExecutionContext.IsRunMode)
    storage.RunAsEmulator(); // ← remove this line to use real Azure Blob Storage
```

**Browsing local files:**  
Install [Azure Storage Explorer](https://storageexplorer.com/) (free) and connect to the local emulator to browse uploaded images. The Aspire dashboard shows the Azurite container as a running resource.

**Key files to explore:**
- `AspirePottery.AppHost/AppHost.cs` — `AddAzureStorage` + `RunAsEmulator`
- `AspirePottery.ApiService/Program.cs` — upload, download, and delete endpoints
- `AspirePottery.Web/Program.cs` — `/pictures/{id}` proxy endpoint

**Docker required:** Yes (for Azurite). Docker will pull the Azurite image on first run.

```bash
git checkout step5
dotnet run --project AspirePottery.AppHost
```

---

### `main` — SQL Server & The Full Cloud Story

Replaces SQLite with SQL Server (container locally, Azure SQL in the cloud), completing the Aspire local→cloud swap story for all dependencies. Also includes the workshop slide deck.

**What's added:**
- SQL Server runs in a Docker container locally via `RunAsContainer()`
- Azure SQL is provisioned automatically by `azd up` when deploying to the cloud
- Both pottery and identity databases follow the same pattern
- `WaitFor()` ensures services don't start until SQL Server is healthy

**The complete picture:**

| Dependency | Local | Cloud |
|---|---|---|
| Pottery DB | SQL Server container | Azure SQL |
| Identity DB | SQL Server container | Azure SQL |
| Blob storage | Azurite container | Azure Blob Storage |
| SMS | Logs to dashboard | Twilio |
| App code | Unchanged | Unchanged |

**Docker required:** Yes (SQL Server image is ~1.5 GB — allow time for first pull).

```bash
git checkout main
dotnet run --project AspirePottery.AppHost
```

---

## Project Structure

```
AspirePottery/
├── AspirePottery.AppHost/          # Aspire orchestrator — always the entry point
│   └── AppHost.cs                  # Full topology declared here
├── AspirePottery.ServiceDefaults/  # Shared OpenTelemetry, health checks, resilience
├── AspirePottery.ApiService/       # .NET minimal API + EF Core + blob storage
│   ├── Data/                       # Models, DbContext, migrations, seeder
│   └── Sms/                        # ISmsService + implementations
├── AspirePottery.Web/              # Blazor Server frontend
│   ├── Components/Pages/           # Pottery and Kiln Blazor pages
│   ├── Pages/Account/              # Login & Register (Razor Pages)
│   └── Data/                       # Identity DbContext and seeder
├── AspirePottery.Tests/            # Playwright end-to-end tests
└── AspireWorkshop.pptx             # Workshop slide deck (main branch only)
```

---

## Resetting to a Clean State

To start fresh and re-run the seed data, delete the SQLite database files (step1–step5):

**Windows (PowerShell):**
```powershell
Get-ChildItem -Recurse -Include *.db,*.db-shm,*.db-wal | Remove-Item
```

**Mac/Linux:**
```bash
find . -name "*.db" -o -name "*.db-shm" -o -name "*.db-wal" | xargs rm -f
```

On next startup, EF Core migrations run automatically and seed data is re-inserted.

---

## Useful Commands

```bash
# Run the full app
dotnet run --project AspirePottery.AppHost

# Run end-to-end tests
dotnet test AspirePottery.Tests

# Add a new EF Core migration (pottery data)
dotnet ef migrations add <Name> --project AspirePottery.ApiService

# Add a new EF Core migration (Identity / Web)
dotnet ef migrations add <Name> --project AspirePottery.Web --context ApplicationDbContext
```

---

## Resources

- [.NET Aspire documentation](https://learn.microsoft.com/dotnet/aspire)
- [Aspire samples on GitHub](https://github.com/dotnet/aspire-samples)
- [Playwright for .NET](https://playwright.dev/dotnet/)
- [Azure Storage Explorer](https://storageexplorer.com/)
