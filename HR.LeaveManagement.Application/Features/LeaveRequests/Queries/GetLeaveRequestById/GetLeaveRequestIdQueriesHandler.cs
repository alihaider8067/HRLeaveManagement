using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistance;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveRequests.Queries.GetLeaveRequestById;

internal class GetLeaveRequestIdQueriesHandler : IRequestHandler<GetLeaveRequestIdQueries, LeaveRequestDto>
{
    private readonly IMapper _mapper;
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    public GetLeaveRequestIdQueriesHandler(IMapper mapper, ILeaveRequestRepository leaveRequestRepository)
    {
        _mapper = mapper;
        _leaveRequestRepository = leaveRequestRepository;
    }
    public async Task<LeaveRequestDto> Handle(GetLeaveRequestIdQueries request, CancellationToken cancellationToken)
    {
        var leaveRequest = await _leaveRequestRepository.GetLeaveRequestWithDetails(request.Id);
        return _mapper.Map<LeaveRequestDto>(leaveRequest);
    }
}
