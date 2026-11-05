
using AutoMapper;
using HR.LeaveManagement.Application.Contracts.Infrastructure;
using HR.LeaveManagement.Application.Contracts.Persistance;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.CreateLeaveRequest.validator;
using HR.LeaveManagement.Application.Features.LeaveRequests.Queries.GetLeaveRequestById;
using HR.LeaveManagement.Application.Models;
using HR.LeaveManagement.Application.Responses;
using HRLeaveManagementDomain;
using MediatR;

namespace HR.LeaveManagement.Application.Features.LeaveRequests.Commands.CreateLeaveRequest
{
    public class CreateLeaveRequestCommandhandler
        : IRequestHandler<CreateLeaveRequestCommand, BaseCommandResponse>
    {
        private readonly ILeaveRequestRepository _leaveRequestRepository;
        private readonly ILeaveTypeRepository _leaveTypeRepository;
        private readonly IMapper _mapper;
        private readonly IEmailSender _emailSender;
        private readonly IMediator _mediator;

        public CreateLeaveRequestCommandhandler(
            ILeaveTypeRepository leaveTypeRepository,
            ILeaveRequestRepository leaveRequestRepository,
            IMapper mapper,
            IMediator mediator,
            IEmailSender emailSender)
        {
            _leaveTypeRepository = leaveTypeRepository;
            _leaveRequestRepository = leaveRequestRepository;
            _mapper = mapper;
            _emailSender = emailSender;
            _mediator = mediator;
        }

        public async Task<BaseCommandResponse> Handle(
            CreateLeaveRequestCommand request,
            CancellationToken cancellationToken)
        {
            var response = new BaseCommandResponse();

            var validator = new CreateLeaveRequestDtoValidator(_leaveTypeRepository);

            var validatorResult = await validator.ValidateAsync(
                request.LeaveRequestDto, cancellationToken);

            if (!validatorResult.IsValid)
            {
                response.Success = false;
                response.Message = "Request Failed";
                response.Errors = validatorResult.Errors
                    .Select(q => q.ErrorMessage).ToList();

                return response;
            }

            if (string.IsNullOrWhiteSpace(request.UserId))
                throw new UnauthorizedAccessException(
                    "Authenticated employee ID is required.");

            var leaveRequest =
                _mapper.Map<LeaveRequest>(request.LeaveRequestDto);

            leaveRequest.RequestingEmployeeId = request.UserId;

           
            leaveRequest.DateRequested = DateTime.UtcNow;

            await _leaveRequestRepository.AddAsync(leaveRequest);

            //var saved = await _mediator.Send(
            //    new GetLeaveRequestIdQueries
            //    {
            //        Id = leaveRequest.Id,
            //        UserId = request.UserId
            //    },
            //    cancellationToken);

            response.Success = true;
            response.Message = "Request Created Successfully";
            response.Id = leaveRequest.Id;
            //response.Data = saved;

            var email = new Email
            {
                To = "employee@example.com",
                Subject = "Leave Request Submitted",
                Body = $"Your leave request for {request.LeaveRequestDto.StartDate:D} to " +
                       $"{request.LeaveRequestDto.EndDate:D} has been submitted successfully."
            };

            try
            {
                await _emailSender.SendEmail(email);
            }
            catch (Exception)
            {
                // Email failure should not fail leave request creation.
            }

            return response;
        }
    }
}
