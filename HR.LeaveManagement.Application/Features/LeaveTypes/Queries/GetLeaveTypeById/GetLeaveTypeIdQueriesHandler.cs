using AutoMapper;
using HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeList;
using HR.LeaveManagement.Application.Contracts.Persistance;
using MediatR;

namespace HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeById;

public class GetLeaveTypeIdQueriesHandler : IRequestHandler<GetLeaveTypeIdQueries, LeaveTypeListDto>
{
    private readonly IMapper _mapper;
    private readonly ILeaveTypeRepository _getLeaveTypeListRequest;

    public GetLeaveTypeIdQueriesHandler(ILeaveTypeRepository getLeaveTypeListRequest, IMapper mapper)
    {
        _mapper = mapper;
        _getLeaveTypeListRequest = getLeaveTypeListRequest;
    }
    public async Task<LeaveTypeListDto> Handle(GetLeaveTypeIdQueries request, CancellationToken cancellationToken)
    {
        var leaveType = await _getLeaveTypeListRequest.GetAsyncById(request.Id);
        return _mapper.Map<LeaveTypeListDto>(leaveType);
    }
}
