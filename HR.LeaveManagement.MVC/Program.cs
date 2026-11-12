using HR.LeaveManagement.MVC;
using HR.LeaveManagement.MVC.Contracts;
using HR.LeaveManagement.MVC.Services;
using HR.LeaveManagement.MVC.Services.Base;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// MVC + filters
builder.Services.AddControllersWithViews(options =>
    options.Filters.AddService<ApiSessionExceptionFilter>());
builder.Services.AddScoped<ApiSessionExceptionFilter>();

builder.Services.AddHttpContextAccessor();   // only once
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddAutoMapper(cfg => { }, typeof(Program).Assembly);

// Cookie authentication
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Users/Login";      // must match your controller/action
        options.AccessDeniedPath = "/Users/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    });
builder.Services.AddAuthorization();


var baseUrl = builder.Configuration["LeaveApi:BaseUrl"]
    ?? throw new InvalidOperationException("LeaveApi:BaseUrl is missing in appsettings.json");

if (!baseUrl.EndsWith('/'))
    baseUrl += "/";

// HttpClient for the API
builder.Services.AddTransient<ApiAuthorizationHandler>();

builder.Services.AddHttpClient("LeaveApi", client =>
{
    client.BaseAddress = new Uri(baseUrl);
})
.AddHttpMessageHandler<ApiAuthorizationHandler>();

builder.Services.AddTransient<Client>(sp =>
{
    var factory = sp.GetRequiredService<IHttpClientFactory>();
    var httpClient = factory.CreateClient("LeaveApi");
    return new Client(baseUrl.TrimEnd('/'), httpClient);  // NSwag clients expect no trailing slash
});

// Application services
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<ILocalStorageService, LocalStorageService>();
builder.Services.AddScoped<ILeaveAllocationService, LeaveAllocationService>();
builder.Services.AddScoped<ILeaveTypeService, LeaveTypeService>();
builder.Services.AddScoped<ILeaveRequestService, LeaveRequestService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();




app.UseAuthentication();

// Authorization Middleware
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();