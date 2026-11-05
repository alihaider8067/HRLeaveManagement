using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.CreateLeaveRequest;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.DeleteLeaveRequest;
using HR.LeaveManagement.Application.Features.LeaveRequests.Commands.UpdateLeaveRequest;
using HR.LeaveManagement.Application.Features.LeaveRequests.Queries.GetLeaveRequestById;
using HR.LeaveManagement.Application.Features.LeaveRequests.Queries.GetLeaveRequestList;
using HR.LeaveManagement.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Claims;

namespace HR.LeaveManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LeaveRequestController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveRequestController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpGet]
    public async Task<ActionResult<List<LeaveRequestListDto>>> Get(
        bool isLoggedInUser = false)
    {
        var isAdministrator = User.IsInRole("Administrator");
        var isEmployee = User.IsInRole("Employee");

        if (!isAdministrator && !isEmployee)
            return Forbid();

        if (isAdministrator && isLoggedInUser)
            return BadRequest(
                "Administrators cannot request employee-scoped results.");

        string? userId = null;

        if (isEmployee)
            userId = GetUserId();

        if (isEmployee && userId is null)
            return Unauthorized();

        var leaveRequests = await _mediator.Send(
            new GetLeaveRequestListRequest
            {
                UserId = userId
            });

        return Ok(leaveRequests);
    }



    [HttpGet("{id}")]
    public async Task<ActionResult<LeaveRequestDto>> Get(int id)
    {
        var isAdministrator = User.IsInRole("Administrator");

        var leaveRequest = await _mediator.Send(
            new GetLeaveRequestIdQueries
            {
                Id = id,
                UserId = isAdministrator ? null : GetUserId()
            });

        return leaveRequest is null
            ? NotFound()
            : Ok(leaveRequest);
    }

    // POST api/<LeaveRequestsController>
    [HttpPost]
    [Authorize(Roles = "Employee")]
    public async Task<ActionResult<BaseCommandResponse>> Post([FromBody] CreateLeaveRequestDto leaveRequest)
    {
        var command = new CreateLeaveRequestCommand { LeaveRequestDto = leaveRequest, UserId = GetUserId() };
        var repsonse = await _mediator.Send(command);
        return Ok(repsonse);
    }

    // PUT api/<LeaveRequestsController>/5
    [HttpPut("{id}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult> Put(int id, [FromBody] UpdateLeaveRequestDto leaveRequest)
    {
        var command = new UpdateLeaveRequestsCommand { Id = id, LeaveRequestDto = leaveRequest };
        await _mediator.Send(command);
        return NoContent();
    }

    // PUT api/<LeaveRequestsController>/changeapproval/5
    [HttpPut("changeapproval/{id}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult> ChangeApproval(int id, [FromBody] ChangeLeaveRequestApprovalDto changeLeaveRequestApproval)
    {
        var command = new UpdateLeaveRequestsCommand { Id = id, ChangeLeaveRequestApprovalDto = changeLeaveRequestApproval };
        await _mediator.Send(command);
        return NoContent();
    }

    // DELETE api/<LeaveRequestsController>/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult> Delete(int id)
    {
        var command = new DeleteLeaveRequestCommand { Id = id };
        await _mediator.Send(command);
        return NoContent();
    }

    private string? GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub");
}
