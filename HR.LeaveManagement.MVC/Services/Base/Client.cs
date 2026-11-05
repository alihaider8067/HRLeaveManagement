namespace HR.LeaveManagement.MVC.Services.Base;

using System.Net.Http;



    public partial class Client : IClient
    {
        public HttpClient HttpClient
        {
            get
            {
                return _httpClient;
            }
        }
    }
