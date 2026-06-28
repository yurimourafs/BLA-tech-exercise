# Task Manager - Technical Assessment

An enterprise-grade Task Management application built using state-of-the-art architectures, strictly adhering to Clean Architecture principles on the backend and Functional Reactive paradigms on the frontend.

## 🚀 Architectural Decisions & Technical Stack

### Backend (.NET 9 Minimal APIs)
- **Domain-Driven Design (DDD) & Clean Architecture:** Complete separation of concerns across Domain, Application, Infrastructure, and API layers to safeguard enterprise business rules.
- **CQRS Pattern with MediatR:** Decoupled write commands from read queries, leveraging a unified pipeline.
- **FluentValidation Pipeline Behaviors:** Automatic request model metadata validation before triggering handlers, returning consistent early failures.
- **Secure Multitenant Operations:** Embedded server-side identity validation (`UnauthorizedException`) preventing cross-user data tampering on detail lookups, updates, or deletions.
- **Automated Infrastructure Boot:** Extension methods applied during application startup (`ApplyPendingMigrations`) with a structural retry loop constraint loop to orchestrate seamless database container synchronization.

### Frontend (Angular 21 + PrimeNG v21)
- **Modern Change Detection via Signals:** Dropped complex zone change detection computations in favor of explicit reactive Angular Signals and the functional `@ngrx/signals` store engine.
- **Single File Components Design:** Inline CSS styling, modern HTML element structures, and component logit scripts combined to optimize cohesion and reduce boilerplate abas.
- **Performance Seeding UI Elements:** Seamless multi-tenant data binding utilizing the native `p-autoComplete` component coupled with server-side text filtering endpoints for efficient assignment actions.
- **Zero Warnings Console Baseline:** Clean template data projection, complete package optimization pruning unused animation modules, and forced static absolute references preventing root URL refresh breakages.

### Testing & Infrastructure Layer
- **Isolated Unit Testing Framework:** High-coverage suite using **xUnit, Moq, and FluentAssertions**. Zero external reliance on physical or In-Memory DB contexts by mocking downstream repository contract trees.
- **Docker Orchestration:** Fully containerized setup linking isolated database partitions, ASP.NET Core environments, and optimized server configurations with single-command deploy execution.

## 🛠️ Prerequisites & Local Setup

To run, build, or test this solution locally without using containers, ensure you have the following software dependencies installed on your machine:

- **.NET 9 SDK** (v9.0.100 or higher)
- **Node.js** (v20.x or higher) & **Angular CLI** (v19.x / v21.x)
- **SQL Server LocalDB** or a physical accessible instance

---

## 🧪 Automated Unit Testing (CLI Execution)

The solution features a high-coverage test suite built around **xUnit**, **Moq**, and **FluentAssertions**. Because all data access and unit-of-work abstractions are strictly mocked out, these tests run entirely in-memory with zero reliance on physical databases or In-Memory database providers.

To execute the entire test suite and verify that all business pipelines, multi-tenant safety guards, and request constraints are fully passing, open your terminal at the solution root directory and run:

```bash
# Restores dependencies, compiles the suite, and executes all unit tests
dotnet test
```

To run tests with a detailed summary output directly in the console, use:
```bash
dotnet test --logger "console;verbosity=detailed"
```

---

## 🐳 Containerized Environment Deployment (Docker)

The application is completely containerized and prepared for a seamless, plug-and-play evaluation deployment using Docker Compose. The environment orchestrates the SQL Server container, the ASP.NET Core Web API, and the Angular UI dashboard inside an isolated network footprint.

### 🚀 Booting the Entire Ecosystem

Before running the commands, ensure that **Docker Desktop** is open and actively running on your operating system.

1. Open your terminal at the root directory of the repository (where the `docker-compose.yml` file is located).
2. Execute the following command to force a fresh build of the local projects and fire up the containers:

```bash
# Builds local images and launches all services in the foreground
docker compose up --build
```

*(Optional)* If you prefer to launch the containers in the background and free up your active terminal window, append the detached flag `-d`:
```bash
docker compose up --build -d
```

### ⚙️ Automated Seeding & Availability
- Upon container boot, the API automatically triggers an internal migration extension method (`ApplyPendingMigrations`). It features an embedded retry loop to gracefully wait for the SQL Server instance to become ready before attempting to migrate and seed the schema.
- The database configuration comes pre-seeded with **20 unique user records** and **30 randomized task items** mapped deterministically to a default profile, allowing immediate pagination and filtering verification.

### 🛑 Tearing Down the Environment

To stop the running application ecosystem and cleanly remove all active context containers from your system's network space, execute:

```bash
docker compose down
```
