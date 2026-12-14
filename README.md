# Klarwerk

**Software · AI · Automation**

**Make Work Smarter.**

Klarwerk is an AI-powered business software and workflow automation platform designed to help small and medium-sized businesses simplify operations, reduce repetitive administrative work, and improve efficiency.

Our goal is to connect business applications, automate everyday processes, and introduce practical AI capabilities into real business workflows.

---

## Vision

Many small and medium-sized businesses still depend on manual emails, spreadsheets, repetitive data entry, and disconnected software.

Klarwerk aims to solve these problems through:

- Intelligent workflow automation
- AI-powered document and email processing
- Custom business applications
- Centralised operational dashboards
- System and API integrations
- AI-assisted business knowledge and decision support

We focus on practical solutions that deliver measurable business value.

## Planned Capabilities

### 1. Workflow Automation

- Create and manage business workflows
- Automate repetitive tasks
- Configure workflow steps and conditions
- Support approvals and human intervention
- Track workflow execution and status

### 2. AI Business Assistant

- Classify incoming emails
- Extract structured information from documents
- Summarise business information
- Search internal business knowledge
- Assist employees with routine administrative tasks

### 3. Business Process Management

- Manage customers and organisations
- Track tasks, activities, and deadlines
- Manage approvals and notifications
- Monitor business operations through dashboards

### 4. Integrations

- REST API integrations
- Email and document processing
- External business application integrations
- Background processing and event-driven workflows

---

## Technology Stack

| Area | Technology |
|---|---|
| Backend | C#, ASP.NET Core, .NET |
| Frontend | Angular, TypeScript |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Messaging | RabbitMQ |
| Workflow integrations | n8n |
| AI | OpenAI / Azure AI / other LLM providers |
| Containers | Docker, Docker Compose |
| Reverse proxy | Nginx |
| Testing | xUnit, integration testing, Playwright |
| Observability | OpenTelemetry, Grafana |
| CI/CD | GitHub Actions |

Technologies will be introduced incrementally according to actual requirements.

## Architecture

Klarwerk starts with a modular monolith architecture.

The initial architecture separates business rules, application use cases, infrastructure concerns, API endpoints, and background processing.

```text
                    Angular Frontend
                           |
                           v
                     ASP.NET Core API
                           |
                    Application Layer
                           |
                      Domain Layer
                           |
                  Infrastructure Layer
                           |
              PostgreSQL / External Services

                    Background Worker
                           |
                 Asynchronous Processing
                           |
                    RabbitMQ (planned)
                           |
                 External Integrations
```

The initial design prioritises maintainability, testability, security, and a clear separation of responsibilities.

Microservices will only be considered when real business or scaling requirements justify them.

## Repository Structure

```text
Klarwerk/
|
|-- backend/
|   |-- BusinessFlow.Api/
|   |-- BusinessFlow.Application/
|   |-- BusinessFlow.Domain/
|   |-- BusinessFlow.Infrastructure/
|   `-- BusinessFlow.Worker/
|
|-- frontend/
|
|-- automation/
|
|-- infrastructure/
|   `-- docker/
|       `-- docker-compose.yml
|
|-- tests/
|
|-- docs/
|
|-- BusinessFlow.slnx
`-- README.md
```

The internal project and assembly names will be aligned with the Klarwerk brand in a later cleanup.

## Getting Started

### Prerequisites

- .NET SDK 11
- Docker Desktop
- Git
- JetBrains Rider or Visual Studio
- Node.js (when frontend development begins)

### 1. Clone the repository

```powershell
git clone <repository-url>
cd Klarwerk
```

### 2. Start PostgreSQL

```powershell
docker compose -f infrastructure/docker/docker-compose.yml up -d
```

The local PostgreSQL configuration currently uses:

| Setting | Value |
|---|---|
| Host | localhost |
| Port | 5433 |
| Database | businessflow |
| Username | businessflow_user |

The local development password is configured separately in the API development settings.

Never commit real credentials or production secrets.

### 3. Build the solution

```powershell
dotnet build BusinessFlow.slnx
```

### 4. Apply database migrations

```powershell
dotnet ef database update `
    --project backend\BusinessFlow.Infrastructure `
    --startup-project backend\BusinessFlow.Api `
    --context BusinessFlowDbContext
```

### 5. Run the API

```powershell
dotnet run --project backend\BusinessFlow.Api
```

Check the API's configured address and available endpoints in the terminal output.

---

## Development Principles

Klarwerk follows these principles:

- Clean separation of responsibilities
- Domain-driven business modelling where appropriate
- SOLID principles and dependency injection
- Secure multi-tenant architecture
- API validation and consistent error handling
- Automated unit and integration testing
- Reliable background processing
- Structured logging and observability
- Human approval for sensitive AI-driven business actions
- Secure handling of customer data and credentials

AI-generated results must be validated by application business rules before they can trigger important business actions.

## Development Roadmap

### Phase 1 - Foundation

- Initial .NET solution
- Domain, Application, Infrastructure, API, and Worker projects
- PostgreSQL Docker setup
- Entity Framework Core configuration
- Initial Customer entity
- Initial database migration
- Git repository and initial commit
- Tenant and customer data isolation
- Automated testing foundation

### Phase 2 - Core Business Platform

- Tenant management
- User and role management
- Authentication and authorisation
- Customer management
- Audit logging
- API validation and error handling

### Phase 3 - Workflow Engine

- Workflow definitions
- Workflow steps and conditions
- Task execution
- Background jobs
- Messaging and event handling
- Retry and failure handling

### Phase 4 - AI Capabilities

- AI provider integration
- Structured AI outputs
- Email classification
- Document information extraction
- Retrieval-Augmented Generation (RAG)
- AI-assisted workflow execution
- Human approval mechanisms

### Phase 5 - Frontend and Business Experience

- Angular application
- Business dashboards
- Workflow management interface
- Customer and user management
- Execution monitoring

### Phase 6 - Production Readiness

- Automated CI/CD
- Production deployment
- Monitoring and observability
- Security review
- Backup and recovery
- Performance testing

---

## Project Status

Klarwerk is currently in its initial development stage.

The backend foundation and PostgreSQL database are established. The next priority is implementing secure tenant isolation before exposing customer-facing functionality.

## Licence

Proprietary - all rights reserved.

This project is currently under development and is not yet a publicly released product.

---

**Klarwerk - Make Work Smarter.**
