using Microsoft.EntityFrameworkCore;
using AppReservation.DAL;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Pobranie connection stringa z appsettings.json
var connectionString = builder.Configuration.GetConnectionString("MyConnection");

// Add services to the container.
builder.Services.AddOpenApi();

// Rejestracja DbContextu wraz z SQL Server i Lazy Loading Proxies
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(connectionString)
           .UseLazyLoadingProxies());

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapDefaultControllerRoute();
app.MapRazorPages();

app.Run();