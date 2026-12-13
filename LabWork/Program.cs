using BiblioCitation.Data;
using BiblioCitation.Data.Repositories;
using LabWork.Authorization;
using LabWork.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// 1. Підключаємо sharedsettings.json поверх стандартних appsettings
builder.Configuration.AddJsonFile("sharedsettings.json", optional: true, reloadOnChange: true);

// 2. Конфігурація + реєстрація як Singleton
builder.Services.Configure<AppConfigOptions>(
    builder.Configuration.GetSection(AppConfigOptions.SectionName));
builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IOptions<AppConfigOptions>>().Value);

// 3. База даних та Identity
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// 4. Репозиторії
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IBiblioRepository, BiblioRepository>();

// 5. Partitioned Rate Limiting (різні ліміти для авторизованих та анонімних, статус 429)
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
    {
        var isAuthenticated = httpContext.User.Identity?.IsAuthenticated == true;

        if (isAuthenticated)
        {
            var userKey = httpContext.User.Identity?.Name ?? "authenticated-user";
            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: $"auth:{userKey}",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 60,
                    Window = TimeSpan.FromMinutes(1),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0
                });
        }

        var ipKey = httpContext.Connection.RemoteIpAddress?.ToString() ?? "anonymous";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"anon:{ipKey}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            });
    });
});

// 6. Локалізація та підтримувані культури
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

var supportedCultures = new[]
{
    new CultureInfo("uk-UA"),
    new CultureInfo("en-US"),
    new CultureInfo("de-DE")
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("uk-UA");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

builder.Services.AddRazorPages();

// 7. Авторизація та політики
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    // Завдання 2: Архів матеріалів — потрібен claim IsVerifiedClient
    options.AddPolicy("VerifiedClientOnly", policy =>
        policy.RequireClaim("IsVerifiedClient"));

    // Завдання 4: Преміум — потрібен claim WorkingHours >= 100
    options.AddPolicy("MinimumWorkingHours100", policy =>
        policy.AddRequirements(new MinimumWorkingHoursRequirement(100)));

    // Завдання 5: Форум — хоча б один із claims: IsMentor, IsVerifiedUser, HasForumAccess
    options.AddPolicy("ForumAccessPolicy", policy =>
        policy.AddRequirements(new AnyForumClaimRequirement("IsMentor", "IsVerifiedUser", "HasForumAccess")));

    // Завдання 3: Ресурсна авторизація для редагування публікації автором
    options.AddPolicy("CanEditPublication", policy =>
        policy.AddRequirements(new IsPublicationAuthorRequirement()));
});

builder.Services.AddSingleton<IAuthorizationHandler, MinimumWorkingHoursHandler>();
builder.Services.AddSingleton<IAuthorizationHandler, AnyForumClaimHandler>();
builder.Services.AddScoped<IAuthorizationHandler, IsPublicationAuthorHandler>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Культура визначається до маршрутизації, щоб усі наступні етапи виконувались з потрібною культурою
app.UseRequestLocalization();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Після UseAuthentication / UseAuthorization, щоб IsAuthenticated уже був визначений
app.UseRateLimiter();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();