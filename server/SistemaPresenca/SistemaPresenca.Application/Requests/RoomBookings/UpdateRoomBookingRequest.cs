using SistemaPresenca.Domain.Enums;

namespace SistemaPresenca.Application.Requests.RoomBookings;

public record UpdateRoomBookingRequest(
    bool AutoStartAttendance,
    DateTime StartsAt,
    DateTime EndsAt,
    RoomBookingStatus Status);