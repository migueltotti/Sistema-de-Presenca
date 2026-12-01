using SistemaPresenca.Application.Responses.RoomBookings;
using SistemaPresenca.Domain.Entities;
using SistemaPresenca.Domain.Enums;

namespace SistemaPresenca.Application.Mappers;

public static class RoomBookingMapper
{
    public static RoomBooking ToSessionRoomBooking(this Session session, User? professor, Guid userId, bool autoStartAttendance)
    {
        return new RoomBooking(
            session.RoomId!.Value,
            professor?.Id ?? userId,
            session.SubjectId,
            RoomBookingType.Class,
            autoStartAttendance,
            new DateTime(session.Date, session.ScheduledStartTime, DateTimeKind.Utc),
            new DateTime(session.Date, session.ScheduledEndTime, DateTimeKind.Utc),
            userId
        );
    }

    public static GetRoomBookingResponse ToResponse(this RoomBooking roomBooking)
    {
        return new GetRoomBookingResponse(
            roomBooking.Id,
            new RoomResponse(roomBooking.Room.Id, roomBooking.Room.Name, roomBooking.Room.Location),
            new ProfessorResponse(roomBooking.Professor.Id, roomBooking.Professor.Name, roomBooking.Professor.Email),
            roomBooking.Type,
            roomBooking.AutoStartAttendance,
            roomBooking.StartsAt,
            roomBooking.EndsAt,
            roomBooking.Status,
            roomBooking.Session!.Id
        );
    }
}