using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistance;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeList;

public class GetLeaveTypeListQueriesHandler : IRequestHandler<GetLeaveTypeListQueries, List<LeaveTypeListDto>>
{
    private readonly IMapper _mapper;
    private readonly ILeaveTypeRepository _getLeaveTypeListRequest;

    public GetLeaveTypeListQueriesHandler(ILeaveTypeRepository getLeaveTypeListRequest, IMapper mapper)
    {
        _mapper = mapper;
        _getLeaveTypeListRequest = getLeaveTypeListRequest;
    }
    public async Task<List<LeaveTypeListDto>> Handle(GetLeaveTypeListQueries request, CancellationToken cancellationToken)
    {
        var leaveTypes = await _getLeaveTypeListRequest.GetAllAsync();
        return _mapper.Map<List<LeaveTypeListDto>>(leaveTypes);
    }
}
