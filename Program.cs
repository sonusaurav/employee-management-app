using MongoDB.Driver;
using EmployeeManagementApp.Models;
using EmployeeManagementApp.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Add Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

var connectionString = builder.Configuration.GetConnectionString("MongoDB");
var databaseName = builder.Configuration["MongoDB:DatabaseName"] ?? "EmployeeManagement";

builder.Services.AddSingleton<IMongoClient>(serviceProvider =>
{
    try
    {
        var client = new MongoClient(connectionString);
        return client;
    }
    catch (Exception ex)
    {
        throw new Exception($"Failed to create MongoDB client: {ex.Message}", ex);
    }
});

builder.Services.AddScoped<MongoDbContext>(serviceProvider =>
{
    var client = serviceProvider.GetRequiredService<IMongoClient>();
    return new MongoDbContext(client, databaseName);
});

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IPayrollService, PayrollService>();
builder.Services.AddScoped<IPerformanceService, PerformanceService>();
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Skip HTTPS redirection in development to avoid warnings
// In production, configure HTTPS properly and uncomment the line below
// app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Seed default admin user if not exists
try
{
    using (var scope = app.Services.CreateScope())
    {
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
        var existingUser = await authService.GetUserByUsernameAsync("admin");
        if (existingUser == null)
        {
            await authService.CreateUserAsync("admin", "admin123", "Admin");
            Console.WriteLine("Default admin user created: username='admin', password='admin123'");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error creating default admin user: {ex.Message}");
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();

