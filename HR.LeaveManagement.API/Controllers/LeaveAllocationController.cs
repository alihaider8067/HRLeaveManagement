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
    public async Task<ActionResult<List<GetLeaveAllocationListDto>>> Get(bool isLoggedInUser = false)
    {
        var isAdministrator = User.IsInRole("Administrator");
        if (!isAdministrator && !isLoggedInUser)
            return Forbid();
        var userId = isAdministrator && !isLoggedInUser ? null : GetUserId();
        if (userId is null)
            return Unauthorized();
        var leaveAllocations = await _mediator.Send(new GetLeaveAllocationListRequest { UserId = userId });
        //{ IsLoggedInUser = isLoggedInUser });
        return leaveAllocations;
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

    // POST api/<LeaveAllocationsController>
    [HttpPost]

    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseCommandResponse>> Post([FromBody] CreateLeaveAllocationDto leaveAllocation)
    {
        var command = new CreateLeaveAllocationCommand { LeaveAllocationDto = leaveAllocation };
        var repsonse = await _mediator.Send(command);
        return Ok(repsonse);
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
