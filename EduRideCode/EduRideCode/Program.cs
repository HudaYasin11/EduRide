using EduRideCode;
using EduRideCode.BL;
using EduRideCode.BL.Logging;
using EduRideCode.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// DATABASE CONTEXT (Entity Framework)
// ==========================================
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found. Configure it in appsettings.json or via the ConnectionStrings__DefaultConnection environment variable.");

builder.Services.AddDbContext<EduRideDbContext>(options =>
    options.UseMySql(
        connectionString,
        new MySqlServerVersion(new Version(8, 0, 0))
    ));

// ==========================================
// DATABASE LOGGER
// ==========================================
builder.Services.AddScoped<IAppLogger>(sp =>
{
    var context = sp.GetRequiredService<EduRideDbContext>();
    return new DatabaseLogger(context, "EduRide");
});

// ==========================================
// REGISTER ALL SERVICES
// ==========================================
builder.Services.AddScoped<DBHelper>();
builder.Services.AddScoped<Validator>();
builder.Services.AddScoped<ETACalculator>();
builder.Services.AddScoped<RouteFinder>();
builder.Services.AddScoped<EduRideCode.Services.ReportGenerator>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<ChallanService>();
builder.Services.AddScoped<AttendanceService>();
builder.Services.AddScoped<QRCodeService>();
builder.Services.AddScoped<OccupancyService>();
builder.Services.AddScoped<SalaryCalculator>();

// ==========================================
// RAZOR PAGES + SESSION
// ==========================================
builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// ==========================================
// HTTP CONTEXT ACCESSOR
// ==========================================
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ==========================================
// STARTUP INITIALIZATION (Seeding + Logging)
// ==========================================
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<EduRideDbContext>();
        if (db.Database.CanConnect())
        {
            DbSeeder.Seed(db);
            var logger = scope.ServiceProvider.GetRequiredService<IAppLogger>();
            logger.Information("EduRide Application Started");
        }
        else
        {
            Console.Error.WriteLine("[EduRide] Warning: Could not connect to MySQL database on startup. Check ConnectionStrings:DefaultConnection and ensure migrations are applied.");
        }
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"[EduRide] Startup initialization warning: {ex.Message}");
    }
}

// ==========================================
// HTTP PIPELINE
// ==========================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Skip HTTPS redirection inside HTTP-only containers (e.g., Render/Docker on port 8080)
if (!string.Equals(Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER"), "true", StringComparison.OrdinalIgnoreCase))
{
    app.UseHttpsRedirection();
}
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapRazorPages();

app.Run();