using Microsoft.AspNetCore.Authentication.Cookies;
using UnifierGISModule.Models;
using UnifierGISModule.Services;

var builder = WebApplication.CreateBuilder(args);

var gisConfig    = builder.Configuration.GetSection("GisApi").Get<GisApiConfig>()!;
var exbConfig    = builder.Configuration.GetSection("ExperienceBuilder").Get<ExperienceBuilderConfig>()!;
var cookieConfig = builder.Configuration.GetSection("Cookie").Get<CookieConfig>()!;
var users        = builder.Configuration.GetSection("Users").Get<List<UserConfig>>()!;
var projects     = builder.Configuration.GetSection("Projects").Get<List<ProjectConfig>>()!;
var pathBase     = builder.Configuration["PathBase"] ?? "/fmp_unifier";

builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath         = "/Account/Login";
        options.LogoutPath        = "/Account/Logout";
        options.AccessDeniedPath  = "/Account/Login";
        options.ExpireTimeSpan    = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name       = "UnifierGIS.Session";
        options.Cookie.HttpOnly   = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite   = SameSiteMode.Lax;
        options.Cookie.Path       = pathBase;
    });

builder.Services.AddSingleton(gisConfig);
builder.Services.AddSingleton(exbConfig);
builder.Services.AddSingleton(cookieConfig);
builder.Services.AddSingleton(users);
builder.Services.AddSingleton(projects);
builder.Services.AddSingleton<UserService>(sp =>
    new UserService(
        sp.GetRequiredService<List<UserConfig>>(),
        sp.GetRequiredService<List<ProjectConfig>>()));

builder.Services.AddHttpClient(nameof(GisApiService))
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });

builder.Services.AddScoped<GisApiService>(sp =>
    new GisApiService(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(GisApiService)),
        sp.GetRequiredService<GisApiConfig>(),
        sp.GetRequiredService<ILogger<GisApiService>>()));

var app = builder.Build();

// PathBase MUST be first — before all other middleware
app.UsePathBase(pathBase);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name:    "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
