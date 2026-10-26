using AutoMapper;
using HR.LeaveManagement.Application.Features.LeaveTypes.LeaveType;
using HR.LeaveManagement.Application.Features.LeaveTypes.Requests.Queries;
using HR.LeaveManagement.Application.Persistence.Contracts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HR.LeaveManagement.Application.Features.LeaveTypes.Handlers.Queries
{
    public class GetLeaveTypeDetailRequestHandler : IRequestHandler<GetLeaveTypeDetailRequest, LeaveTypeDto>
    {
        private readonly IMapper _mapper;
        private readonly ILeaveTypeRepository _getLeaveTypeListRequest;

        public GetLeaveTypeDetailRequestHandler(ILeaveTypeRepository getLeaveTypeListRequest, IMapper mapper)
        {
            _mapper = mapper;
            _getLeaveTypeListRequest = getLeaveTypeListRequest;
        }
        public async Task<LeaveTypeDto> Handle(GetLeaveTypeDetailRequest request, CancellationToken cancellationToken)
        {
            var leaveType = await _getLeaveTypeListRequest.GetAsyncById(request.Id);
            return _mapper.Map<LeaveTypeDto>(leaveType);
        }
    }
}
 