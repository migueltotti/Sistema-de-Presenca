using LiteBus.Commands.Abstractions;
using Microsoft.Extensions.Logging;
using SistemaPresenca.Application.Interfaces;
using SistemaPresenca.Application.Mappers;
using SistemaPresenca.Domain.Entities;
using SistemaPresenca.Domain.Enums;
using SistemaPresenca.Domain.Errors;
using SistemaPresenca.Domain.Interfaces.Repositories;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.RoomBookings;

public class CreateRoomBookingCommandHandler(
    IRoomRepository roomRepository,
    IRoomBookingRepository bookingRepository,
    IUserRepository userRepository,
    IRoomAccessPermissionRepository roomAccessPermissionRepository,
    ISubjectRepository subjectRepository,
    ISessionRepository sessionRepository,
    IUserContextProvider userContextProvider,
    ILogger<CreateRoomBookingCommandHandler> logger) : ICommandHandler<CreateRoomBookingCommand, Result<Guid>>
{
    public async Task<Result<Guid>> HandleAsync(CreateRoomBookingCommand command, CancellationToken cancellationToken = default)
    {
        // TODO: pensar se seria melhor permitir que sejam criados apenas agendamentos pessoais
        // Penso nisso porque caso criemos um agendamento de aula, no handler de criar sessão, já criamos o agendamento de sala
        // e isso daria erro pois ao criar uma sessão, o agendamento de sala já existiria e não permitiria criar a sessão
        var room = await roomRepository.GetOneAsync(x => x.Id == command.Request.RoomId, cancellationToken: cancellationToken);
        if (room is null)
        {
            logger.LogError("Room with id {RoomId} - not found", command.Request.RoomId);
            return Result<Guid>.Failure(RoomErrors.NotFound);
        }

        if (room.Status != RoomStatus.Active)
        {
            logger.LogError("Room with id {RoomId} is inactive.", command.Request.RoomId);
            return Result<Guid>.Failure(RoomAccessPermissionErrors.RoomInactive);
        }

        var existingRoomBooking = await bookingRepository.GetOneAsync(x =>
            x.RoomId == command.Request.RoomId &&
            x.StartsAt < command.Request.EndsAt &&
            x.EndsAt > command.Request.StartsAt &&
            x.Status == RoomBookingStatus.Scheduled,
            cancellationToken: cancellationToken);

        if (existingRoomBooking is not null)
        {
            logger.LogError("A Room Booking already exists for the provided room {RoomId} and time slot.", command.Request.RoomId);
            return Result<Guid>.Failure(RoomBookingErrors.AlreadyExists);
        }

        var user = await userRepository.GetOneAsync(user => user.Id == command.Request.UserId, cancellationToken: cancellationToken);
        if (user is null)
        {
            logger.LogError("User with id {UserId} not found.", command.Request.UserId);
            return Result<Guid>.Failure(RoomAccessPermissionErrors.UserNotFound);
        }

        if (user.Role == UserRole.Student && command.Request.Type == RoomBookingType.Class)
        {
            logger.LogError("User with id {UserId} is a student and cannot create class bookings.", command.Request.UserId);
            return Result<Guid>.Failure(RoomBookingErrors.InvalidBookingRole);
        }

        var permission = await roomAccessPermissionRepository.GetOneAsync(x =>
            x.RoomId == room.Id &&
            x.UserId == command.Request.UserId &&
            x.Active,
            cancellationToken: cancellationToken);

        if (permission is null || !permission.Active)
        {
            logger.LogError("User with id {UserId} has no active permission for room {RoomName}.", command.Request.UserId, command.Request.RoomId);
            return Result<Guid>.Failure(RoomAccessPermissionErrors.PermissionInactive);
        }

        Subject? subject = null;
        if (command.Request.SubjectId.HasValue)
        {
            subject = await subjectRepository.GetOneAsync(x => x.Id == command.Request.SubjectId.Value, includes: ["Professors"], cancellationToken: cancellationToken);
            if (subject is null)
            {
                logger.LogError("Subject with id {SubjectId} not found.", command.Request.SubjectId.Value);
                return Result<Guid>.Failure(SubjectErrors.NotFound);
            }

            if (!subject.Professors.Any(x => x.Id == command.Request.UserId))
            {
                logger.LogError("User with id {UserId} is not the professor for subject {SubjectId}.", command.Request.UserId, command.Request.SubjectId.Value);
                return Result<Guid>.Failure(SubjectErrors.ProfessorMismatch);
            }
        }

        Session? session = null;
        if (command.Request.SessionId.HasValue)
        {
            session = await sessionRepository.GetOneAsync(x => x.Id == command.Request.SessionId.Value, cancellationToken: cancellationToken);
            if (session is null)
            {
                logger.LogError("Session with id {SessionId} not found.", command.Request.SessionId.Value);
                return Result<Guid>.Failure(SessionErrors.NotFound);
            }
        }

        var newRoomBooking = command.Request.ToEntity(subject, session, userContextProvider.User.Id);

        await bookingRepository.AddAsync(newRoomBooking, cancellationToken);

        logger.LogInformation("Room Booking {BookingId} created successfully for room {RoomId} for user {UserId}.", newRoomBooking.Id, newRoomBooking.RoomId, newRoomBooking.ProfessorId);

        return Result<Guid>.Success(newRoomBooking.Id);
    }
}
