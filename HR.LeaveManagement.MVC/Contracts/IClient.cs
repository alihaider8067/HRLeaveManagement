namespace HR.LeaveManagement.MVC.Contracts;

using System.Net.Http;


    public partial interface IClient
    {
        public HttpClient HttpClient { get; }

    }
