using LiteBus.Commands.Abstractions;
using Microsoft.Extensions.Logging;
using SistemaPresenca.Application.Interfaces;
using SistemaPresenca.Domain.Errors;
using SistemaPresenca.Domain.Interfaces.Repositories;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.RoomBookings;

public class DeleteRoomBookingCommandHandler(
    IRoomBookingRepository roomBookingRepository,
    IUserContextProvider userContextProvider,
    ILogger<DeleteRoomBookingCommandHandler> logger) : ICommandHandler<DeleteRoomBookingCommand, Result>
{
    public async Task<Result> HandleAsync(DeleteRoomBookingCommand command, CancellationToken cancellationToken = default)
    {
        var roomBooking = await roomBookingRepository.GetOneAsync(x => x.Id == command.RoomBookingId, cancellationToken: cancellationToken);
        if (roomBooking is null)
        {
            logger.LogError("Room booking with id {RoomBookingId} not found", command.RoomBookingId);
            return Result.Failure(RoomBookingErrors.NotFound);
        }

        await roomBookingRepository.DeleteAsync(roomBooking, userContextProvider.User.Id, cancellationToken);

        logger.LogInformation("Room booking with id {RoomBookingId} deleted successfully", command.RoomBookingId);

        return Result.Success();
    }
}
