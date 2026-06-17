using ClientContractManager.Data;
using ClientContractManager.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Existing database connection still remains for now while we refactor step by step.
// The Contracts section uses the Web API through HttpClient.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Read API base URL from appsettings.json or docker-compose environment variable.
// Local default: https://localhost:7081/
// Docker value: http://clientcontractmanager-api:8080/
string apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7081/";

// Register MVC API service that calls the backend Web API
builder.Services.AddHttpClient<IContractApiService, ContractApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();