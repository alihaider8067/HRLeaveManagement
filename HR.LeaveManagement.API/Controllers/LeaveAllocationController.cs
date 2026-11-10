using HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.CreateLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.DeleteLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Commands.UpdateLeaveAllocation;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Queries.GetLeaveAllocationById;
using HR.LeaveManagement.Application.Features.LeaveAllocations.Queries.GetLeaveAllocationList;
using HR.LeaveManagement.Application.Responses;
using MediatR;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace HR.LeaveManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LeaveAllocationController : ControllerBase
{

    private readonly IMediator _mediator;

    public LeaveAllocationController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<GetLeaveAllocationListDto>>> Get(
       bool isLoggedInUser = false)
    {
        var isAdministrator = User.IsInRole("Administrator");

        // Employee sirf apni allocations dekh sakta hai
        if (!isAdministrator && !isLoggedInUser)
            return Forbid();

        string? userId = null;

        // Admin + isLoggedInUser=false  => userId null rahega (sab ki list)
        // Baaki sab cases mein login user ki apni list
        if (isLoggedInUser || !isAdministrator)
        {
            userId = GetUserId();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();
        }

        var leaveAllocations = await _mediator.Send(
            new GetLeaveAllocationListRequest { UserId = userId });

        return Ok(leaveAllocations);
    }

    // GET api/<LeaveAllocationsController>/5
    [HttpGet("{id}")]
    [Authorize(Roles = "Employee,Administrator")]
    public async Task<ActionResult<GetLeaveAllocationListDto>> Get(int id)
    {
        var leaveAllocation = await _mediator.Send(new GetLeaveAllocationIdQueries
        {
            Id = id,
            UserId = User.IsInRole("Administrator") ? null : GetUserId()
        });
        return leaveAllocation is null ? NotFound() : Ok(leaveAllocation);
    }
    [HttpPost]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult> Post(CreateLeaveAllocationDto leaveAllocation)
    {
        var command = new CreateLeaveAllocationCommand { LeaveAllocationDto = leaveAllocation };
        await _mediator.Send(command);
        return NoContent();
    }

    // PUT api/<LeaveAllocationsController>/5
    [HttpPut]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult> Put([FromBody] UpdateLeaveAllocationDto leaveAllocation)
    {
        var command = new UpdateLeaveAllocationCommand { LeaveAllocationDto = leaveAllocation };
        await _mediator.Send(command);
        return NoContent();
    }

    // DELETE api/<LeaveAllocationsController>/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult> Delete(int id)
    {
        var command = new DeleteLeaveAllocationCommand { Id = id };
        await _mediator.Send(command);
        return NoContent();
    }


    private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub");
}
