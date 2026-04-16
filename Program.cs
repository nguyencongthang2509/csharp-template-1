using Microsoft.EntityFrameworkCore;
using ExamWeb.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Đăng ký DbContext với SQL Server
builder.Services.AddDbContext<QlBanVaLiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Kiểm tra kết nối database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<QlBanVaLiContext>();
        // Test connection
        if (context.Database.CanConnect())
        {
            Console.WriteLine("✓ Database connection successful!");
        }
        else
        {
            Console.WriteLine("✗ Cannot connect to database.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Database connection error: {ex.Message}");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "about",
    pattern: "About",
    defaults: new { controller = "Home", action = "About" });

app.MapControllerRoute(
    name: "contact",
    pattern: "Contact",
    defaults: new { controller = "Home", action = "Contact" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
