\# Klarwerk — Testing Strategy



\## 1. Purpose



This document defines the testing approach for Klarwerk.



Our goal is to deliver reliable, secure and maintainable software through automated testing.



Testing should cover business rules, application behaviour, database interactions, API endpoints and user workflows.



\## 2. Testing Levels



We follow a layered testing strategy.



| Test type | Purpose |

|---|---|

| Unit tests | Verify individual components and business rules |

| Integration tests | Verify interactions between application components |

| API tests | Verify HTTP endpoints and application behaviour |

| Database tests | Verify persistence, constraints and queries |

| End-to-end tests | Verify complete user workflows |

| Security tests | Verify authentication, authorisation and tenant isolation |



\## 3. Backend Testing



\### Unit Testing



Primary framework: xUnit.



Unit tests should cover:



\- Domain entity validation.

\- Business rules.

\- Application services.

\- Input validation.

\- Error handling.

\- Business calculations.



Tests should be independent and deterministic.



\### Mocking



Use NSubstitute when dependencies need to be substituted in unit tests.



Avoid mocking every dependency unnecessarily.



\### Assertions



Use clear assertions to verify:



\- Expected results.

\- Validation failures.

\- Exceptions.

\- Business state changes.



FluentAssertions may be used where its licensing and dependency terms are suitable.



\## 4. Integration Testing



Integration tests verify that multiple components work together.



Examples:



\- Application services with infrastructure.

\- Entity Framework Core database operations.

\- PostgreSQL persistence.

\- Dependency injection registration.

\- Transaction behaviour.



Testcontainers can be used to run PostgreSQL in isolated test containers.



Tests should not depend on the developer's production or personal database.



\## 5. API Testing



Use ASP.NET Core WebApplicationFactory where appropriate.



Verify:



\- Successful requests.

\- Invalid request handling.

\- HTTP status codes.

\- Authentication requirements.

\- Authorisation rules.

\- Response contracts.

\- Error responses.

\- Tenant ownership enforcement.



\## 6. Multi-Tenant Security Testing



Tenant isolation is a critical security requirement.



Tests must cover:



| Scenario | Expected behaviour |

|---|---|

| Tenant A reads its own customer | Allowed |

| Tenant B reads its own customer | Allowed |

| Tenant A reads Tenant B customer | Denied |

| Tenant A modifies Tenant B customer | Denied |

| Tenant A deletes Tenant B customer | Denied |

| No tenant context exists | Tenant operation denied |

| User is not authorised for tenant | Denied |

| Client submits a forged TenantId | Rejected or ignored |



These tests must verify actual database access behaviour, not just mocked application methods.



\## 7. Frontend Testing



The Angular frontend will use:



\- Vitest or Jest for unit testing, depending on project configuration.

\- Angular testing utilities for component and service tests.

\- Playwright for browser-based end-to-end testing.



Important areas:



\- Component rendering.

\- Form validation.

\- Service behaviour.

\- Loading and error states.

\- Authentication flows.

\- Tenant-specific user interfaces.



\## 8. Test Naming and Organisation



Tests should describe the expected behaviour.



Example:



```csharp

\[Fact]

public void Constructor\_ShouldThrow\_WhenTenantIdIsEmpty()

{

&#x20;   // Arrange, Act and Assert

}

```



Organise tests by the application or domain feature they cover.



\## 9. Test Data



\- Use isolated test data.

\- Avoid relying on execution order.

\- Use separate tenants when testing multi-tenancy.

\- Clean up temporary data.

\- Never use real customer data in automated tests.



\## 10. Continuous Integration



The planned GitHub Actions pipeline should:



1\. Restore dependencies.

2\. Build the .NET solution.

3\. Run backend tests.

4\. Build the Angular application.

5\. Run frontend tests.

6\. Run additional integration tests where configured.



A failed required test should prevent the pipeline from reporting success.



\## 11. Testing Principles



1\. Test behaviour rather than implementation details.

2\. Keep tests independent.

3\. Cover important business rules.

4\. Test failure scenarios, not only successful scenarios.

5\. Prioritise security-critical functionality.

6\. Use real PostgreSQL integration tests for database-specific behaviour.

7\. Avoid unnecessary test complexity.

8\. Run relevant tests before committing changes.



\## 12. Future Improvements



Potential additions:



\- Performance testing.

\- Load testing.

\- API contract testing.

\- Security scanning.

\- Dependency vulnerability scanning.

\- Automated accessibility testing.

\- AI output evaluation and regression testing.



\---



\*\*Document status:\*\* Initial testing strategy.



\*\*Product:\*\* Klarwerk



\*\*Internal solution:\*\* BusinessFlow

