using LiteBus.Commands.Abstractions;
using Microsoft.Extensions.Logging;
using SistemaPresenca.Application.Interfaces;
using SistemaPresenca.Application.Mappers;
using SistemaPresenca.Application.Responses.Session;
using SistemaPresenca.Domain.Entities;
using SistemaPresenca.Domain.Enums;
using SistemaPresenca.Domain.Errors;
using SistemaPresenca.Domain.Interfaces.Repositories;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.Sessions;

public class CreateSessionCommandHandler(
    IUserContextProvider userContextProvider,
    ISessionRepository sessionRepository,
    ISubjectRepository subjectRepository,
    IRoomRepository roomRepository,
    IRoomBookingRepository roomBookingRepository,
    ILogger<CreateSessionCommandHandler> logger) : ICommandHandler<CreateSessionCommand, Result<CreateSessionResponse>>
{
    public async Task<Result<CreateSessionResponse>> HandleAsync(CreateSessionCommand command, CancellationToken cancellationToken = default)
    {
        var subject = await subjectRepository.GetOneAsync(x => 
            x.Id == command.Request.SubjectId, 
            includes: ["Professors", "Students"],
            cancellationToken: cancellationToken);

        if (subject is null)
        {
            logger.LogError("Subject with id {SubjectId} - not found", command.Request.SubjectId);
            return Result<CreateSessionResponse>.Failure(SubjectErrors.NotFound);
        }

        if (!subject.Students.Any())
        {
            logger.LogError("Subject with id {SubjectId} must have at least one student to create a session.", command.Request.SubjectId);
            return Result<CreateSessionResponse>.Failure(SubjectErrors.StudentsRequiredToCreateSession);
        }

        var room = await roomRepository.GetOneAsync(x => x.Id == command.Request.RoomId, cancellationToken: cancellationToken);
        if (room is null)
        {
            logger.LogError("Room with id {RoomId} - not found", command.Request.RoomId);
            return Result<CreateSessionResponse>.Failure(RoomErrors.NotFound);
        }

        var existingRoomBooking = await roomBookingRepository.GetOneAsync(x =>
            x.RoomId == command.Request.RoomId &&
            x.StartsAt < new DateTime(command.Request.Date, command.Request.ScheduledEndTime, DateTimeKind.Utc) &&
            x.EndsAt > new DateTime(command.Request.Date, command.Request.ScheduledStartTime, DateTimeKind.Utc),
            cancellationToken: cancellationToken);

        if (existingRoomBooking is not null)
        {
            logger.LogError("A Room Booking already exists for the provided room {RoomId} and time slot.", command.Request.RoomId);
            return Result<CreateSessionResponse>.Failure(RoomBookingErrors.AlreadyExists);
        }

        var userId = userContextProvider.User.Id;
        if (userContextProvider.User.Role is UserRole.Professor && !subject.Professors.Any(x => x.Id == userId))
        {
            logger.LogError("Professor {ProfessorId} does not teach the provided Subject {SubjectId}", userId, subject.Id);
            return Result<CreateSessionResponse>.Failure(SubjectErrors.ProfessorMismatch);
        }

        var newSession = command.Request.ToEntity(userContextProvider.User.Id);

        newSession.Attendances.AddRange(subject.Students
            .Select(student => new Attendance(newSession.Id, student.Id)));

        newSession.RoomBooking = newSession.ToSessionRoomBooking(subject.Professors.FirstOrDefault(), userId, command.Request.AutoStartAttendance);

        await sessionRepository.AddAsync(newSession, cancellationToken);

        logger.LogInformation("Session {SessionId} created successfully by {UserEmail}.", newSession.Id, userContextProvider.User.Email);

        return Result<CreateSessionResponse>.Success(new CreateSessionResponse(newSession.Id));
    }
}
