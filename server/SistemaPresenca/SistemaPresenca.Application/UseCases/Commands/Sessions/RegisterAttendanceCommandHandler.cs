using LiteBus.Commands.Abstractions;
using Microsoft.Extensions.Logging;
using SistemaPresenca.Application.Interfaces;
using SistemaPresenca.Domain.Enums;
using SistemaPresenca.Domain.Errors;
using SistemaPresenca.Domain.Interfaces.Repositories;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.Sessions;

public class RegisterAttendanceCommandHandler(
    IUserContextProvider userContextProvider,
    ISessionRepository sessionRepository,
    ILogger<RegisterAttendanceCommandHandler> logger) : ICommandHandler<RegisterAttendanceCommand, Result>
{
    public async Task<Result> HandleAsync(RegisterAttendanceCommand command, CancellationToken cancellationToken = default)
    {
        var session = await sessionRepository.GetOneAsync(
            x => x.Id == command.SessionId,
            includes: ["Subject.Professors", "Attendances"],
            cancellationToken: cancellationToken);

        if (session is null)
        {
            logger.LogError("Session with id {SessionId} - not found", command.SessionId);
            return Result.Failure(SessionErrors.NotFound);
        }

        if (session.Status != SessionStatus.InProgress && session.Status != SessionStatus.Completed)
        {
            logger.LogError("Session with id {SessionId} is not in progress or completed - Status: {SessionStatus}.", command.SessionId, session.Status);
            return Result.Failure(SessionErrors.NotInProgressOrCompleted);
        }

        var userId = userContextProvider.User.Id;
        if (userContextProvider.User.Role == UserRole.Professor && !session.Subject.Professors.Any(x => x.Id == userId))
        {
            logger.LogError("Professor with id {UserId} is not assigned to session {SessionId}.", userId, command.SessionId);
            return Result.Failure(SessionErrors.ProfessorMismatch);
        }

        var studentAttendance = session.Attendances.FirstOrDefault(x => x.StudentId == command.StudentId);
        if (studentAttendance is null)
        {
            logger.LogError("Student with id {StudentId} - not found in session {SessionId}", command.StudentId, command.SessionId);
            return Result<string>.Failure(SessionErrors.StudentNotFound);
        }

        if (session.TotalLessons < command.Request.NumberOfLessons)
        {
            logger.LogError("Requested number of lessons {NumberOfLessons} exceeds the total lessons {TotalLessons} for session {SessionId}.", command.Request.NumberOfLessons, session.TotalLessons, command.SessionId);
            return Result.Failure(SessionErrors.InvalidNumberOfLessons);
        }

        session.RegisterAttendance(command.StudentId, command.Request.NumberOfLessons, userContextProvider.User.Email);

        await sessionRepository.UpdateAsync(session, cancellationToken);

        logger.LogInformation("Attendance for Student {StudentId} registered successfully for Session with id {SessionId} by User {UserEmail}.",
            command.StudentId,
            command.SessionId,
            userContextProvider.User.Email);

        return Result.Success();
    }
}
