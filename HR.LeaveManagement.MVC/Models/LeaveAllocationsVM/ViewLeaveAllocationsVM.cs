namespace HR.LeaveManagement.MVC.Models.LeaveAllocationsVM;


public class ViewLeaveAllocationsVM
{
    public string? EmployeeId { get; set; }
    public List<LeaveAllocationVM>? LeaveAllocations { get; set; }
}