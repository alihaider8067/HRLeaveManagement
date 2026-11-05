using System.Net.Http.Headers;
using HR.LeaveManagement.MVC.Contracts;

namespace HR.LeaveManagement.MVC.Services.Base;

public class ApiAuthorizationHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILocalStorageService _localStorage;

    public ApiAuthorizationHandler(
        IHttpContextAccessor httpContextAccessor,
        ILocalStorageService localStorage)
    {
        _httpContextAccessor = httpContextAccessor;
        _localStorage = localStorage;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = _httpContextAccessor.HttpContext?
            .User.FindFirst("AccessToken")?.Value;

        if (string.IsNullOrWhiteSpace(token) && _localStorage.Exists("token"))
            token = _localStorage.GetStorageValue<string>("token");

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
        else
        {
            request.Headers.Authorization = null;
        }

        return base.SendAsync(request, cancellationToken);
    }
}