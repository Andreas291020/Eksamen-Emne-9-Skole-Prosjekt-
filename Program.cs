using Kalender2025.Components;
using Kalender2025.Data;
using Kalender2025.Entities;
using Kalender2025.ExceptionHandling;
using Kalender2025.Hubs;
using Kalender2025.Repositories;
using Kalender2025.Interfaces;
using Kalender2025.Services;
using Kalender2025.TEST;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using SendGrid;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 🔍 Logging med Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.File("Logs/kalender2025-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();
builder.WebHost.UseUrls("http://localhost:5000/", "https://localhost:5001");

// 📦 Databasekonfigurasjon
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
Console.WriteLine("Connection string: " + connectionString);
try
{
    using var conn = new MySqlConnection(connectionString);
    conn.Open();
    Console.WriteLine("✅ Database connection succeeded! Grayt sukzess!");
}
catch (Exception ex)
{
    Console.WriteLine("❌ Database connection failed: " + ex.Message);
}
var serverVersion = ServerVersion.AutoDetect(connectionString);
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, serverVersion, opt => opt.EnableRetryOnFailure()));

/*builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<ApplicationDbContext>();
*/

// 🧑‍💼 Identity med roller
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// 🔐 Google login (merk: IKKE overstyr Identity.Application)
builder.Services.AddAuthentication()
    .AddGoogle(googleOptions =>
    {
        googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"]!;
        googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
    });

Console.WriteLine("Google ClientId: " + builder.Configuration["Authentication:Google:ClientId"]);
Console.WriteLine("Google ClientSecret: " + (builder.Configuration["Authentication:Google:ClientSecret"] is not null ? "✅ satt" : "❌ mangler"));

// 🔐 Autorisasjonspolicyer
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("UserOnly", policy => policy.RequireRole("User"));
});

// 🧩 Razor/Blazor
builder.Services.AddRazorPages();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddAntiforgery();

// 🌐 HttpClient for DI
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();

// 🔔 SignalR + e-post
builder.Services.AddSingleton<IEmailSender, DummyEmailSender>();
builder.Services.AddSignalR();
builder.Services.AddSingleton<ISendGridClient>(_ =>
    new SendGridClient(builder.Configuration["NotificationSettings:SendGridApiKey"]));

// 📦 Repositories og tjenester
builder.Services.AddHttpClient();
builder.Services.AddScoped<IErrorBoundaryLogger, CustomErrorBoundaryLogger>();
builder.Services.AddScoped<ICalendarRepository, CalendarEventRepository>();
builder.Services.AddScoped<ITaskItemRepository, TaskItemRepository>();
builder.Services.AddScoped<IUserPreferenceRepository, UserPreferenceRepository>();
builder.Services.AddScoped<GoogleRoleAssigner>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<CalendarApiService>();
builder.Services.AddScoped<TaskApiService>();
builder.Services.AddScoped<CalendarService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<ThemeService>();

// 💌 Epostsender hvis du bruker IEmailSender
// builder.Services.AddScoped<IEmailSender, YourEmailSender>(); // legg til hvis du trenger det

var app = builder.Build();

// 📦 Automatisk migrering og oppretting av roller
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbInitializer.InitializeAsync(services);
}

// 🌍 Middlewares
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseGlobalExceptionHandler();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

// 🔌 Hubs og routing
app.MapHub<NotificationHub>("/notificationHub");
app.MapRazorPages();
app.MapControllers();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

// 🧱 Opprett roller ved oppstart
app.Lifetime.ApplicationStarted.Register(() =>
{
    using var scope = app.Services.CreateScope();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var roles = new[] { "Admin", "User" };

    foreach (var role in roles)
    {
        if (!roleManager.RoleExistsAsync(role).GetAwaiter().GetResult())
        {
            roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
        }
    }
});

app.Run();