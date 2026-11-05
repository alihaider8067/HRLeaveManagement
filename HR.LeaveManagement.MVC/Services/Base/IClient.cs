namespace HR.LeaveManagement.MVC.Services.Base;

using System.Net.Http;


    public partial interface IClient
    {
        public HttpClient HttpClient { get; }

    }
