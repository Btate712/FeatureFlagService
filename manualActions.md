# Manual Actions Checklist

Steps that must be taken by a developer manually. Complete these in order on a new machine or when setting up the project for the first time.

---

## One-Time Machine Setup

- [x] Install .NET 10 SDK
  - macOS: `brew install dotnet` or download from https://dotnet.microsoft.com/download
  - Windows: `winget install Microsoft.DotNet.SDK.10`
  - Verify: `dotnet --version` should print `10.0.x`

- [x] Install Docker Desktop
  - Download from https://www.docker.com/products/docker-desktop
  - Verify: `docker --version` and `docker compose version`

- [x] Install the EF Core CLI tool
  ```bash
  dotnet tool install --global dotnet-ef
  ```
  - Verify: `dotnet ef --version` should print `10.0.x`
  - If already installed and outdated: `dotnet tool update --global dotnet-ef`

---

## One-Time Repository Setup

- [x] Clone the repository
  ```bash
  git clone https://github.com/Btate712/FeatureFlagService.git
  cd FeatureFlagService
  ```

- [x] Restore NuGet packages
  ```bash
  dotnet restore FeatureFlagService.slnx
  ```

- [x] Initialize user secrets for the API project
  ```bash
  dotnet user-secrets init --project src/FeatureFlagService.Api
  ```

- [x] Set the local database connection string via user secrets
  ```bash
  dotnet user-secrets set "ConnectionStrings:DefaultConnection" \
    "Host=localhost;Port=5432;Database=featureflags;Username=postgres;Password=postgres" \
    --project src/FeatureFlagService.Api
  ```
  > Note: The `appsettings.Development.json` already contains this value for convenience.
  > Use user secrets to override it with a non-default password if desired.

---

## Running Locally

- [x] Start the local Postgres database
  ```bash
  docker compose up -d postgres
  ```

- [x] Run the API (auto-migrates the database on first start in Development mode)
  ```bash
  dotnet run --project src/FeatureFlagService.Api
  ```

- [x] Verify the health endpoint responds
  ```bash
  curl http://localhost:5169/health
  # Expected: {"status":"Healthy"}
  ```

- [ ] Alternatively, start both Postgres and the API in Docker
  ```bash
  docker compose up
  # API available at http://localhost:8080/health
  ```

---

## Running Tests

- [x] Run all tests (Testcontainers pulls `postgres:16-alpine` automatically)
  ```bash
  dotnet test FeatureFlagService.slnx
  ```

- [ ] Run unit tests only
  ```bash
  dotnet test tests/FeatureFlagService.UnitTests
  ```

- [ ] Run integration tests only
  ```bash
  dotnet test tests/FeatureFlagService.IntegrationTests
  ```

---

## GitHub Repository Setup (do once, in GitHub UI)

- [x] Push the `main` branch to GitHub (if not already done)
  ```bash
  git push -u origin main
  ```

- [x] Enable branch protection on `main`
  1. Go to **Settings > Branches > Branch protection rules**
  2. Click **Add rule**
  3. Branch name pattern: `main`
  4. Enable: **Require a pull request before merging**
  5. Enable: **Require status checks to pass before merging**
  6. Search for and add required status check: `Build and Test`
  7. Enable: **Require branches to be up to date before merging**
  8. Click **Save changes**

---

## Azure Setup (deferred — not needed for local development)

These steps are required before deploying to Azure. They are out of scope for the initial walking skeleton.

- [ ] Create an Azure subscription and resource group
- [ ] Create an Azure Key Vault instance
- [ ] Create an Azure App Service or Container App
- [ ] Assign a managed identity to the app service
- [ ] Grant the managed identity the **Key Vault Secrets User** role on the Key Vault
- [ ] Add the production connection string to Key Vault as secret `ConnectionStrings--DefaultConnection`
- [ ] Configure the app service to read secrets from Key Vault

---

## EF Core Migrations (reference)

These commands are run by Claude Code during development. Listed here for reference.

- Add a new migration:
  ```bash
  dotnet ef migrations add <MigrationName> \
    --project src/FeatureFlagService.Infrastructure \
    --startup-project src/FeatureFlagService.Api \
    --output-dir Migrations
  ```

- Apply pending migrations to the local database:
  ```bash
  dotnet ef database update \
    --project src/FeatureFlagService.Infrastructure \
    --startup-project src/FeatureFlagService.Api
  ```
