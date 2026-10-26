using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using HRLeaveManagementDomain;
using HR.LeaveManagement.Application.DTOs.Common;
using HR.LeaveManagement.Application.Features.LeaveRequests.LeaveRequest;
using HR.LeaveManagement.Application.Features.LeaveAllocations.LeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveTypes.LeaveType;
namespace HR.LeaveManagement.Application.Profiles
{
    public class MappingProfiles :Profile
    {
        public MappingProfiles()
        {
            CreateMap<LeaveRequest, LeaveRequestDto>().ReverseMap();
            CreateMap<LeaveRequest, LeaveRequestListDto>().ReverseMap();
            CreateMap<LeaveType, LeaveTypeDto>().ReverseMap();
            CreateMap<LeaveAllocation, LeaveAllocationDto>().ReverseMap();

        }

      
    }
}
