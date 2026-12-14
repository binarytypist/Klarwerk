\# Klarwerk — Coding Standards



\## 1. Purpose



This document defines coding conventions and development standards for Klarwerk.



The objective is to maintain code that is:



\- Readable.

\- Maintainable.

\- Testable.

\- Secure.

\- Consistent.

\- Easy to extend.



These standards apply to backend, frontend and infrastructure-related application code.



\## 2. General Principles



Follow these principles:



1\. SOLID principles.

2\. Separation of concerns.

3\. Dependency injection.

4\. Composition over unnecessary inheritance.

5\. Explicit naming.

6\. Small and focused methods.

7\. Avoid duplicated business logic.

8\. Validate input at application boundaries.

9\. Prefer simple solutions over unnecessary abstraction.

10\. Write tests for important business behaviour.



\## 3. Backend — C# and .NET



\### Naming Conventions



| Element | Convention | Example |

|---|---|---|

| Namespace | PascalCase | BusinessFlow.Application |

| Class | PascalCase | CustomerService |

| Interface | I + PascalCase | ITenantContext |

| Method | PascalCase | GetCustomerAsync |

| Property | PascalCase | TenantId |

| Parameter | camelCase | tenantId |

| Local variable | camelCase | customer |

| Private field | \_camelCase | \_logger |

| Constant | PascalCase | DefaultPageSize |



\### Language and Framework



\- Use the latest supported C# language features compatible with the target framework.

\- Use asynchronous APIs for I/O operations.

\- Use `CancellationToken` in asynchronous application and infrastructure operations where appropriate.

\- Prefer constructor injection.

\- Use `ILogger<T>` for application logging.

\- Avoid blocking asynchronous calls with `.Result` or `.Wait()`.

\- Enable nullable reference types.

\- Use meaningful exception types and messages.



\### Object-Oriented Design



\- Keep classes focused on a single responsibility.

\- Prefer explicit dependencies.

\- Avoid unnecessary static state.

\- Keep domain rules inside the domain model.

\- Do not expose public setters for domain properties without a clear reason.

\- Use interfaces at meaningful architectural boundaries.



\### Classes and Records



Prefer classes for domain entities and most application services.



Use records where value-based equality is useful, such as:



\- Value objects.

\- Immutable messages.

\- Events.

\- Simple data-transfer types when appropriate.



\### Entity Framework Core



\- Keep database configuration explicit.

\- Use migrations for schema changes.

\- Avoid exposing database entities directly through public API responses.

\- Use `AsNoTracking()` for read-only queries where appropriate.

\- Avoid N+1 query problems.

\- Use database constraints for important integrity rules.

\- Enforce tenant ownership in all tenant-scoped operations.



\### API Development



\- Use REST conventions.

\- Use appropriate HTTP status codes.

\- Validate incoming requests.

\- Use DTOs for request and response contracts.

\- Support pagination for potentially large collections.

\- Avoid exposing internal exception details.

\- Keep controllers or endpoint handlers focused.



\### Error Handling and Logging



\- Use structured logging.

\- Never log passwords, tokens or sensitive credentials.

\- Handle expected business failures explicitly.

\- Use global exception handling for unexpected failures.

\- Include useful diagnostic context without exposing confidential data.



\## 4. Frontend — Angular and TypeScript



\### General Standards



\- Use TypeScript strict mode.

\- Prefer standalone Angular components.

\- Organise code by business feature.

\- Keep components focused.

\- Move business logic into appropriate services.

\- Avoid unnecessary subscriptions and memory leaks.



\### Angular Conventions



\- Prefer `inject()` for dependency injection.

\- Use Signals for local reactive state where appropriate.

\- Use RxJS for asynchronous streams and complex event flows.

\- Prefer `OnPush` change detection.

\- Use modern Angular control flow: `@if` and `@for`.

\- Avoid legacy `\*ngIf` and `\*ngFor` in new code.

\- Use `track` expressions with `@for`.

\- Avoid calling methods from templates for derived data.

\- Prefer computed signals for derived state.



\### TypeScript



\- Use explicit types for public APIs.

\- Avoid `any`.

\- Prefer `readonly` where mutation is unnecessary.

\- Keep interfaces and types close to their feature.

\- Avoid overly complex component classes.



\### Styling



\- Use Tailwind CSS and PrimeNG.

\- Do not introduce Bootstrap or Angular Material.

\- Prefer reusable styling patterns.

\- Keep responsive design in mind.



\### Frontend Testing



Use suitable testing tools such as:



\- Vitest or Jest for unit tests.

\- Angular testing utilities for component tests.

\- Playwright for end-to-end testing.



The exact test runner will follow the actual Angular project configuration.



\## 5. Architecture and Project Organisation



Follow the existing backend project boundaries:



\- Domain: business rules and entities.

\- Application: use cases and abstractions.

\- Infrastructure: persistence and external integrations.

\- Api: HTTP interface.

\- Worker: background processing.



Dependencies should point inward toward the Domain and Application layers.



The Domain layer must not depend on Infrastructure or API projects.



\## 6. Security Standards



\- Never commit secrets.

\- Validate all untrusted input.

\- Enforce authentication and authorisation.

\- Verify tenant ownership on every relevant operation.

\- Use parameterised database access through EF Core.

\- Apply least-privilege principles.

\- Avoid exposing sensitive information in logs or API responses.



\## 7. Git Standards



Use meaningful commit messages.



Examples:



```text

Add tenant ownership to customers

Implement tenant context abstraction

Add customer creation endpoint

Add tenant isolation tests

Improve customer query performance

```



Recommended workflow:



1\. Make a focused change.

2\. Build the solution.

3\. Run relevant tests.

4\. Review the Git diff.

5\. Commit the change.

6\. Keep the main branch stable.



\## 8. Code Review Checklist



Before committing, check:



\- Is the implementation understandable?

\- Are responsibilities separated?

\- Are dependencies injected correctly?

\- Are asynchronous operations handled properly?

\- Is tenant isolation maintained?

\- Are important cases tested?

\- Are secrets excluded?

\- Does the solution build?

\- Are documentation changes needed?



\---



\*\*Document status:\*\* Initial coding standards.



\*\*Product:\*\* Klarwerk



\*\*Internal solution:\*\* BusinessFlow

