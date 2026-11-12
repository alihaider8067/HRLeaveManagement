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
    public class LeaveAllocationService : BaseHttpService, ILeaveAllocationService
    {
       
        private readonly ILocalStorageService _sessionStorageService;
        private readonly Client _httpclient;

        public LeaveAllocationService(Client httpclient, ILocalStorageService sessionStorageService) : base(httpclient, sessionStorageService)
        {
            this._sessionStorageService = sessionStorageService;
            this._httpclient = httpclient;
        }

        public async Task<List<LeaveAllocationVM>> GetLeaveAllocations(bool isLoggedInUser)
        {
            AddBearerToken();
            var allocations = await _client.LeaveAllocationAllAsync(isLoggedInUser);
            return allocations.Select(allocation => new LeaveAllocationVM
            {
                Id = allocation.Id,
                NumberOfDays = allocation.NumberOfDays,
                LeaveTypeId = allocation.LeaveTypeId,
                Period = allocation.Period,
                LeaveType = allocation.LeaveType is null ? null : new LeaveTypeVM
                {
                    Id = allocation.LeaveType.Id,
                    Name = allocation.LeaveType.Name,
                    DefaultDays = allocation.LeaveType.DefaultDays
                }
            }).ToList();
        }

        public async Task<Response<int>> UpdateLeaveAllocation(UpdateLeaveAllocationVM model)
        {
            try
            {
                AddBearerToken();
                await _client.LeaveAllocationPUTAsync(new UpdateLeaveAllocationDto
                {
                    Id = model.Id,
                    NumberOfDays = model.NumberOfDays,
                    LeaveTypeId = model.LeaveType?.Id ?? 0,
                    Period = DateTime.UtcNow.Year
                });
                return new Response<int> { Success = true, Data = model.Id };
            }
            catch (ApiException ex) { return ConvertApiExceptions<int>(ex); }
        }

        public async Task<Response<int>> DeleteLeaveAllocation(int id)
        {
            try
            {
                AddBearerToken();
                await _client.LeaveAllocationDELETEAsync(id);
                return new Response<int> { Success = true, Data = id };
            }
            catch (ApiException ex) { return ConvertApiExceptions<int>(ex); }
        }

        public async Task<Response<int>> CreateLeaveAllocations(int leaveTypeId)
        {
            try
            {
                var createLeaveAllocation = new CreateLeaveAllocationDto
                {
                    LeaveTypeId = leaveTypeId,
                    NumberOfDays = 0,
                    Period = DateTime.UtcNow.Year
                };

                AddBearerToken();
                await _client.LeaveAllocationPOSTAsync(createLeaveAllocation);

                return new Response<int> { Success = true };
            }
            catch (ApiException ex) when (ex.StatusCode == 204)
            {
                
                return new Response<int> { Success = true };
            }
            catch (ApiException ex)
            {
                return ConvertApiExceptions<int>(ex);
            }
        }
    }
}
