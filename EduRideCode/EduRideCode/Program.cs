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
// CLOUD DATABASE CONNECTION STRING
//Chal raaha h beyyyyyyyy,,yayyyyyyyyyy
string cloudConnectionString = "Server=157.180.51.251;Port=3306;Database=db261;Uid=hamda;Pwd=%glouTTfo^p6G4k3;";

builder.Services.AddDbContext<EduRideDbContext>(options =>
    options.UseMySql(
        cloudConnectionString,
        ServerVersion.AutoDetect(cloudConnectionString)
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
// SIMPLE MIDDLEWARE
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