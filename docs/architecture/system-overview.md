\# Klarwerk — System Overview



\## 1. Purpose



Klarwerk is a software and AI automation platform designed to help small and medium-sized businesses (SMEs) simplify their daily operations.



The platform aims to reduce repetitive administrative work, connect existing business systems, automate workflows and provide useful business insights.



Our initial focus is on practical business automation rather than building unnecessary technical complexity.



\## 2. Product Vision



\*\*Make Work Smarter.\*\*



Klarwerk aims to provide:



\- Custom business software.

\- AI-powered workflow automation.

\- Document and email processing.

\- Business process management.

\- System and API integrations.

\- Operational dashboards and reporting.

\- Intelligent knowledge assistants.



\## 3. Target Customers



The initial target customers are German small and medium-sized businesses, particularly:



\- Facility management companies.

\- Cleaning and maintenance businesses.

\- Logistics companies.

\- Industrial service providers.

\- Other businesses with repetitive administrative workflows.



\## 4. Technology Stack



The following technologies form the planned technical foundation.



| Area | Technology |

|---|---|

| Backend | C#, ASP.NET Core, .NET 11 |

| Frontend | Angular, TypeScript |

| Database | PostgreSQL |

| ORM | Entity Framework Core |

| Caching | Redis (when required) |

| Messaging | RabbitMQ (when required) |

| Workflow integration | n8n |

| AI integration | OpenAI, Azure AI or other suitable providers |

| Containers | Docker, Docker Compose |

| Reverse proxy | Nginx |

| CI/CD | GitHub Actions |

| Monitoring | OpenTelemetry, Grafana |

| Testing | xUnit, Playwright |



Technology choices may evolve as the product requirements become clearer.



\## 5. Architectural Approach



\### Modular Monolith



The initial backend follows a modular monolith architecture.



This means that the application is deployed as a cohesive system while its internal responsibilities are separated into well-defined modules.



Benefits:



\- Easier development and deployment.

\- Clear separation of responsibilities.

\- Simpler debugging and testing.

\- Lower infrastructure and operational costs.

\- Possibility of extracting independent services later when justified.



We will avoid introducing microservices before there is a real business or technical need.



\### Backend Layers



The backend solution is organized into the following projects:



| Project | Responsibility |

|---|---|

| BusinessFlow.Api | HTTP API and application entry point |

| BusinessFlow.Application | Use cases, application services and abstractions |

| BusinessFlow.Domain | Business entities and domain rules |

| BusinessFlow.Infrastructure | Database access and external integrations |

| BusinessFlow.Worker | Background and asynchronous processing |



The project and namespace names currently use `BusinessFlow`. The public-facing product brand is Klarwerk.



\### Frontend



The Angular application will provide:



\- Business dashboards.

\- Customer and operational management.

\- Workflow configuration.

\- Document and task management.

\- User and tenant administration.



The frontend communicates with the backend through authenticated APIs.



\## 6. Multi-Tenant Architecture



Klarwerk is intended to support multiple independent business customers.



Each business customer represents a tenant.



The architecture must ensure:



\- Every tenant has its own identity.

\- Users are associated with authorised tenants.

\- Business data belongs to a tenant.

\- Tenant data is isolated.

\- Cross-tenant access is prevented.

\- Tenant isolation is tested.



Tenant identity must come from validated authentication and authorisation information, not an arbitrary tenant ID supplied by the frontend.



See \[Multi-Tenancy](multi-tenancy.md) for further details.



\## 7. Data Architecture



PostgreSQL is the primary relational database.



Entity Framework Core manages database access and schema migrations.



The initial domain includes:



\- Tenant

\- Customer



Additional business entities will be introduced as the application develops.



See \[Database Design](database-design.md).



\## 8. AI and Automation Architecture



AI capabilities will be integrated through controlled backend services.



Potential use cases include:



\- Email classification and routing.

\- Document and PDF information extraction.

\- AI-powered knowledge assistants using Retrieval-Augmented Generation (RAG).

\- Intelligent task creation.

\- Business workflow recommendations.

\- Automated data enrichment.



AI-generated results must be validated by backend business rules.



Sensitive or high-impact business actions should support human approval.



AI providers should be integrated behind application-level abstractions where practical to avoid unnecessary vendor lock-in.



\## 9. Background Processing and Messaging



Long-running operations should not unnecessarily block HTTP requests.



The architecture may use:



\- Background workers for asynchronous processing.

\- RabbitMQ for reliable message-based communication.

\- Redis for caching and selected coordination scenarios.

\- n8n for external workflow and application integrations.



Kafka will only be introduced if future requirements justify its additional operational complexity.



\## 10. Security Principles



Security is a core architectural requirement.



The application should follow these principles:



\- Authentication and authorisation.

\- Tenant-level data isolation.

\- Input validation.

\- Secure secret management.

\- HTTPS communication.

\- Least-privilege access.

\- Audit logging for important business operations.

\- Protection against unauthorised cross-tenant access.



\## 11. Deployment and Operations



The initial development environment uses Docker Compose.



The planned deployment approach includes:



\- Containerised backend and supporting services.

\- PostgreSQL database.

\- Angular frontend deployment.

\- Nginx reverse proxy.

\- Automated build and deployment pipelines.

\- Centralised logging and monitoring.



Production infrastructure will be selected based on actual customer and operational requirements.



\## 12. Architecture Principles



1\. Build for real business requirements.

2\. Keep the architecture simple and maintainable.

3\. Separate domain, application and infrastructure responsibilities.

4\. Enforce tenant isolation from the beginning.

5\. Prefer modularity over premature microservices.

6\. Test critical business functionality.

7\. Make integrations replaceable where practical.

8\. Keep security and reliability in mind throughout development.

9\. Introduce infrastructure only when justified.

10\. Deliver working business value incrementally.



\---



\*\*Document status:\*\* Initial architecture documentation.



\*\*Product:\*\* Klarwerk



\*\*

