
namespace HR.LeaveManagement.Application.Features.LeaveRequests.Commands.CreateLeaveRequest
{
    public class CreateLeaveRequestDto
    {   
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        //public DateTime DateRequested { get; set; }
        public string? RequestComments { get; set; }
        public int LeaveTypeId { get; set; }
      
    }
}
