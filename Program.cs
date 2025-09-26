using AcademicRegistry.Api.Middleware;
using AcademicRegistry.Application.Interfaces;
using AcademicRegistry.Application.Services;
using AcademicRegistry.Infrastructure.Persistence;
using AcademicRegistry.Application.Mapping;
using FluentValidation;
using AcademicRegistry.Application.Validation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var services = builder.Services;
var configuration = builder.Configuration;

// CORS
services.AddCors(options =>
{
    options.AddPolicy("Default", policy =>
    {
        var origins = configuration.GetSection("AllowedOrigins").Get<string[]>() ?? new[] { "*" };
        if (origins.Contains("*"))
        {
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        }
        else
        {
            policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
        }
    });
});

// DbContext (MySQL)
var connectionString = configuration.GetConnectionString("DefaultConnection") ?? "Server=localhost;Port=3306;Database=academic;User Id=root;Password=Password123!;";
services.AddDbContext<AcademicDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

// Services
services.AddScoped<IStudentService, StudentService>();
services.AddScoped<ISubjectService, SubjectService>();
services.AddScoped<IProfessorService, ProfessorService>();

// AutoMapper
services.AddAutoMapper(typeof(StudentProfile));

// FluentValidation (manual registration of validators)
services.AddScoped<IValidator<AcademicRegistry.Application.DTOs.CreateStudentRequest>, CreateStudentRequestValidator>();
services.AddScoped<IValidator<AcademicRegistry.Application.DTOs.UpdateStudentRequest>, UpdateStudentRequestValidator>();

// API Versioning
services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1,0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
});
services.AddVersionedApiExplorer(setup =>
{
    setup.GroupNameFormat = "'v'VVV";
    setup.SubstituteApiVersionInUrl = true;
});

services.AddControllers();

// Swagger
services.AddEndpointsApiExplorer();
services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Registro Académico API",
        Version = "v1",
        Description = "API para gestión de estudiantes, profesores, materias e inscripciones. Reglas: 3 materias por estudiante, profesores distintos, email único."
    });
    var xmlFile = "interapi-test-backend.xml"; // generado por <GenerateDocumentationFile>
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
    c.SchemaGeneratorOptions = new();
    c.OperationFilter<AcademicRegistry.Api.Swagger.CommonErrorResponsesOperationFilter>();
});

var app = builder.Build();

app.UseErrorHandling();

// Apply pending migrations automatically (production: consider controlled process)
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AcademicDbContext>();
        // Optional forced reset: if the migrations history table does not exist yet but
        // leftover tables exist (from a previous failed initial migration), we can drop them
        // to allow a clean InitialCreate. Enable by setting env var MIGRATION_FORCE_RESET=true
        // DANGER: This will irreversibly drop data in those tables. Use only in dev.
        var forceReset = Environment.GetEnvironmentVariable("MIGRATION_FORCE_RESET");
        if (string.Equals(forceReset, "true", StringComparison.OrdinalIgnoreCase))
        {
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
            logger.LogWarning("MIGRATION_FORCE_RESET=true -> dropping domain tables (best effort)");
            try
            {
                db.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS=0;");
                foreach (var tbl in new[] { "Enrollments", "Students", "Subjects", "Professors", "__EFMigrationsHistory" })
                {
                    try
                    {
                        db.Database.ExecuteSqlRaw($"DROP TABLE IF EXISTS `{tbl}`;");
                        logger.LogInformation("Dropped table {Table}", tbl);
                    }
                    catch (Exception dtEx)
                    {
                        logger.LogError(dtEx, "Failed dropping table {Table}", tbl);
                    }
                }
                db.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS=1;");
            }
            catch (Exception resetEx)
            {
                logger.LogError(resetEx, "Forced reset drop sequence failed");
            }
        }
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
        logger.LogError(ex, "Error applying migrations");
        // Optionally rethrow or continue; here we rethrow so startup fails clearly.
        throw;
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Registro Académico API v1");
    });
}

app.UseHttpsRedirection();
app.UseCors("Default");
app.MapControllers();

app.Run();
