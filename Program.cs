using Condominio.Web.Middleware;
using Microsoft.AspNetCore.Authentication.Cookies;
using Condominio.Web.Services;
using Condominio.Web.Data;
using Microsoft.EntityFrameworkCore;
using Condominio.Web.Services.Interfaces;
using Condominio.Web.Repositories.Interfaces;
using Condominio.Web.Repositories;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Prometheus;
using Serilog;
using Condominio.Web.Mappings;
using Condominio.Web.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddEnvironmentVariables("Condominio__")
    .AddUserSecrets<Program>(optional: true);

// Configurar autenticación con cookies propia
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Error/403";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

// Agregar soporte para sesion y acceso a HttpContext
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60); // Tiempo de expiracion de la sesion (60 min según RN-AUT-11)
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
});
builder.Services.AddHttpContextAccessor(); // necesario para @inject IHttpContextAccessor

var mvcBuilder = builder.Services.AddControllersWithViews();

if (builder.Environment.IsDevelopment())
{
    mvcBuilder.AddRazorRuntimeCompilation();
}

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
    // Politica explicita que permite acceso anonimo
    options.AddPolicy("AllowAnonymous", policy =>
    {
        policy.RequireAssertion(_ => true);
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("LoginPolicy", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });

    options.AddFixedWindowLimiter("AuthPolicy", opt =>
    {
        opt.PermitLimit = 10;
        opt.Window = TimeSpan.FromMinutes(1);
        opt.QueueLimit = 0;
    });

    options.AddFixedWindowLimiter("FormPolicy", opt =>
    {
        opt.PermitLimit = 30;
        opt.Window = TimeSpan.FromMinutes(1);
    });
});

builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IPermissionRepository, PermissionRepository>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<AuditInterceptor>();

// Nuevos servicios de autenticación propia
builder.Services.AddScoped<IOtpCodeRepository, OtpCodeRepository>();
builder.Services.AddScoped<IApartamentoRepository, ApartamentoRepository>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPreRegisterService, PreRegisterService>();

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<AppMapper>();

builder.Services.Configure<AuditLogSettings>(
    builder.Configuration.GetSection("AuditLogSettings"));
builder.Services.AddHostedService<AuditLogCleanupService>();
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("Database");

//builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("DataBase"));

builder.Services.AddDbContext<AppDbContext>((provider, options) =>
{
    var interceptor = provider.GetRequiredService<AuditInterceptor>();

    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 42))
    );

    options.AddInterceptors(interceptor);
});

builder.Services.AddMetrics(); // para exponer metricas a prometeus
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (dbContext.Database.IsInMemory())
    {
        app.MapGet("/env", () => $"Environment: {app.Environment.EnvironmentName}");
        await dbContext.Database.EnsureCreatedAsync();
    }
    else
    {
        await dbContext.Database.MigrateAsync();
    }
}

app.UseHttpsRedirection();

//Seguridad de cabeceras con CSP nonce
app.Use(async (context, next) =>
{
    var nonce = Guid.NewGuid().ToString("N");
    context.Items["ScriptNonce"] = nonce;
    context.Items["StyleNonce"] = nonce;

    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["Content-Security-Policy"] =
        $"default-src 'self'; script-src 'self' 'nonce-{nonce}'; style-src 'self' 'nonce-{nonce}'; img-src 'self'; font-src 'self'; frame-ancestors 'none';";
    context.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains; preload";
    await next();
});

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error/500");
    app.UseStatusCodePagesWithReExecute("/Error/{0}");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

app.UseRateLimiter();

app.UseMiddleware<MetricsAuthMiddleware>();

app.UseHttpMetrics();
app.UseMetricServer();

app.UseAuthentication();

app.UseSession();
app.UseMiddleware<EnsureSessionMiddleware>();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapMetrics().RequireAuthorization("AllowAnonymous");
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (ctx, result) =>
    {
        ctx.Response.ContentType = "text/plain";
        await ctx.Response.WriteAsync(result.Status.ToString());
    }
});

await app.RunAsync();
