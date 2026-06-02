using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using InternKnowledgePortal.Services;
using InternKnowledgePortal.Components;

var builder = WebApplication.CreateBuilder(args);

// --- Services ---

// Blazor SSR + Interactive Server
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// API Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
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
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});
builder.Services.AddAuthorization();

// Application services
builder.Services.AddDbContextFactory<InternKnowledgePortal.Data.AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<InternKnowledgePortal.Data.AppDbContext>(p =>
    p.GetRequiredService<IDbContextFactory<InternKnowledgePortal.Data.AppDbContext>>().CreateDbContext());
builder.Services.AddSingleton<JwtService>();
builder.Services.AddScoped<AuthStateService>();

// File upload size limit (20 MB)
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 20 * 1024 * 1024;
});

var app = builder.Build();

// --- Middleware ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

// Map API controllers
app.MapControllers();

// Map static assets (.NET 10 fingerprinted assets)
app.MapStaticAssets();

// Map Blazor components
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Seed database with defaults once migrations are applied
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InternKnowledgePortal.Data.AppDbContext>();
    try
    {
        if (!db.Tags.Any())
        {
            db.Tags.AddRange(
                new InternKnowledgePortal.Entities.TagEntity { Id = Guid.NewGuid(), Name = ".NET" },
                new InternKnowledgePortal.Entities.TagEntity { Id = Guid.NewGuid(), Name = "PostgreSQL" },
                new InternKnowledgePortal.Entities.TagEntity { Id = Guid.NewGuid(), Name = "Guide" }
            );
            db.SaveChanges();
        }

        if (!db.Categories.Any())
        {
            db.Categories.AddRange(
                new InternKnowledgePortal.Entities.CategoryEntity { Id = Guid.NewGuid(), Name = "Development" },
                new InternKnowledgePortal.Entities.CategoryEntity { Id = Guid.NewGuid(), Name = "Database" },
                new InternKnowledgePortal.Entities.CategoryEntity { Id = Guid.NewGuid(), Name = "Onboarding" }
            );
            db.SaveChanges();
        }

        if (!db.Users.Any())
        {
            db.Users.Add(new InternKnowledgePortal.Entities.UserEntity
            {
                Id = Guid.NewGuid(),
                Alias = "admin",
                Email = "admin@portal.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role = InternKnowledgePortal.Entities.Enums.UserRoleEnum.Admin,
                CreatedAt = DateTime.UtcNow
            });
            db.SaveChanges();
        }
    }
    catch (Exception)
    {
        
    }
}

app.Run();
