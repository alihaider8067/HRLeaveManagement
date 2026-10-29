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
        public async Task<LeaveAllocationIdDto> Handle(GetLeaveAllocationIdQueries request, CancellationToken cancellationToken)
        {
            var leaveAllocation = await _leaveAllocationRepository.GetLeaveAllocationWithDetails(request.Id);
            return _mapper.Map<LeaveAllocationIdDto>(leaveAllocation);
        }
    }
}
