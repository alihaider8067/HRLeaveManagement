using HR.LeaveManagement.MVC.Contracts;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace HR.LeaveManagement.MVC.Services.Base
{
    public class BaseHttpService
    {
        protected readonly ILocalStorageService _localStorage;
        
        protected Client _client;

        public BaseHttpService(Client client, ILocalStorageService localStorage)
        {
            _client = client;
            _localStorage = localStorage;

        }

        protected Response<Guid> ConvertApiExceptions<Guid>(ApiException ex)
        {
            Console.WriteLine($"API error: {ex.StatusCode} | {ex.Response}");
            if (ex.StatusCode == 400)
            {
                return new Response<Guid>() { Message = "Validation errors have occured.", ValidationErrors = ex.Response, Success = false };
            }
            else if (ex.StatusCode == 404)
            {
                return new Response<Guid>() { Message = "The requested item could not be found.", Success = false };
            }
            else
            {
                return new Response<Guid>() { Message = "Something went wrong, please try again.", Success = false };
            }
        }

        protected void AddBearerToken()
        {
            var token = _localStorage.Exists("token")
                ? _localStorage.GetStorageValue<string>("token")
                : null;

            if (string.IsNullOrWhiteSpace(token))
                _client.HttpClient.DefaultRequestHeaders.Authorization = null;
            else
                _client.HttpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
