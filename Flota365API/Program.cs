// Contexto Shared
using Cortex.Mediator.DependencyInjection;
using FlotaAPI.Shared.Domain.Repositories;
using FlotaAPI.Shared.Infrastructure.Interfaces.ASP.Configuration;
using FlotaAPI.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;
using FlotaAPI.Shared.Infrastructure.Mediator.Cortex.Configuration;
using FlotaAPI.Shared.Infrastructure.Persistance.EFC.Configuration;
using FlotaAPI.Shared.Infrastructure.Persistance.EFC.Repositories;
using FlotaAPI.Shared.Infrastructure.Settings;
using FlotaAPI.Vehicles.Application.ACL;
using FlotaAPI.Vehicles.Application.Internal.CommandServices;
using FlotaAPI.Vehicles.Application.Internal.QueryServices;
// Contexto Vehicles
using FlotaAPI.Vehicles.Domain.Repositories;
using FlotaAPI.Vehicles.Domain.Services;
using FlotaAPI.Vehicles.Infrastructure.Persistance.EFC.Repositories;
using FlotaAPI.Vehicles.Interfaces.ACL;
// Dependencias de Framework y Paquetes
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Add CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllPolicy",
        policy => policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

if (connectionString == null) throw new InvalidOperationException("Connection string not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (builder.Environment.IsDevelopment())
        options.UseMySQL(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
    else if (builder.Environment.IsProduction())
        options.UseMySQL(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Error);
});

builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
    options.SwaggerDoc("v1",
        new OpenApiInfo
        {
            Title = "FlotaAPI",
            Version = "v1",
            Description = "Flota365 Platform API",
            TermsOfService = new Uri("https://acme-learning.com/tos"),
            Contact = new OpenApiContact
            {
                Name = "Flota365 Studios",
                Email = "contact@flota365.com"
            },
            License = new OpenApiLicense
            {
                Name = "Apache 2.0",
                Url = new Uri("https://www.apache.org/licenses/LICENSE-2.0.html")
            }
        });

    // 👇 SECCIÓN DE SEGURIDAD ELIMINADA
    // options.AddSecurityDefinition("Bearer", ...);
    // options.AddSecurityRequirement(...);
});

// Dependency Injection

// Shared Bounded Context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();



// Vehicles Bounded Context 🚗
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IVehicleCommandService, VehicleCommandService>();
builder.Services.AddScoped<IVehicleQueryService, VehicleQueryService>();
builder.Services.AddScoped<IVehiclesContextFacade, VehiclesContextFacade>();
// **Nota:** Los servicios duplicados han sido eliminados.

// IAM Bounded Context

// TokenSettings Configuration
builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));


// Mediator Configuration

// Add Mediator Injection Configuration
builder.Services.AddScoped(typeof(ICommandPipelineBehavior<>), typeof(LoggingCommandBehavior<>));

// Add Cortex Mediator for Event Handling
builder.Services.AddCortexMediator(
    configuration: builder.Configuration,
    handlerAssemblyMarkerTypes: new[] { typeof(Program) }, configure: options =>
    {
        options.AddOpenCommandPipelineBehavior(typeof(LoggingCommandBehavior<>));
        //options.AddDefaultBechaviors();
    });

var app = builder.Build();

// Verify if the database exists and create it if it doesn't
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();
    // 👇 RECOMENDACIÓN: Cambia esto por context.Database.Migrate() cuando uses migraciones
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Apply CORS Policy
app.UseCors("AllowAllPolicy");

// Add Authorization Middleware to Pipeline
app.UseRequestAuthorization();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();