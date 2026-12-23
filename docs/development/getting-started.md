\# Klarwerk — Getting Started



\## 1. Introduction



This document explains how to set up and run the Klarwerk development environment.



The current development environment uses Windows, PowerShell, .NET, Angular, Docker and PostgreSQL.



The internal solution and project namespaces currently use the name `BusinessFlow`.



\## 2. Prerequisites



Install the following development tools:



| Tool | Purpose |

|---|---|

| Windows 11 | Development operating system |

| Git | Source control |

| .NET SDK 11 | Backend development |

| Docker Desktop | Container management |

| PostgreSQL 17 | Relational database |

| Node.js LTS | Frontend development |

| Angular CLI | Angular development |

| JetBrains Rider or Visual Studio | IDE |

| PowerShell | Command-line operations |



Verify the installations:



```powershell

dotnet --version

git --version

docker --version

node --version

npm --version

```



Check Docker:



```powershell

docker ps

```



\## 3. Clone the Repository



Clone the Klarwerk repository:



```powershell

git clone https://github.com/binarytypist/Klarwerk.git

cd Klarwerk

```



Repository access may require GitHub authentication if the repository is private.



\## 4. Backend Project Structure



The backend solution currently contains:



```text

backend/

├── BusinessFlow.Api/

├── BusinessFlow.Application/

├── BusinessFlow.Domain/

├── BusinessFlow.Infrastructure/

└── BusinessFlow.Worker/

```



Responsibilities:



\- Api: HTTP endpoints and application entry point.

\- Application: Use cases, services and abstractions.

\- Domain: Business entities and domain rules.

\- Infrastructure: Database and external integrations.

\- Worker: Background processing.



\## 5. Start PostgreSQL



PostgreSQL runs inside Docker.



From the repository root:



```powershell

docker compose -f infrastructure/docker/docker-compose.yml up -d

```



Check container status:



```powershell

docker ps

```



Check PostgreSQL health:



```powershell

docker exec businessflow-postgres pg\_isready -U businessflow\_user -d businessflow

```



The local development database uses:



\- Database: `businessflow`

\- Username: `businessflow\_user`

\- Host port: `5433`



The actual connection password must be supplied through local configuration and must never be committed.



\## 6. Configure the Backend



The API requires a PostgreSQL connection string.



Local development configuration belongs in:



`backend/BusinessFlow.Api/appsettings.Development.json`



Example structure:



```json

{

&#x20; "ConnectionStrings": {

&#x20;   "BusinessFlowDatabase": "Host=localhost;Port=5433;Database=businessflow;Username=businessflow\_user;Password=YOUR\_LOCAL\_PASSWORD"

&#x20; }

}

```



Replace the placeholder with your local development password.



This file must remain excluded from Git.



\## 7. Build the Backend



From the repository root:



```powershell

dotnet restore BusinessFlow.slnx

```



Build:



```powershell

dotnet build BusinessFlow.slnx

```



Run the API:



```powershell

dotnet run --project backend\\BusinessFlow.Api

```



Use the URLs printed by ASP.NET Core when the application starts.



\## 8. Database Migrations



EF Core migrations are maintained in:



`backend/BusinessFlow.Infrastructure/Persistence/Migrations/`



List migrations:



```powershell

dotnet ef migrations list `

&#x20;   --project backend\\BusinessFlow.Infrastructure `

&#x20;   --startup-project backend\\BusinessFlow.Api `

&#x20;   --context BusinessFlowDbContext

```



Apply migrations:



```powershell

dotnet ef database update `

&#x20;   --project backend\\BusinessFlow.Infrastructure `

&#x20;   --startup-project backend\\BusinessFlow.Api `

&#x20;   --context BusinessFlowDbContext

```



Create a migration:



```powershell

dotnet ef migrations add MigrationName `

&#x20;   --project backend\\BusinessFlow.Infrastructure `

&#x20;   --startup-project backend\\BusinessFlow.Api `

&#x20;   --context BusinessFlowDbContext

```



Do not create a new migration just to repeat an already-applied schema change.



\## 9. Frontend Development



The frontend directory is:



`frontend/`



The Angular application setup and exact package commands will be documented here when the frontend project is established.



Once configured, typical commands are:



```powershell

npm install

npm start

```



Use the actual scripts defined in `package.json`.



\## 10. Testing



Run backend tests:



```powershell

dotnet test BusinessFlow.slnx

```



Frontend tests will use the scripts configured in the Angular project.



\## 11. Useful Docker Commands



List running containers:



```powershell

docker ps

```



View PostgreSQL logs:



```powershell

docker logs businessflow-postgres

```



Stop the development database:



```powershell

docker compose -f infrastructure/docker/docker-compose.yml down

```



Start it again:



```powershell

docker compose -f infrastructure/docker/docker-compose.yml up -d

```



\*\*Warning:\*\* Do not use `docker compose down -v` unless you intentionally want to delete the database volume and its stored data.



\## 12. Development Principles



\- Work on small, understandable changes.

\- Build and test after meaningful changes.

\- Use EF Core migrations for database changes.

\- Never commit passwords or secrets.

\- Keep tenant data isolated.

\- Use Git commits to preserve stable milestones.

\- Update documentation when development procedures change.



\---



\## 13. Keycloak and Scalar (Local Development)



The same Docker Compose file also starts Keycloak on `http://localhost:8080`.



Set the bootstrap admin password before starting the containers:



```powershell

$env:KEYCLOAK_ADMIN_PASSWORD="YOUR_LOCAL_ADMIN_PASSWORD"

```



The realm is imported from `infrastructure/keycloak/businessflow-realm.json` on first boot only. After the first import, set user passwords in the Keycloak Admin Console. Never commit passwords.



The API requires a Keycloak section in `appsettings.Development.json`:



```json

{
  "Keycloak": {
    "Authority": "http://localhost:8080/realms/businessflow",
    "Audience": "businessflow-api",
    "RequireHttpsMetadata": false
  }
}

```



Scalar API documentation runs at `http://localhost:5071/scalar/v1`. Sign in with the `businessflow-test` user.



\*\*Document status:\*\* Initial developer setup documentation.



\*\*Product:\*\* Klarwerk



\*\*Internal solution:\*\* BusinessFlow

