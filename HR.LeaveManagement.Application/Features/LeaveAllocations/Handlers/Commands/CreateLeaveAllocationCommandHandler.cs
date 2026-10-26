
using AutoMapper;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Requests.Commands;
using HR.LeaveManagement.Application.Persistence.Contracts;
using HRLeaveManagementDomain;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveAllocations.Handlers.Commands
{
    public class CreateLeaveAllocationCommandHandler
        : IRequestHandler<CreateLeaveAllocationCommand, int>
    {
        private readonly IMapper _mapper;
        private readonly ILeaveAllocationRepository _leaveAllocationRepository;

        public CreateLeaveAllocationCommandHandler(
            IMapper mapper,
            ILeaveAllocationRepository leaveAllocationRepository)
        {
            _mapper = mapper;
            _leaveAllocationRepository = leaveAllocationRepository;
        }

        public async Task<int> Handle(
            CreateLeaveAllocationCommand request,
            CancellationToken cancellationToken)
        {
            var leaveAllocation =
                _mapper.Map<LeaveAllocation>(request.LeaveAllocationDto);

            var newLeaveAllocation =
                await _leaveAllocationRepository.AddAsync(leaveAllocation);

            return newLeaveAllocation.Id;
        }
    }
}
