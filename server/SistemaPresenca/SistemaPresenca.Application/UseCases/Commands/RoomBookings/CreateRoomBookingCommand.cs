using LiteBus.Commands.Abstractions;
using SistemaPresenca.Application.Requests.RoomBookings;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.RoomBookings;

public sealed record CreateRoomBookingCommand(CreateRoomBookingRequest Request) : ICommand<Result<Guid>>;