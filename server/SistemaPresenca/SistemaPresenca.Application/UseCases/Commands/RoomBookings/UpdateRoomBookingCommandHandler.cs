using FluentValidation;
using LiteBus.Commands.Abstractions;
using Microsoft.Extensions.Logging;
using SistemaPresenca.Application.Mappers;
using SistemaPresenca.Application.Requests.RoomBookings;
using SistemaPresenca.Domain.Enums;
using SistemaPresenca.Domain.Errors;
using SistemaPresenca.Domain.Interfaces.Repositories;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.RoomBookings;

public class UpdateRoomBookingCommandHandler(
    IRoomBookingRepository roomBookingRepository,
    IValidator<UpdateRoomBookingRequest> validator,
    ILogger<UpdateRoomBookingCommandHandler> logger) : ICommandHandler<UpdateRoomBookingCommand, Result>
{
    public async Task<Result> HandleAsync(UpdateRoomBookingCommand command, CancellationToken cancellationToken = default)
    {
        var roomBooking = await roomBookingRepository.GetOneAsync(x => x.Id == command.RoomBookingId, cancellationToken: cancellationToken);
        if (roomBooking is null)
        {
            logger.LogError("RoomBooking with id {RoomBookingId} - not found", command.RoomBookingId);
            return Result<Guid>.Failure(RoomBookingErrors.NotFound);
        }

        var roomBookingUpdateRequest = roomBooking.ToUpdateRequest();

        command.
            PatchRequest
            .ApplyTo(roomBookingUpdateRequest);

        var validationResult = validator.Validate(roomBookingUpdateRequest);
        if (!validationResult.IsValid)
        {
            logger.LogError("Invalid room booking update request for room booking with id {Id}.", command.RoomBookingId);
            return Result.Failure(RoomBookingErrors.InvalidUpdateRequest(string.Join(",", validationResult.Errors)));
        }

        roomBookingUpdateRequest.UpdateEntity(roomBooking);

        var roomBookingWithSameTimeSlot = await roomBookingRepository.GetOneAsync(x =>
            x.RoomId == roomBooking.RoomId &&
            x.StartsAt < roomBooking.EndsAt &&
            x.EndsAt > roomBooking.StartsAt &&
            x.Status == RoomBookingStatus.Scheduled &&
            x.Id != roomBooking.Id,
            cancellationToken: cancellationToken);

        if (roomBookingWithSameTimeSlot is not null)
        {
            logger.LogError("RoomBooking with id {Id} has a time slot conflict.", command.RoomBookingId);
            return Result.Failure(RoomBookingErrors.AlreadyExists);
        }

        await roomBookingRepository.UpdateAsync(roomBooking, cancellationToken);

        logger.LogInformation("RoomBooking with Id {Id} updated successfully.", roomBooking.Id);

        return Result.Success();
    }
}
