using SistemaPresenca.Domain.Enums;

namespace SistemaPresenca.Application.Responses.RoomBookings;

public sealed record GetRoomBookingResponse(
    Guid Id,
    RoomResponse Room,
    ProfessorResponse Professor,
    RoomBookingType Type,
    bool AutoStartAttendance,
    DateTime StartsAt,
    DateTime EndsAt,
    RoomBookingStatus Status,
    Guid? SessionId);

public sealed record RoomResponse(
    Guid Id,
    string Name,
    string Location);

public sealed record ProfessorResponse(
    Guid Id,
    string Name,
    string Email);