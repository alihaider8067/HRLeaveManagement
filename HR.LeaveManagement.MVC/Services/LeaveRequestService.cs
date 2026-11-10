using AutoMapper;
using HR.LeaveManagement.MVC.Contracts;
using HR.LeaveManagement.MVC.Models;
using HR.LeaveManagement.MVC.Models.LeaveAllocationsVM;
using HR.LeaveManagement.MVC.Services.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HR.LeaveManagement.MVC.Services
{
    public class LeaveRequestService : BaseHttpService, ILeaveRequestService
    {
        private readonly ILocalStorageService _localStorageService;
        private readonly IMapper _mapper;
        private readonly Client _httpclient;

        public LeaveRequestService(IMapper mapper, Client httpclient, ILocalStorageService localStorageService) : base(httpclient, localStorageService)
        {
            this._localStorageService = localStorageService;
            this._mapper = mapper;
            this._httpclient = httpclient;
        }

        public async Task ApproveLeaveRequest(int id, bool approved)
        {
            AddBearerToken();
            try
            {
                var request = new ChangeLeaveRequestApprovalDto { Approved = approved, Id = id };
                await _client.ChangeapprovalAsync(id, request);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<Response<int>> CreateLeaveRequest(
     CreateLeaveRequestVM leaveRequest)
        {
            var response = new Response<int>();

            try
            {
                var createLeaveRequest =
                    _mapper.Map<CreateLeaveRequestDto>(leaveRequest);

                AddBearerToken();

                var apiResponse =
                    await _client.LeaveRequestPOSTAsync(createLeaveRequest);

                Console.WriteLine($"API Success: {apiResponse.Success}");

                if (apiResponse.Success)
                {
                    response.Data = apiResponse.Id;
                    response.Success = true;
                    response.Message = "Leave request created successfully.";
                }
                else
                {
                    response.Success = false;

                    if (apiResponse.Errors != null)
                    {
                        foreach (var error in apiResponse.Errors)
                        {
                            response.ValidationErrors += error
                                + Environment.NewLine;
                        }
                    }

                    response.Message = response.ValidationErrors;
                }

                return response;
            }
            catch (ApiException ex)
            {
                Console.WriteLine($"API Status: {ex.StatusCode}");
                Console.WriteLine($"API Error: {ex.Response}");

                return ConvertApiExceptions<int>(ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex}");

                response.Success = false;
                response.Message = ex.Message;

                return response;
            }
        }

        public Task DeleteLeaveRequest(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<AdminLeaveRequestViewVM> GetAdminLeaveRequestList()
        {
            

            var leaveRequests = await _client.LeaveRequestAllAsync(isLoggedInUser: false)
                                ?? new List<LeaveRequestListDto>();

            return new AdminLeaveRequestViewVM
            {
                TotalRequests = leaveRequests.Count,
                ApprovedRequests = leaveRequests.Count(q => q.Approved == true),
                PendingRequests = leaveRequests.Count(q => q.Approved == null),
                RejectedRequests = leaveRequests.Count(q => q.Approved == false),
                LeaveRequests = leaveRequests.Select(r => new LeaveRequestVM
                {
                    Id = r.Id,
                    StartDate = r.StartDate.DateTime,
                    EndDate = r.EndDate.DateTime,
                    DateRequested = r.DateRequested.DateTime,
                    LeaveTypeName = r.LeaveType?.Name ?? "Unknown Leave Type",
                    Approved = r.Approved,
                    Cancelled = !string.IsNullOrEmpty(r.Cancelled) && r.Cancelled != "false"
                }).ToList()
            };
        }
        public async Task<LeaveRequestVM> GetLeaveRequest(int id)
        {
            AddBearerToken();
            var leaveRequest = await _client.LeaveRequestGETAsync(id);
            return _mapper.Map<LeaveRequestVM>(leaveRequest);
        }

        public async Task<EmployeeLeaveRequestViewVM> GetUserLeaveRequests()
        {
            AddBearerToken();
            var leaveRequests = await _client.LeaveRequestAllAsync(isLoggedInUser: true);
            var allocations = await _client.LeaveAllocationAllAsync(isLoggedInUser: true);
            var model = new EmployeeLeaveRequestViewVM
            {
                LeaveAllocations = _mapper.Map<List<LeaveAllocationVM>>(allocations),
                LeaveRequests = _mapper.Map<List<LeaveRequestVM>>(leaveRequests)
            };

            return model;
        }
    }
}
