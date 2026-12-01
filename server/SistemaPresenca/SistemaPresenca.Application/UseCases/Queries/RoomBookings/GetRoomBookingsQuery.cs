using LiteBus.Queries.Abstractions;
using SistemaPresenca.Application.Requests.RoomBookings;
using SistemaPresenca.Application.Responses.RoomBookings;

namespace SistemaPresenca.Application.UseCases.Queries.RoomBookings;

public sealed record GetRoomBookingsQuery(GetRoomBookingsRequest Request) : IQuery<IEnumerable<GetRoomBookingResponse>>;