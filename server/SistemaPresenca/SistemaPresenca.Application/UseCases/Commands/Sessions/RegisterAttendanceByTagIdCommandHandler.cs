using LiteBus.Commands.Abstractions;
using Microsoft.Extensions.Logging;
using SistemaPresenca.Domain.Enums;
using SistemaPresenca.Domain.Errors;
using SistemaPresenca.Domain.Interfaces.Repositories;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.Sessions;

public sealed class RegisterAttendanceByTagIdCommandHandler(
    ISessionRepository sessionRepository,
    IUserRepository userRepository,
    ILogger<RegisterAttendanceByTagIdCommandHandler> logger) : ICommandHandler<RegisterAttendanceByTagIdCommand, Result>
{
    public async Task<Result> HandleAsync(RegisterAttendanceByTagIdCommand command, CancellationToken cancellationToken = default)
    {
        var session = await sessionRepository.GetOneAsync(x => x.Id == command.SessionId, ["Attendances"] , cancellationToken);
        if (session is null)
        {
            logger.LogError("Session with id {SessionId} - not found", command.SessionId);
            return Result.Failure(SessionErrors.NotFound);
        }

        if (session.Status != SessionStatus.InProgress)
        {
            logger.LogError("Session with id {SessionId} is not in progress and cannot register attendances.", command.SessionId);
            return Result.Failure(SessionErrors.NotInProgress);
        }

        var student = await userRepository.GetOneAsync(x => x.TagId == command.StudentTagId && x.Role == UserRole.Student, cancellationToken: cancellationToken);
        if (student is null)
        {
            logger.LogError("Student with tagId {StudentTagId} - not found", command.StudentTagId);
            return Result.Failure(UserErrors.StudentNotFound);
        }

        var studentAttendance = session.Attendances.FirstOrDefault(x => x.StudentId == student.Id);
        if (studentAttendance is null)
        {
            logger.LogError("Student with tagId {StudentTagId} - not found in session {SessionId}", command.StudentTagId, command.SessionId);
            return Result.Failure(SessionErrors.StudentNotFound);
        }

        if (studentAttendance.CheckIn is not null && studentAttendance.CheckOut is not null)
        {
            logger.LogError("Student with tagId {StudentTagId} already has attendance registered for session {SessionId}", command.StudentTagId, command.SessionId);
            return Result.Failure(SessionErrors.StudentAttendanceAlreadyRegistered);
        }

        if (studentAttendance.CheckIn is null)
            studentAttendance.CheckIn = DateTime.UtcNow;
        else
            studentAttendance.CheckOut = DateTime.UtcNow;

        await sessionRepository.UpdateAsync(session, cancellationToken);

        logger.LogInformation(
            "Attendance {AttendanceType} registered for student with tagId {StudentTagId} in session {SessionId}",
            studentAttendance.CheckOut is null ? "check-in" : "check-out",
            command.StudentTagId,
            command.SessionId);

        return Result.Success();
    }
}
