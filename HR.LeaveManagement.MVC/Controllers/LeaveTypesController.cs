
using HR.LeaveManagement.MVC.Contracts;
using HR.LeaveManagement.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace HR.LeaveManagement.MVC.Controllers;

public class LeaveTypesController(
    ILeaveTypeService leaveTypeService,
    ILeaveAllocationService allocationService) : Controller
{
    // Employee + Administrator
    [Authorize(Roles = "Employee,Administrator")]
    public async Task<IActionResult> Index()
    {
        var leaveTypes = await leaveTypeService.GetLeaveTypes();

        if (User.IsInRole("Employee"))
            return View("EmployeeIndex", leaveTypes);

        return View("Index", leaveTypes);
    }

    // Employee + Administrator
    [Authorize(Roles = "Employee,Administrator")]
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var leaveType = await leaveTypeService.GetLeaveTypeDetails(id);

        return leaveType is null ? NotFound() : View(leaveType);
    }

    // Administrator Only
    [Authorize(Roles = "Administrator")]
    [HttpGet]
    public IActionResult Create() => View(new CreateLeaveTypeVM());

    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateLeaveTypeVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var response = await leaveTypeService.CreateLeaveType(model);

        if (!response.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                response.Message ?? response.ValidationErrors);

            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    // Administrator Only
    [Authorize(Roles = "Administrator")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var leaveType = await leaveTypeService.GetLeaveTypeDetails(id);

        return leaveType is null ? NotFound() : View(leaveType);
    }

    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LeaveTypeVM model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var response = await leaveTypeService.UpdateLeaveType(id, model);

        if (!response.Success)
        {
            ModelState.AddModelError(
                string.Empty,
                response.Message ?? response.ValidationErrors);

            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    // Administrator Only
    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var response = await leaveTypeService.DeleteLeaveType(id);

        if (!response.Success)
            TempData["Error"] = response.Message ?? response.ValidationErrors;

        return RedirectToAction(nameof(Index));
    }

    // Administrator Only
    [Authorize(Roles = "Administrator")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Allocate(int id)
    {
        var response = await allocationService.CreateLeaveAllocations(id);

        TempData[response.Success ? "Success" : "Error"] =
            response.Success
                ? "Leave allocations created."
                : response.Message ?? response.ValidationErrors;

        return RedirectToAction(nameof(Index));
    }
}
