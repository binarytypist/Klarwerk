using BusinessFlow.Api.Services;
using BusinessFlow.Application.Abstractions;
using BusinessFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services.
builder.Services.AddOpenApi();

// Register HTTP context access.
builder.Services.AddHttpContextAccessor();

// Register tenant context for each HTTP request.
builder.Services.AddScoped<ITenantContext, TenantContext>();

// Read the PostgreSQL connection string.
var connectionString = builder.Configuration
    .GetConnectionString("BusinessFlowDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'BusinessFlowDatabase' was not found.");

// Register the tenant-aware database context.
builder.Services.AddDbContext<BusinessFlowDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/health/database", async (
    BusinessFlowDbContext db,
    CancellationToken cancellationToken) =>
{
    var canConnect = await db.Database.CanConnectAsync(cancellationToken);

    return canConnect
        ? Results.Ok(new { status = "Healthy", database = "Connected" })
        : Results.Problem("Database connection failed.");
});

app.Run();