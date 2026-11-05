using HR.LeaveManagement.MVC.Contracts;
using HR.LeaveManagement.MVC;
using HR.LeaveManagement.MVC.Services;
using HR.LeaveManagement.MVC.Services.Base;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
    options.Filters.AddService<ApiSessionExceptionFilter>());
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ApiSessionExceptionFilter>();
builder.Services.AddAutoMapper(
    cfg => { },
    typeof(Program).Assembly
);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Users/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

var baseUrl = builder.Configuration["LeaveApi:BaseUrl"]
    ?? throw new InvalidOperationException(
        "LeaveApi:BaseUrl is missing in appsettings.json");

builder.Services.AddHttpContextAccessor();

builder.Services.AddTransient<ApiAuthorizationHandler>();

builder.Services.AddHttpClient("LeaveApi", client =>
{
    client.BaseAddress = new Uri(baseUrl);
})
.AddHttpMessageHandler<ApiAuthorizationHandler>();

builder.Services.AddTransient<Client>(serviceProvider =>
{
    var factory = serviceProvider.GetRequiredService<IHttpClientFactory>();
    var httpClient = factory.CreateClient("LeaveApi");

    return new Client(baseUrl, httpClient);
});
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<ILocalStorageService, LocalStorageService>();
builder.Services.AddScoped<ILeaveAllocationService, LeaveAllocationService>();
builder.Services.AddScoped<ILeaveTypeService, LeaveTypeService>();
builder.Services.AddScoped<ILeaveRequestService, LeaveRequestService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();