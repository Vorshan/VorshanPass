# Local Development


### Automated Script (Recommended)

The `start.sh` script at the project root starts both the backend and frontend in a single step. Make it executable and run it.

The script starts:
- **Backend:** `dotnet run` in `Backend/VorshanPass.Api/`
- **Frontend:** `npm run dev` in `Frontend/`
- Handles both on terminal close (SIGINT/SIGTERM)

### Manual Start

#### Backend

Navigate to `Backend/VorshanPass.Api/`, run `dotnet restore` to restore packages, then `dotnet run` to start the server.

The backend runs on `http://localhost:5000` or `http://localhost:5049` (if configured in `launchSettings.json`).

#### Frontend

Navigate to `Frontend/`, run `npm install` to install dependencies, then `npm run dev` to start the dev server.

The frontend runs on `http://localhost:3000`.

## Migrations

### Create Migration

Navigate to `Backend/VorshanPass.Infrastructure/` and run:

```bash
dotnet ef migrations add MigrationName --startup-project ../VorshanPass.Api
```

This generates a migration file from model changes. The `--startup-project` flag points to the API project which holds the EF configuration.

### Apply Migration

Navigate to `Backend/VorshanPass.Infrastructure/` and run:

```bash
dotnet ef database update --startup-project ../VorshanPass.Api
```

This applies pending migrations to the database. For the first deployment, running this command will create the database schema from scratch.

### Automatic Migration at Startup (alternative)

Instead of running `dotnet ef database update` manually, you can let the API apply pending migrations on startup by setting `Database:AutoMigrate=true` in your config or via the environment variable `DATABASE__AUTOMIGRATE=true`. It is off by default and works well for single-instance deployments; horizontal scaling needs a distributed migration lock.

### Remove Last Migration (local)

Navigate to `Backend/VorshanPass.Infrastructure/` and run:

```bash
dotnet ef migrations remove --startup-project ../VorshanPass.Api
```

Removes the last migration (local development only, use with caution in shared environments).

### Generate Migration SQL

Navigate to `Backend/VorshanPass.Infrastructure/` and run:

```bash
dotnet ef migrations script --id 20240101000000 --startup-project ../VorshanPass.Api
```

Generates a SQL script from migrations, useful for manual database updates or CI/CD pipelines.


## Default Ports

| Service | Port | URL |
|---------|------|-----|
| Backend | 5000 | http://localhost:5000 |
| Backend (dev) | 5049 | http://localhost:5049 |
| Frontend | 3000 | http://localhost:3000 |
| PostgreSQL | 5432 | localhost:5432 |



## Docker Deployment Architecture

```mermaid
flowchart TD
    subgraph "Local Machine / Server"
        subgraph Docker["Docker Compose"]
            ApiContainer["VorshanPass.Api\n.NET 10 Container\nPort 5000"]
            DbContainer["PostgreSQL 15\nPort 5432"]
            FrontendContainer["React 19\nNginx Proxy\nPort 3000"]
        end

        subgraph External["External Services"]
            Otlp["OpenObserve\n(OTLP)\nTraces/Metrics/Logs"]
            SMTP["SMTP Server\nEmail delivery"]
        end
    end

    Client[("Client")] -->|HTTPS| Nginx["Nginx Reverse Proxy\n(ssl termination)"]
    Nginx --> ApiContainer
    Nginx --> FrontendContainer
    ApiContainer --> DbContainer
    ApiContainer --> Otlp
    ApiContainer --> SMTP

    classDef container fill:#e1f5fe,stroke:#01579b
    classDef db fill:#e8f5e9,stroke:#1b5e20
    classDef external fill:#fff3e0,stroke:#e65100
    classDef nodetext color:#333;

    class ApiContainer,DbContainer,FrontendContainer container,nodetext
    class Otlp,SMTP external,nodetext
    class Nginx nodetext
```


## Development Tips

### Create a New Endpoint

1. Create DTO -> `Application/DTOs/MyRequest.cs`
2. Create Command -> `Application/Commands/.../MyCommand.cs`
3. Create Handler -> `Application/Handlers/.../MyHandler.cs`
4. Create Service Interface -> `Application/Services/Interfaces/IService.cs`
5. Implement Service -> `Infrastructure/Services/Service.cs`
6. Register DI -> `Infrastructure/DependencyInjection.cs`
7. Create Controller -> `Api/Controllers/MyController.cs`

### Create a New Entity

1. Create entity class -> `Backend/VorshanPass.Domain/Entities/MyEntity.cs`
2. Add DbSet -> `Backend/VorshanPass.Infrastructure/Persistence/AppDbContext.cs`
3. Create migration -> from `Backend/VorshanPass.Infrastructure/`: `dotnet ef migrations add AddMyEntity --startup-project ../VorshanPass.Api`
4. Apply migration -> from `Backend/VorshanPass.Infrastructure/`: `dotnet ef database update --startup-project ../VorshanPass.Api`

### Validate Requests

Create a validator class in `Backend/VorshanPass.Application/Validators/MyRequestValidator.cs` that inherits from `AbstractValidator<MyRequest>`. Add `RuleFor(x => x.Name).NotEmpty().MaximumLength(40)` style rules. The `ValidationBehavior` pipeline will apply validation automatically.
