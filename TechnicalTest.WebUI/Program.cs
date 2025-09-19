using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using TechnicalTest.WebUI.Data;
using Microsoft.EntityFrameworkCore;
using TechnicalTest.Infrastructure.Data;
using TechnicalTest.Application.Interfaces;
using TechnicalTest.Infrastructure.Services;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<WeatherForecastService>();
builder.Services.AddMudServices();

// Database: SQLite connection and DbContext
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? "Data Source=tasks.db";
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Application services
builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// Ensure database exists (for initial run without migrations). We'll switch to migrations later.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
