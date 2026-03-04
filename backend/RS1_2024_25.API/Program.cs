using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using RS1_2024_25.API.Data;
using RS1_2024_25.API.Interfaces;
using RS1_2024_25.API.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Text;


JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", false)
    .Build();

var builder = WebApplication.CreateBuilder(args);

// ============ DATABASE ============
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(config.GetConnectionString("db1")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<ReportService>();

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 50 * 1024 * 1024; // 50MB
});

// ============ SWAGGER SA JWT SUPPORT ============
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Altruo API", Version = "v1" });

    // Ovo dodaje "Authorize" dugme u Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Upiši: Bearer {token}",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddHttpContextAccessor();

// ============ JWT AUTHENTICATION ============
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var tokenKey = builder.Configuration["TokenKey"] ?? throw new Exception("TokenKey not found");
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenKey)),
            ValidateIssuer = false,
            ValidateAudience = false,
            RoleClaimType = System.Security.Claims.ClaimTypes.Role,
            NameClaimType = System.Security.Claims.ClaimTypes.NameIdentifier
        };
    });

// ===== OBRISANO: MyAuthService, MyAuthInterceptor — stari auth sistem =====

var app = builder.Build();

// ============ SEED DATABASE ============
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    // Opciono: automatski primijeni migracije (zakomentiši ako ne želiš)
    // db.Database.Migrate();
    await SeedData.Initialize(db);
}

// ============ MIDDLEWARE PIPELINE ============
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors(
    options => options
        .SetIsOriginAllowed(x => _ = true)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()
);


app.UseAuthentication();
app.Use(async (context, next) =>
{
    var user = context.User;
    Console.WriteLine($"=== AUTH DEBUG === Path: {context.Request.Path}");
    Console.WriteLine($"  IsAuthenticated: {user.Identity?.IsAuthenticated}");
    Console.WriteLine($"  AuthType: {user.Identity?.AuthenticationType ?? "NULL"}");
    if (user.Identity?.IsAuthenticated == true)
    {
        foreach (var claim in user.Claims)
        {
            Console.WriteLine($"  Claim: {claim.Type} = {claim.Value}");
        }
    }
    else
    {
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        Console.WriteLine($"  Auth Header: {authHeader ?? "MISSING"}");
    }
    Console.WriteLine("==================");
    await next();
});
app.UseAuthorization();

app.MapControllers();

app.Run();
