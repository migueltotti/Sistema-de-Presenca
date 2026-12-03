namespace SistemaPresenca.Application.Requests.Session;

public record CreateSessionRequest(
    DateTime StartsAt,
    DateTime EndsAt,
    Guid SubjectId,
    Guid RoomId,
    int TotalLessons,
    bool AutoStartAttendance
);
