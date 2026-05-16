using EduRideCode;
using EduRideCode.BL.Logging;
using EduRideCode.BL;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// SERILOG SETUP
// ==========================================
Log.Logger = new LoggerConfiguration()
    .WriteTo.File("logs/eduride-.txt", rollingInterval: RollingInterval.Day)
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// ==========================================
// DATABASE CONTEXT - YOU NEED THIS!
// ==========================================
builder.Services.AddDbContext<EduRideDbContext>(options =>
    options.UseMySql(
        "Server=localhost;Database=EduRideDB;Uid=root;Pwd=Ntspak12!@;",
        ServerVersion.AutoDetect("Server=localhost;Database=EduRideDB;Uid=root;Pwd=Ntspak12!@;")
    ));

// ==========================================
// REGISTER SERVICES
// ==========================================
builder.Services.AddSingleton<IAppLogger>(sp =>
    new SerilogLogger(Log.Logger, "EduRide"));

builder.Services.AddScoped<DBHelper>();  // ← Uses DbContext
builder.Services.AddScoped<Validator>();
builder.Services.AddScoped<ETACalculator>();
builder.Services.AddScoped<RouteFinder>();
builder.Services.AddScoped<ReportGenerator>();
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

var app = builder.Build();

Log.Information("🚀 EduRide Application Started");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
Log.CloseAndFlush();