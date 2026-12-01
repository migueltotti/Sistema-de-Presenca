namespace SistemaPresenca.Application.Requests.Session;

public record CreateSessionRequest(
    DateOnly Date,
    TimeOnly ScheduledStartTime,
    TimeOnly ScheduledEndTime,
    Guid SubjectId,
    Guid RoomId,
    int TotalLessons,
    bool AutoStartAttendance
);
