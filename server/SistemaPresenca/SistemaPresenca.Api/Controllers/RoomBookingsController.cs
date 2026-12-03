using LiteBus.Commands.Abstractions;
using LiteBus.Queries.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using SistemaPresenca.Application.Requests.RoomBookings;
using SistemaPresenca.Application.Responses.RoomBookings;
using SistemaPresenca.Application.UseCases.Commands.RoomBookings;
using SistemaPresenca.Application.UseCases.Queries.RoomBookings;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Api.Controllers;

[ApiController]
[Route("api/v1/room-bookings")]
public class RoomBookingsController(IQueryMediator queryMediator, ICommandMediator commandMediator) : ControllerBase
{
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(IEnumerable<GetRoomBookingResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetRoomBookingsAsync([FromQuery] GetRoomBookingsRequest request, CancellationToken cancellationToken)
    {
        var result = await queryMediator.QueryAsync(new GetRoomBookingsQuery(request), cancellationToken);

        return Ok(result);
    }

    [HttpPost]
    [Authorize("AdminOrProfessor")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Error), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateRoomBookingAsync([FromBody] CreateRoomBookingRequest request, CancellationToken cancellationToken)
    {
        var result = await commandMediator.SendAsync(new CreateRoomBookingCommand(request), cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Created("", result.Data);
    }

    [HttpPatch("{id:guid}")]
    [Authorize("AdminOrProfessor")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Error), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [Consumes("application/json-patch+json")]
    public async Task<IActionResult> UpdateRoomBookingAsync([FromRoute] Guid id, [FromBody] JsonPatchDocument<UpdateRoomBookingRequest> request, CancellationToken cancellationToken)
    {
        var result = await commandMediator.SendAsync(new UpdateRoomBookingCommand(id, request), cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok();
    }

    [HttpDelete("{id:guid}")]
    [Authorize("Admin")]
    [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Error), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteRoomBookingAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await commandMediator.SendAsync(new DeleteRoomBookingCommand(id), cancellationToken);

        if (result.IsFailure)
        {
            return NotFound(result.Error);
        }

        return Ok();
    }
}
