using AppReservation.DAL;
using AppReservation.Services.Services;
using AppReservation.Services.Interfaces;
using AppReservation.Services.Mapping;
using AppReservation.Web.Mapping;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AppReservation.Model;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Pobranie connection stringa z appsettings.json
//var connectionString = builder.Configuration.GetConnectionString("MyConnection");
var dbPath = Path.Combine(AppContext.BaseDirectory, "AppReservation.db");

// Rejestracja DbContextu wraz z SQL Server i Lazy Loading Proxies
//builder.Services.AddDbContext<MyDbContext>(options =>
//    options.UseSqlServer(connectionString)
//           .UseLazyLoadingProxies());
builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseSqlite($"Data Source={dbPath}")
           .UseLazyLoadingProxies());

builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequireUppercase = true;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<MyDbContext>()
.AddDefaultUI()
.AddDefaultTokenProviders();

//Rejestracja pamięci podręcznej, sesji - potrzebne do przechowania info z importu
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

builder.Services.AddAutoMapper(cfg =>
{
    //Entity - DTO
    cfg.AddProfile<AppReservation.Services.Mapping.CarProfile>();
    cfg.AddProfile<AppReservation.Services.Mapping.ReservationProfile>();
    cfg.AddProfile<AppReservation.Services.Mapping.RouteProfile>();
    cfg.AddProfile<AppReservation.Services.Mapping.SeatProfile>();
    cfg.AddProfile<AppReservation.Services.Mapping.StationRouteProfile>();
    cfg.AddProfile<AppReservation.Services.Mapping.StationProfile>();
    cfg.AddProfile<AppReservation.Services.Mapping.TrainProfile>();
    //DTO - ViewModel
    cfg.AddProfile<AppReservation.Web.Mapping.CarProfile>();
    cfg.AddProfile<AppReservation.Web.Mapping.ReservationProfile>();
    cfg.AddProfile<AppReservation.Web.Mapping.RouteProfile>();
    cfg.AddProfile<AppReservation.Web.Mapping.SeatProfile>();
    cfg.AddProfile<AppReservation.Web.Mapping.StationRouteProfile>();
    cfg.AddProfile<AppReservation.Web.Mapping.StationProfile>();
    cfg.AddProfile<AppReservation.Web.Mapping.TrainProfile>();
    cfg.AddProfile<AppReservation.Web.Mapping.PlkImportProfile>();
});

builder.Services.AddScoped<ITrainService, TrainService>();
builder.Services.AddScoped<IStationService, StationService>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<ISeatService, SeatService>();
builder.Services.AddScoped<IRouteService, RouteService>();
builder.Services.AddScoped<IStationRouteService, StationRouteService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<ILongestFreeSeatService, LongestFreeSeatService>();
builder.Services.AddScoped<IRouteSynchService, RouteSynchService>();
builder.Services.AddScoped<RouteSynchService>();

// Rejestracja klienta API PLK
builder.Services.AddHttpClient<IPlkApi, PlkApi>((serviceProvider, client) =>
{
    // Pobranie konfiguracji z appsettings.json (api pkp plk)
    var config = serviceProvider.GetRequiredService<IConfiguration>();
    var baseUrl = config["PlkApi:BaseUrl"] ?? "https://pdp-api.plk-sa.pl/api/v1/";
    var apiKey = config["PlkApi:ApiKey"];

    client.BaseAddress = new Uri(baseUrl);

    if (!string.IsNullOrWhiteSpace(apiKey))
    {
        client.DefaultRequestHeaders.Add("X-API-Key", apiKey);
    }
});

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var services = scope.ServiceProvider;

        var dbContext = services.GetRequiredService<MyDbContext>();
        await dbContext.Database.EnsureCreatedAsync();

        await RoleSeeder.SeedRoles(services);
        await AdminSeeder.SeedAdmin(services);
        await DataSeeder.SeedDataAsync(services);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Wystąpił błąd podczas inicjalizacji bazy danych.");
    }
}

// Konfiguracja potoku żądań HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// Otwarcie przeglądarki
if (!app.Environment.IsDevelopment())
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        try
        {
            var url = app.Urls.FirstOrDefault() ?? "http://localhost:5000";
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Nie udało się otworzyć przeglądarki: {ex.Message}");
        }
    });
}

app.Run();