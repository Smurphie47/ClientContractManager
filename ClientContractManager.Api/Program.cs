using ClientContractManager.Api.Data;
using ClientContractManager.Api.Repositories;
using ClientContractManager.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add database connection for the API
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repository Pattern
builder.Services.AddScoped<IContractRepository, ContractRepository>();

// Register Service Pattern
builder.Services.AddScoped<IContractService, ContractService>();

// Register External API Service using HttpClient
builder.Services.AddHttpClient<ICurrencyExchangeService, CurrencyExchangeService>();

// Add JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!))
    };
});

// Add controllers
builder.Services.AddControllers();

// Add Swagger / OpenAPI with JWT support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Enter only the token or use: Bearer {your token}",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Allow API calls from Swagger and MVC frontend during development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllDevelopment", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Enable Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAllDevelopment");

app.UseAuthentication();
app.UseAuthorization();

// Create the database automatically when the API starts.
// SQL Server inside Docker can take a few seconds to become ready,
// so this retry loop prevents the API container from crashing too early.
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    var maxRetries = 10;
    var delaySeconds = 5;

    for (int retry = 1; retry <= maxRetries; retry++)
    {
        try
        {
            dbContext.Database.EnsureCreated();
            Console.WriteLine("Database connection successful. Database is ready.");
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database connection attempt {retry} failed: {ex.Message}");

            if (retry == maxRetries)
            {
                throw;
            }

            Thread.Sleep(TimeSpan.FromSeconds(delaySeconds));
        }
    }
}

app.MapControllers();

app.Run();