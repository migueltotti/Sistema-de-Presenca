using LiteBus.Commands.Abstractions;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.RoomBookings;

public sealed record DeleteRoomBookingCommand(Guid RoomBookingId) : ICommand<Result>;