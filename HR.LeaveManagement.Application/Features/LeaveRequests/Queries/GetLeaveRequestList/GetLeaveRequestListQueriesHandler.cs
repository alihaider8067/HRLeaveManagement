using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistance;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveRequests.Queries.GetLeaveRequestList;

internal class GetLeaveRequestListQueriesHandler : IRequestHandler<GetLeaveRequestListRequest, List<LeaveRequestListDto>>
{
    private readonly IMapper _mapper;
    private readonly ILeaveRequestRepository _leaveRequestRepository; 
    public GetLeaveRequestListQueriesHandler ( ILeaveRequestRepository leaveRequestRepository , IMapper mapper )
    {
        _leaveRequestRepository = leaveRequestRepository;
        _mapper = mapper;
    }
    public async Task<List<LeaveRequestListDto>> Handle(GetLeaveRequestListRequest request, CancellationToken cancellationToken)
    {
        var leaveRequests = request.UserId is null
            ? await _leaveRequestRepository.GetLeaveRequestsWithDetails()
            : await _leaveRequestRepository.GetLeaveRequestsWithDetails(request.UserId);
        return _mapper.Map<List<LeaveRequestListDto>>(leaveRequests);
    }
}
