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
    public async Task<LeaveRequestDto?> Handle(GetLeaveRequestIdQueries request, CancellationToken cancellationToken)
    {
        var leaveRequest = request.UserId is null
            ? await _leaveRequestRepository.GetLeaveRequestWithDetails(request.Id)
            : await _leaveRequestRepository.GetLeaveRequestWithDetails(request.Id, request.UserId);
        if (leaveRequest is null)
            return null;
        return _mapper.Map<LeaveRequestDto>(leaveRequest);
    }
}
