using HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeList;
using MediatR;
namespace HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeById;

public class GetLeaveTypeIdQueries : IRequest<LeaveTypeListDto>
{
public int Id
{
    get; set;
}
}