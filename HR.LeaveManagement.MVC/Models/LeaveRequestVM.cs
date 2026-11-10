using HR.LeaveManagement.MVC.Models.LeaveAllocationsVM;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HR.LeaveManagement.MVC.Models;

public class LeaveRequestVM : CreateLeaveRequestVM
{
   
        public int Id { get; set; }

        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Date Requested")]
        public DateTime DateRequested { get; set; }

        [Display(Name = "Leave Type")]
        public string LeaveTypeName { get; set; } = string.Empty;

        [Display(Name = "Comments")]
        public string? RequestComments { get; set; }

        public bool? Approved { get; set; }
        public bool Cancelled { get; set; }
       public String? Employee { get; internal set; }
}

public class CreateLeaveRequestVM
{
    [Display(Name = "Start Date")]
    [Required]
    public DateTime StartDate { get; set; }

    [Display(Name = "End Date")]
    [Required]
    public DateTime EndDate { get; set; }

    [ValidateNever]
    public SelectList LeaveTypes { get; set; }

    [Display(Name = "Leave Type")]
    [Required]
    public int LeaveTypeId { get; set; }

    [Display(Name = "Comments")]
    [MaxLength(300)]
    public string RequestComments { get; set; }
}




public class EmployeeLeaveRequestViewVM
{
    public List<LeaveAllocationVM> LeaveAllocations { get; set; }
    public List<LeaveRequestVM> LeaveRequests { get; set; }
}
