using SistemaPresenca.Domain.Enums;

namespace SistemaPresenca.Application.Requests.RoomBookings;

public sealed record CreateRoomBookingRequest(
    Guid RoomId,
    Guid UserId,
    RoomBookingType Type,
    Guid? SubjectId,
    bool AutoStartAttendance,
    DateTime StartsAt,
    DateTime EndsAt,
    Guid? SessionId);