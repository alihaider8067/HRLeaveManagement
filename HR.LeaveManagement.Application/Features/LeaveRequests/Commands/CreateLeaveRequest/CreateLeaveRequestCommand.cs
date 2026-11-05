using HR.LeaveManagement.Application.Responses;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveRequests.Commands.CreateLeaveRequest;

public class CreateLeaveRequestCommand: IRequest<BaseCommandResponse>
{
    public string? UserId { get; set; }


    public CreateLeaveRequestDto? LeaveRequestDto { get; set; }

  

}
