using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Persistance;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Queries.GetLeaveAllocationById
{
    internal class GetLeaveAllocationIdQueriesHandler : IRequestHandler<GetLeaveAllocationIdQueries, LeaveAllocationIdDto>
    {
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;
        private readonly IMapper _mapper;
        public GetLeaveAllocationIdQueriesHandler(ILeaveAllocationRepository leaveAllocationRepository, IMapper mapper)
        {
            _leaveAllocationRepository = leaveAllocationRepository;
            _mapper = mapper;
        }
        public async Task<LeaveAllocationIdDto?> Handle(GetLeaveAllocationIdQueries request, CancellationToken cancellationToken)
        {
            var leaveAllocation = request.UserId is null
                ? await _leaveAllocationRepository.GetLeaveAllocationWithDetails(request.Id)
                : await _leaveAllocationRepository.GetLeaveAllocationWithDetails(request.Id, request.UserId);
            if (leaveAllocation is null)
                return null;
            return _mapper.Map<LeaveAllocationIdDto>(leaveAllocation);
        }
    }
}
