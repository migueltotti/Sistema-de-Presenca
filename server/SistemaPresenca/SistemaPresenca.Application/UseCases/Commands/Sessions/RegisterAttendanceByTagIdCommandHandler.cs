using LiteBus.Commands.Abstractions;
using Microsoft.Extensions.Logging;
using SistemaPresenca.Application.Interfaces;
using SistemaPresenca.Domain.Enums;
using SistemaPresenca.Domain.Errors;
using SistemaPresenca.Domain.Interfaces.Repositories;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.Sessions;

public sealed class RegisterAttendanceByTagIdCommandHandler(
    ISessionRepository sessionRepository,
    IUserRepository userRepository,
    IUserContextProvider userContextProvider,
    ILogger<RegisterAttendanceByTagIdCommandHandler> logger) : ICommandHandler<RegisterAttendanceByTagIdCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(RegisterAttendanceByTagIdCommand command, CancellationToken cancellationToken = default)
    {
        var session = await sessionRepository.GetOneAsync(x => x.Id == command.SessionId, ["Attendances"] , cancellationToken);
        if (session is null)
        {
            logger.LogError("Session with id {SessionId} - not found", command.SessionId);
            return Result<string>.Failure(SessionErrors.NotFound);
        }

        if (session.Status != SessionStatus.InProgress)
        {
            logger.LogError("Session with id {SessionId} is not in progress and cannot register attendances.", command.SessionId);
            return Result<string>.Failure(SessionErrors.NotInProgress);
        }

        var student = await userRepository.GetOneAsync(x => x.TagId == command.StudentTagId && x.Role == UserRole.Student, cancellationToken: cancellationToken);
        if (student is null)
        {
            logger.LogError("Student with tagId {StudentTagId} - not found", command.StudentTagId);
            return Result<string>.Failure(UserErrors.StudentNotFound);
        }

        var studentAttendance = session.Attendances.FirstOrDefault(x => x.StudentId == student.Id);
        if (studentAttendance is null)
        {
            logger.LogError("Student with tagId {StudentTagId} - not found in session {SessionId}", command.StudentTagId, command.SessionId);
            return Result<string>.Failure(SessionErrors.StudentNotFound);
        }

        if (studentAttendance.CheckIn is not null && studentAttendance.CheckOut is not null)
        {
            logger.LogError("Student with tagId {StudentTagId} already has attendance registered for session {SessionId}", command.StudentTagId, command.SessionId);
            return Result<string>.Failure(SessionErrors.StudentAttendanceAlreadyRegistered);
        }

        if (studentAttendance.CheckIn is null)
        {
            studentAttendance.CheckIn = DateTime.UtcNow;
            studentAttendance.CheckInRegisteredBy = userContextProvider.User.Email;
        }
        else
        {
            studentAttendance.CheckOut = DateTime.UtcNow;
            studentAttendance.CheckOutRegisteredBy = userContextProvider.User.Email;
        }

        await sessionRepository.UpdateAsync(session, cancellationToken);

        var attendanceType = studentAttendance.CheckOut is null ? "check-in" : "check-out";

        logger.LogInformation(
            "Attendance {AttendanceType} registered for student with tagId {StudentTagId} in session {SessionId} by User {UserEmail}",
            attendanceType,
            command.StudentTagId,
            command.SessionId,
            userContextProvider.User.Email);

        return Result<string>.Success(attendanceType);
    }
}
