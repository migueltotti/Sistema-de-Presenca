using LiteBus.Queries.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPresenca.Application.Requests.RoomBookings;
using SistemaPresenca.Application.Responses.RoomBookings;
using SistemaPresenca.Application.UseCases.Queries.RoomBookings;

namespace SistemaPresenca.Api.Controllers;

[ApiController]
[Route("api/v1/room-bookings")]
public class RoomBookingsController(IQueryMediator queryMediator) : ControllerBase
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
}
