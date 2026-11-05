using HR.LeaveManagement.MVC.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HR.LeaveManagement.MVC.Services.Base;

public sealed class ApiSessionExceptionFilter : IAsyncExceptionFilter
{
    private readonly ILocalStorageService _localStorage;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ApiSessionExceptionFilter(
        ILocalStorageService localStorage,
        IHttpContextAccessor httpContextAccessor)
    {
        _localStorage = localStorage;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task OnExceptionAsync(ExceptionContext context)
    {
        if (context.Exception is not ApiException { StatusCode: 401 })
            return;

        _localStorage.ClearStorage(new List<string> { "token" });
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is not null)
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        if (httpContext is null)
            return;

        var returnUrl = httpContext.Request.PathBase
            + httpContext.Request.Path
            + httpContext.Request.QueryString;

        context.Result = new RedirectToActionResult(
            "Login",
            "Users",
            new { returnUrl });
        context.ExceptionHandled = true;
    }
}
