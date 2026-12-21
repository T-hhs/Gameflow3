using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi;
using System.Threading.RateLimiting;

using backend.data;
using backend.features.auth;
using backend.features.ronde.createRonde;
using backend.features.ronde.startRonde;
using backend.features.ronde.endRonde;
using backend.features.ronde.getActiveRonde;
using backend.features.keuze.createTeamKeuze;

var builder = WebApplication.CreateBuilder(args);
var isTestingEnvironment = builder.Environment.IsEnvironment("Testing");

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddValidation();

var connectionString =
    builder.Configuration.GetConnectionString("gameflow3")
    ?? throw new InvalidOperationException(
        "Connection string 'gameflow3' was not found.");

builder.Services.AddDbContext<gameflowDb>(options =>
    options.UseSqlServer(connectionString));

builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<gameflowDb>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 12;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy =
        builder.Environment.IsDevelopment() || isTestingEnvironment
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;

    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminPolicy", policy =>
        policy.RequireRole("Admin"));
    options.AddPolicy("SpelleiderPolicy", policy =>
        policy.RequireRole("Admin", "Spelleider"));
    options.AddPolicy("TeamPolicy", policy =>
        policy.RequireRole("Admin", "Spelleider", "Team"));
    options.AddPolicy("TeamMemberPolicy", policy =>
        policy.RequireRole("Team"));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy
            .WithOrigins(
                "http://localhost:5500",
                "http://127.0.0.1:5500",
                "https://localhost:5501",
                "https://127.0.0.1:5501")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials());
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("LoginRateLimit", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.AddPolicy("RegistrationRateLimit", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromHours(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API", Version = "v1" });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1");
    });

    app.MapOpenApi();
}

// Rollen aanmaken en de eerste Admin wordt voorgezien van configuratie.
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    string[] roles = { "Admin", "Spelleider", "Team" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Could not create role '{role}': " +
                    string.Join(", ", roleResult.Errors.Select(error => error.Code)));
            }
        }
    }

    var adminGebruikersnaam = builder.Configuration["AdminBootstrap:Gebruikersnaam"];
    var adminWachtwoord = builder.Configuration["AdminBootstrap:Wachtwoord"];

    if (string.IsNullOrWhiteSpace(adminGebruikersnaam) !=
        string.IsNullOrWhiteSpace(adminWachtwoord))
    {
        throw new InvalidOperationException(
            "Beide AdminBootstrap:Gebruikersnaam en AdminBootstrap:Wachtwoord moeten geconfigureerd worden.");
    }

    if (!string.IsNullOrWhiteSpace(adminGebruikersnaam))
    {
        var adminUser = await userManager.FindByNameAsync(adminGebruikersnaam);

        if (adminUser is null)
        {
            adminUser = new IdentityUser { UserName = adminGebruikersnaam };
            var userResult = await userManager.CreateAsync(adminUser, adminWachtwoord!);

            if (!userResult.Succeeded)
            {
                throw new InvalidOperationException(
                    "Kan de bootstrap Admin niet creëren: " +
                    string.Join(", ", userResult.Errors.Select(error => error.Code)));
            }

            var adminRoleResult =
                await userManager.AddToRoleAsync(adminUser, "Admin");

            if (!adminRoleResult.Succeeded)
            {
                var deleteResult = await userManager.DeleteAsync(adminUser);
                var cleanupError = deleteResult.Succeeded
                    ? string.Empty
                    : " De deelsgemaakte accounnt kan niet verwijderd worden.";

                throw new InvalidOperationException(
                    "Kan niet de Admin rol toewijzen: " +
                    string.Join(", ", adminRoleResult.Errors.Select(error => error.Code)) +
                    cleanupError);
            }
        }
        else if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            throw new InvalidOperationException(
                "De geconfigureerde bootstrap gebruikersnaam bestaat al maar het is geen Admin.");
        }
    }
}

if (!app.Environment.IsDevelopment() && !isTestingEnvironment)
{
    app.UseHttpsRedirection();
}

app.UseRouting();
app.UseCors("Frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapAllTeamEndpoints();
app.MapAllGameEndpoints();
app.MapAllSmEndpoints();
app.MapAllKpiEndpoints();
app.MapAllDoelEndpoints();

app.MapRegisterEndpoint();
app.MapLoginEndpoint();
app.MapRoleManagementEndpoints();

app.MapCreateRondeEndpoint();
app.MapStartRondeEndpoint();
app.MapEndRondeEndpoint();
app.MapGetActiveRondeEndpoint();

app.MapCreateTeamKeuzeEndpoint();

app.Run();
