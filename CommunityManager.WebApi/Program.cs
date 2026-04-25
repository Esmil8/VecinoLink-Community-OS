using CommunityManager.Application;
using CommunityManager.Infrastructure;
using CommunityManager.Domain.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddApplicationServices();

builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? ""))
        };
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CommunityManager.Infrastructure.Persistence.ApplicationDbContext>();
    
    if (!context.Roles.Any())
    {
        context.Roles.AddRange(
            new Role { Name = "Presidente" },
            new Role { Name = "Secretario" },
            new Role { Name = "Tesorero" },
            new Role { Name = "Vocal" },
            new Role { Name = "Vecino" }
        );
    }
    
    if (!context.Statuses.Any())
    {
        context.Statuses.AddRange(
            new Status { Name = "Pendiente" },
            new Status { Name = "En Progreso" },
            new Status { Name = "Completado" },
            new Status { Name = "Cancelado" }
        );
    }
    
    if (!context.ActivityTypes.Any())
    {
        context.ActivityTypes.AddRange(
            new ActivityType { Name = "Asamblea Ordinaria", Description = "Reunión mensual de vecinos" },
            new ActivityType { Name = "Reunión de Emergencia", Description = "Casos críticos de la comunidad" },
            new ActivityType { Name = "Actividad Social", Description = "Eventos comunes y festivos" }
        );
    }
    context.SaveChanges();
}

app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
