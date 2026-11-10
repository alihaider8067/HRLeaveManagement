using HR.LeaveManagement.MVC.Contracts;
using HR.LeaveManagement.MVC.Models;
using HR.LeaveManagement.MVC.Models.LeaveAllocationsVM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.MVC.Controllers;

//[Authorize]
public class LeaveAllocationsController(ILeaveAllocationService service) : Controller
{

    [HttpGet]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> Index()
    {
      
        var allocations = await service.GetLeaveAllocations(false);
        return View(allocations);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UpdateLeaveAllocationVM model)
    {
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Index));
        var response = await service.UpdateLeaveAllocation(model);
        TempData[response.Success ? "Success" : "Error"] = response.Success ? "Allocation updated." : response.Message ?? response.ValidationErrors;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Administrator")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await service.DeleteLeaveAllocation(id);
        TempData[response.Success ? "Success" : "Error"] = response.Success ? "Allocation deleted." : response.Message ?? response.ValidationErrors;
        return RedirectToAction(nameof(Index));
    }

}