using EduRideCode;
using EduRideCode.BL;
using EduRideCode.BL.Logging;
using EduRideCode.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<EduRideCode.Services.ReportGenerator>();

// ==========================================
// DATABASE CONTEXT (Entity Framework)
// ==========================================
builder.Services.AddDbContext<EduRideDbContext>(options =>
    options.UseMySql(
        "Server=localhost;Database=EduRideDB;Uid=root;Pwd=Ntspak12!@;",
        ServerVersion.AutoDetect("Server=localhost;Database=EduRideDB;Uid=root;Pwd=Ntspak12!@;")
    ));

// ==========================================
// DATABASE LOGGER (instead of Serilog text file)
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
// HTTP CONTEXT ACCESSOR (for getting user info in logs)
// ==========================================
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ==========================================
// MIDDLEWARE TO CAPTURE USER CONTEXT FOR LOGS
// ==========================================
// ==========================================
// SIMPLE MIDDLEWARE (NO SetContext)
// ==========================================
app.Use(async (context, next) =>
{
    await next();
});

// ==========================================
// LOG APPLICATION START
// ==========================================
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<IAppLogger>();
    logger.Information("🚀 EduRide Application Started");
}

// ==========================================
// HTTP PIPELINE
// ==========================================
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