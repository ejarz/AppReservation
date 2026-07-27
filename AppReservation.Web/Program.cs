using AppReservation.DAL;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Pobranie connection stringa z appsettings.json
var connectionString = builder.Configuration.GetConnectionString("MyConnection");

// Add services to the container.
builder.Services.AddOpenApi();

// Rejestracja DbContextu wraz z SQL Server i Lazy Loading Proxies
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlServer(connectionString)
           .UseLazyLoadingProxies());

//builder.Services.AddAutoMapper(typeof(TrainProfile).Assembly);

/*
builder.Services.AddScoped<ITrainService, TrainService>();
builder.Services.AddScoped<IStationService, StationService>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<ISeatService, SeatService>();
builder.Services.AddScoped<IRouteService, RouteService>();
builder.Services.AddScoped<IStationRouteService, StationRouteService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
*/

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