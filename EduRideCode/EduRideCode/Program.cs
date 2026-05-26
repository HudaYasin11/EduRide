using EduRideCode;
using EduRideCode.BL.Logging;
using EduRideCode.BL;
using EduRideCode.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = "Server=gateway01.ap-southeast-1.prod.alicloud.tidbcloud.com;Port=4000;Database=EduRideDB;Uid=3upmUv2JV3dZTup.root;Pwd=QnVv6dbNKr4kCe7N;SslMode=Required;";
builder.Services.AddDbContext<EduRideDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    ));
builder.Services.AddScoped<IAppLogger>(sp =>
{
    var context = sp.GetRequiredService<EduRideDbContext>();
    return new DatabaseLogger(context, "EduRide");
});

builder.Services.AddScoped<DBHelper>();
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

builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EduRideDbContext>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);

    var logger = scope.ServiceProvider.GetRequiredService<IAppLogger>();
    logger.Information("🚀 EduRide Application Started");
}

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