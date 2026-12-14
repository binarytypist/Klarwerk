
using BusinessFlow.Api.Services;
using BusinessFlow.Application.Abstractions;

var builder = WebApplication.CreateBuilder(args);

// Add services.
builder.Services.AddOpenApi();

// Register HTTP context access.
builder.Services.AddHttpContextAccessor();

// Register tenant context for each HTTP request.
builder.Services.AddScoped<ITenantContext, TenantContext>();

var app = builder.Build();

// Configure HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
