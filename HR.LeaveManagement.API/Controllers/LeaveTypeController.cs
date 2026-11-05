

using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.CreateLeaveType;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.DeleteLeaveType;
using HR.LeaveManagement.Application.Features.LeaveTypes.Commands.UpdateLeaveType;
using HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeById;
using HR.LeaveManagement.Application.Features.LeaveTypes.Queries.GetLeaveTypeList;
using HR.LeaveManagement.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
namespace HR.LeaveManagement.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LeaveTypeController : ControllerBase
{
    private readonly IMediator _mediator;

    public LeaveTypeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<List<LeaveTypeListDto>>> GetAllAsync()
    {
        var leaveTypes = await _mediator.Send(new GetLeaveTypeListQueries());
        return Ok(leaveTypes);
    }

    // GET api/<LeaveTypesController>/5
    [HttpGet("{id}")] 
    public async Task<ActionResult<LeaveTypeListDto>> Get(int id)
    {
        var leaveType = await _mediator.Send(new GetLeaveTypeIdQueries { Id = id });
        return Ok(leaveType);
    }

    [HttpPost]
    [ProducesResponseType(typeof(BaseCommandResponse), 200)]
    [ProducesResponseType(400)]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult<BaseCommandResponse>> Post(
       [FromBody] CreateLeaveTypeDto leaveType)
    {
        var command = new CreateLeaveTypeCommand
        {
            LeaveTypeDto = leaveType
        };

        var id = await _mediator.Send(command);

        var response = new BaseCommandResponse
        {
            Success = true,
            Id = id,
            Message = "Leave Type Created Successfully"
        };

        return Ok(response);
    }

    // PUT api/<LeaveTypesController>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult> Put(int id, [FromBody] UpdateLeaveTypeDto leaveType)
    {
        leaveType.Id = id;
        var command = new UpdateLeaveTypeCommand { LeaveTypeDto = leaveType };
        await _mediator.Send(command);
        return NoContent();
    }

    // DELETE api/<LeaveTypesController>/5
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesDefaultResponseType]
    [Authorize(Roles = "Administrator")]
    public async Task<ActionResult> Delete(int id)
    {
        var command = new DeleteLeaveTypeCommand { Id = id };
        await _mediator.Send(command);
        return NoContent();
    }

}
