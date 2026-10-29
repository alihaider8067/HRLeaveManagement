using AutoMapper;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.CreateLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.UpdateLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Queries.GetLeaveAllocationById;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.CreateLeaveRequest;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.UpdateLeaveRequest;
using HR.LeaveManagement.Application.Features.LeaveRequests.Queries.GetLeaveRequestById;
using HR.LeaveManagement.Application.Features.LeaveRequests.Queries.GetLeaveRequestList;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.UpdateLeaveType;
using HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeList;
using HRLeaveManagementDomain;

namespace HR.LeaveManagement.Application.Profiles;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        // LeaveType
        CreateMap<LeaveType, LeaveTypeListDto>().ReverseMap();
        CreateMap<CreateLeaveTypeDto, LeaveType>();          // fixes your current error
        CreateMap<UpdateLeaveTypeDto, LeaveType>();

        // LeaveAllocation
        CreateMap<LeaveAllocation, LeaveAllocationIdDto>().ReverseMap();
        CreateMap<CreateLeaveAllocationDto, LeaveAllocation>();
        CreateMap<UpdateLeaveAllocationDto, LeaveAllocation>();

        // LeaveRequest
        CreateMap<LeaveRequest, LeaveRequestDto>().ReverseMap();
        CreateMap<LeaveRequest, LeaveRequestListDto>().ReverseMap();
        CreateMap<CreateLeaveRequestDto, LeaveRequest>();
        CreateMap<UpdateLeaveRequestDto, LeaveRequest>();
    }
}