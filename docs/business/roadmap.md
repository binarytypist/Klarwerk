\# Klarwerk — Product and Development Roadmap



\## 1. Purpose



This roadmap describes the planned development of Klarwerk.



The objective is to build a reliable, secure and commercially useful software and AI automation platform for small and medium-sized businesses.



Development will proceed incrementally, prioritising working functionality and customer value.



\## 2. Current Status



\### Completed



\- \[x] Initial .NET solution structure.

\- \[x] Domain, Application, Infrastructure, API and Worker projects.

\- \[x] PostgreSQL development environment using Docker.

\- \[x] Entity Framework Core integration.

\- \[x] Initial database migration.

\- \[x] Tenant domain entity.

\- \[x] Customer entity with tenant ownership.

\- \[x] Tenant and customer database relationship.

\- \[x] Initial architecture documentation.

\- \[x] Initial tenant context abstraction.



\### In Progress



\- \[ ] Tenant context implementation.

\- \[ ] Authentication and tenant membership.

\- \[ ] Tenant-aware data access.

\- \[ ] Automated tenant isolation tests.



\## 3. Phase 1 — Secure Application Foundation



\*\*Objective:\*\* Establish a secure and maintainable multi-tenant application foundation.



Planned tasks:



\- Implement `TenantContext`.

\- Register tenant context through dependency injection.

\- Implement authentication.

\- Introduce tenant membership.

\- Implement tenant-aware EF Core query filters.

\- Add application-level authorisation.

\- Add customer management use cases.

\- Implement structured validation and error handling.

\- Add unit and integration tests.

\- Verify tenant isolation using PostgreSQL.



\*\*Milestone:\*\* Authenticated users can securely access their authorised tenant's data.



\## 4. Phase 2 — Core Business Management



\*\*Objective:\*\* Deliver useful business functionality.



Planned modules:



\- Customer management.

\- User and role management.

\- Task management.

\- Document management.

\- Business activity tracking.

\- Notifications.

\- Operational dashboards.



Technical work:



\- REST API endpoints.

\- Angular application.

\- Authentication and route protection.

\- Forms and validation.

\- Pagination and filtering.

\- Audit logging.



\*\*Milestone:\*\* A business can manage customers, users, tasks and operational information.



\## 5. Phase 3 — Workflow Automation



\*\*Objective:\*\* Automate repetitive business processes.



Planned capabilities:



\- Workflow definitions.

\- Workflow execution.

\- Workflow status tracking.

\- Task assignment.

\- Approval processes.

\- Scheduled activities.

\- Background processing.

\- External API integrations.



Technical work:



\- Background worker.

\- RabbitMQ where reliable asynchronous messaging is required.

\- Workflow execution state.

\- Retry and failure handling.

\- Idempotency.

\- n8n integration where appropriate.



\*\*Milestone:\*\* Businesses can automate and track practical operational workflows.



\## 6. Phase 4 — AI Integration



\*\*Objective:\*\* Introduce useful AI capabilities into business workflows.



Planned capabilities:



\- AI email classification.

\- Document and PDF extraction.

\- Structured AI responses.

\- AI-powered task creation.

\- Knowledge assistant using RAG.

\- Semantic search.

\- AI workflow recommendations.



Technical work:



\- AI provider abstraction.

\- Prompt management.

\- Structured output validation.

\- Function and tool calling.

\- Retrieval-Augmented Generation.

\- Document ingestion.

\- Vector search.

\- Human approval.

\- AI usage tracking.



\*\*Milestone:\*\* An AI assistant can process business information and trigger approved workflows.



\## 7. Phase 5 — Initial Customer Demonstration



\*\*Objective:\*\* Build a complete demonstration suitable for potential customers.



Initial scenario:



1\. A business receives an email.

2\. The system identifies its purpose.

3\. AI extracts relevant information.

4\. The system creates a proposed task.

5\. An authorised employee reviews the result.

6\. The employee approves or rejects the action.

7\. The task is tracked in the dashboard.



Success criteria:



\- Complete end-to-end workflow.

\- Reliable error handling.

\- Tenant data isolation.

\- Clear user experience.

\- Measurable reduction in manual work.



\*\*Milestone:\*\* A demonstrable AI-powered business automation solution.



\## 8. Phase 6 — Production Readiness



\*\*Objective:\*\* Prepare the application for real customer deployments.



Planned work:



\- Production deployment architecture.

\- Secure secret management.

\- HTTPS and domain configuration.

\- Backup and recovery.

\- Monitoring and alerting.

\- Logging and tracing.

\- Performance testing.

\- Security review.

\- CI/CD pipeline.

\- Tenant usage limits.

\- Operational documentation.



\*\*Milestone:\*\* A stable deployment suitable for initial paying customers.



\## 9. Phase 7 — Commercialisation



\*\*Objective:\*\* Validate the product with real businesses.



Planned activities:



\- Identify potential SME customers.

\- Conduct discovery conversations.

\- Understand existing business processes.

\- Demonstrate relevant automation scenarios.

\- Offer paid pilot projects.

\- Collect feedback.

\- Measure time savings and business impact.

\- Improve reusable product capabilities.



\*\*Milestone:\*\* First paying customers and validated product requirements.



\## 10. Development Priorities



The following principles guide implementation:



1\. Security before customer-facing functionality.

2\. Working business features before unnecessary infrastructure.

3\. Tenant isolation before multi-tenant production use.

4\. Real PostgreSQL integration tests for database-specific behaviour.

5\. AI with validation and human oversight.

6\. Modular architecture before microservices.

7\. Customer feedback before premature product expansion.



\## 11. Future Enhancements



Potential future capabilities:



\- Tenant-specific AI configuration.

\- Subscription and billing management.

\- Advanced reporting.

\- Workflow templates.

\- Integration marketplace.

\- Customer-specific branding.

\- Advanced permissions.

\- Separate database options for enterprise customers.



These enhancements depend on actual customer demand.



\---



\*\*Document status:\*\* Initial roadmap.



\*\*Product:\*\* Klarwerk



\*\*Internal solution:\*\* BusinessFlow

