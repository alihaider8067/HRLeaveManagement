namespace HR.LeaveManagement.MVC.Services.Base;

using HR.LeaveManagement.MVC.Contracts;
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
