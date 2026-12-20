
using BusinessFlow.Api.Services;
using BusinessFlow.Application;
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Application.Customers.Commands;
using BusinessFlow.Infrastructure;
using BusinessFlow.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// Service registration
// --------------------------------------------------

builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();

// Register tenant context.
builder.Services.AddScoped<ITenantContext, TenantContext>();

// Register PostgreSQL database context.
var connectionString = builder.Configuration
    .GetConnectionString("BusinessFlowDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'BusinessFlowDatabase' was not found.");

builder.Services.AddDbContext<BusinessFlowDbContext>(options =>
    options.UseNpgsql(connectionString));

// Register Application and Infrastructure services.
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

// --------------------------------------------------
// Database health check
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
    catch (InvalidOperationException exception)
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
});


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
    catch (InvalidOperationException exception)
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
});
// --------------------------------------------------
// List customers endpoint
// GET /api/customers?page=1&pageSize=10
// --------------------------------------------------

app.MapGet("/api/customers", async (
    int page,
    int pageSize,
    ICustomerRepository customerRepository,
    ITenantContext tenantContext,
    CancellationToken cancellationToken) =>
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
});

// --------------------------------------------------
// Run application
// --------------------------------------------------

app.Run();

// Expose the application entry point for integration tests.
public partial class Program
{
}