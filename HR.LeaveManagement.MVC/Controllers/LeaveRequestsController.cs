using HR.LeaveManagement.MVC.Contracts;
using HR.LeaveManagement.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HR.LeaveManagement.MVC.Controllers;

[Authorize]
public class LeaveRequestsController(
    ILeaveRequestService leaveRequestService,
    ILeaveTypeService leaveTypeService) : Controller
{
    // ADMIN: Get all leave requests
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Index()
    {
        var model = await leaveRequestService.GetAdminLeaveRequestList();
        return View("Index",model);
    }

    // EMPLOYEE: Get own leave requests
    [Authorize(Roles = "Employee")]
    [HttpGet]
    public async Task<IActionResult> EmployeeIndex()
    {
        var model = await leaveRequestService.GetUserLeaveRequests();

        return View("EmployeeIndex", model);
    }

    // EMPLOYEE: Create GET
    [Authorize(Roles = "Employee")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateLeaveRequestVM();
        await PopulateLeaveTypes(model);

        return View(model);
    }

    // EMPLOYEE: Create POST
    [HttpPost]
    [Authorize(Roles = "Employee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateLeaveRequestVM model)
    {
        // Breakpoint 1
        if (!ModelState.IsValid)
        {
            await PopulateLeaveTypes(model);
            return View(model);
        }

        // Breakpoint 2
        var response = await leaveRequestService.CreateLeaveRequest(model);

        // Breakpoint 3
        if (!response.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                response.Message ?? response.ValidationErrors);

            await PopulateLeaveTypes(model);
            return View(model);
        }

        return RedirectToAction(nameof(EmployeeIndex));
    }

    // ADMIN: Details
    [Authorize(Roles = "Administrator")]
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await leaveRequestService.GetLeaveRequest(id);

        return model is null ? NotFound() : View(model);
    }

    [Authorize(Roles = "Employee")]
    [HttpGet]
    public async Task<IActionResult> EmployeeDetails(int id)
    {
        var model = await leaveRequestService.GetLeaveRequest(id);

        if (model == null)
            return NotFound();

        return View(model);
    }

    // ADMIN: Approve or reject
    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveRequest(int id, bool approved)
    {
        await leaveRequestService.ApproveLeaveRequest(id, approved);

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task PopulateLeaveTypes(CreateLeaveRequestVM model)
    {
        var leaveTypes = await leaveTypeService.GetLeaveTypes();

        model.LeaveTypes = new SelectList(
            leaveTypes,
            nameof(LeaveTypeVM.Id),
            nameof(LeaveTypeVM.Name),
            model.LeaveTypeId);
    }
}