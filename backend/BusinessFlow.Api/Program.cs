
using BusinessFlow.Api.Services;
using BusinessFlow.Application;
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Application.Customers.Commands;
using BusinessFlow.Infrastructure;
using BusinessFlow.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// Service registration
// --------------------------------------------------


var keycloakAuthority = builder.Configuration["Keycloak:Authority"]
    ?? throw new InvalidOperationException(
        "Configuration value 'Keycloak:Authority' was not found.");

builder.Services.AddOpenApi(options =>
{
    // Register the Bearer JWT security scheme.
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your Keycloak access token."
            };

        // OAuth2 authorization code flow, so Scalar's Authorize button
        // can sign in through Keycloak like Swagger does.
        document.Components.SecuritySchemes["Keycloak"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Description = "Sign in with your Keycloak account.",
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri(
                            $"{keycloakAuthority}/protocol/openid-connect/auth"),
                        TokenUrl = new Uri(
                            $"{keycloakAuthority}/protocol/openid-connect/token"),
                        Scopes = new Dictionary<string, string>()
                    }
                }
            };

        return Task.CompletedTask;
    });

    // Mark only protected endpoints as requiring authentication.
    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        var requiresAuthorization =
            context.Description.ActionDescriptor.EndpointMetadata
                .OfType<IAuthorizeData>()
                .Any();

        if (requiresAuthorization)
        {
            operation.Security ??= [];

            // Each requirement is an alternative: paste a Bearer token
            // manually, or authorize through the Keycloak login flow.
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(
                    "Bearer",
                    context.Document)] = []
            });

            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(
                    "Keycloak",
                    context.Document)] = []
            });
        }

        return Task.CompletedTask;
    });
});

builder.Services.AddHttpContextAccessor();

// --------------------------------------------------
// Keycloak JWT authentication
// --------------------------------------------------

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = keycloakAuthority;

        options.Audience = builder.Configuration["Keycloak:Audience"]
            ?? throw new InvalidOperationException(
                "Configuration value 'Keycloak:Audience' was not found.");

        // Production must use HTTPS metadata; disabled only for local dev.
        options.RequireHttpsMetadata = builder.Configuration.GetValue(
            "Keycloak:RequireHttpsMetadata", true);

        // Preserve original Keycloak claim names, including tenant_id.
        options.MapInboundClaims = false;

        // Issuer and signing keys are resolved from the Authority metadata.
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true
            };
    });

builder.Services.AddAuthorization();

// --------------------------------------------------
// Tenant context
// --------------------------------------------------

builder.Services.AddScoped<ITenantContext, TenantContext>();

// --------------------------------------------------
// Database registration
// --------------------------------------------------

var connectionString = builder.Configuration
    .GetConnectionString("BusinessFlowDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'BusinessFlowDatabase' was not found.");

builder.Services.AddDbContext<BusinessFlowDbContext>(options =>
    options.UseNpgsql(connectionString));

// --------------------------------------------------
// Application and Infrastructure
// --------------------------------------------------

builder.Services.AddApplication();
builder.Services.AddInfrastructure();

// --------------------------------------------------
// Build application
// --------------------------------------------------

var app = builder.Build();

// --------------------------------------------------
// HTTP request pipeline
// --------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference(options =>
    {
        options
            .WithTitle("BusinessFlow API")
            .WithOpenApiRoutePattern("/openapi/v1.json");
    });
}

app.UseHttpsRedirection();

// Authentication must run before authorization.
app.UseAuthentication();
app.UseAuthorization();

// --------------------------------------------------
// Database health check (public)
// GET /health/database
// --------------------------------------------------

app.MapGet("/health/database", async (
    BusinessFlowDbContext db,
    CancellationToken cancellationToken) =>
{
    var canConnect = await db.Database.CanConnectAsync(
        cancellationToken);

    return canConnect
        ? Results.Ok(new
        {
            status = "Healthy",
            database = "Connected"
        })
        : Results.Problem(
            "Database connection failed.");
});

// --------------------------------------------------
// Create customer endpoint
// POST /api/customers
// --------------------------------------------------

app.MapPost("/api/customers", async (
    CreateCustomerCommand command,
    CreateCustomerHandler handler,
    CancellationToken cancellationToken) =>
{
    try
    {
        var customerId = await handler.HandleAsync(
            command,
            cancellationToken);

        return Results.Created(
            $"/api/customers/{customerId}",
            new
            {
                id = customerId,
                name = command.Name,
                email = command.Email
            });
    }
    catch (TenantAuthorizationException exception)
    {
        return Results.Problem(
            title: "Customer creation failed",
            detail: exception.Message,
            statusCode: StatusCodes.Status403Forbidden);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new
        {
            message = exception.Message
        });
    }
})
.RequireAuthorization();

// --------------------------------------------------
// Update customer endpoint
// PUT /api/customers/{id}
// --------------------------------------------------

app.MapPut("/api/customers/{id:guid}", async (
    Guid id,
    UpdateCustomerCommand command,
    UpdateCustomerHandler handler,
    CancellationToken cancellationToken) =>
{
    if (id != command.CustomerId)
    {
        return Results.BadRequest(new
        {
            message = "Route customer ID does not match request customer ID."
        });
    }

    try
    {
        await handler.HandleAsync(
            command,
            cancellationToken);

        return Results.NoContent();
    }
    catch (KeyNotFoundException)
    {
        return Results.NotFound(new
        {
            message = "Customer was not found."
        });
    }
    catch (TenantAuthorizationException exception)
    {
        return Results.Problem(
            title: "Customer update failed",
            detail: exception.Message,
            statusCode: StatusCodes.Status403Forbidden);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new
        {
            message = exception.Message
        });
    }
})
.RequireAuthorization();

// --------------------------------------------------
// List customers endpoint
// GET /api/customers?page=1&pageSize=10
// --------------------------------------------------

app.MapGet("/api/customers", async (
    ICustomerRepository customerRepository,
    ITenantContext tenantContext,
    CancellationToken cancellationToken,
    int page = 1,
    int pageSize = 10) =>
{
    if (!tenantContext.TenantId.HasValue ||
        tenantContext.TenantId.Value == Guid.Empty)
    {
        return Results.Problem(
            title: "Tenant context required",
            detail: "A valid tenant context is required to retrieve customers.",
            statusCode: StatusCodes.Status403Forbidden);
    }

    if (page < 1 || pageSize < 1 || pageSize > 100)
    {
        return Results.BadRequest(new
        {
            message = "Page must be at least 1 and pageSize must be between 1 and 100."
        });
    }

    var customers = await customerRepository.GetAllAsync(
        page,
        pageSize,
        cancellationToken);

    var response = customers.Select(customer => new
    {
        id = customer.Id,
        name = customer.Name,
        email = customer.Email,
        createdAtUtc = customer.CreatedAtUtc
    });

    return Results.Ok(new
    {
        page,
        pageSize,
        customers = response
    });
})
.RequireAuthorization();

// --------------------------------------------------
// Run application
// --------------------------------------------------

app.Run();

// Expose the application entry point for integration tests.
public partial class Program
{
}
