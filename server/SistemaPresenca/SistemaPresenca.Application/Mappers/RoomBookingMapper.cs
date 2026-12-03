using SistemaPresenca.Application.Requests.Majors;
using SistemaPresenca.Application.Requests.RoomBookings;
using SistemaPresenca.Application.Responses.RoomBookings;
using SistemaPresenca.Domain.Entities;
using SistemaPresenca.Domain.Enums;

namespace SistemaPresenca.Application.Mappers;

public static class RoomBookingMapper
{
    public static RoomBooking ToEntity(this CreateRoomBookingRequest request, Subject? subject, Session? session, Guid userId)
    {
        return new RoomBooking(
            request.RoomId,
            userId,
            subject?.Id,
            request.Type,
            request.AutoStartAttendance,
            request.StartsAt,
            request.EndsAt,
            session?.Id
        )
        { 
            Session = session
        };
    }

    public static RoomBooking ToSessionRoomBookingEntity(this Session session, User? professor, Guid userId, bool autoStartAttendance)
    {
        return new RoomBooking(
            session.RoomId!.Value,
            professor?.Id ?? userId,
            session.SubjectId,
            RoomBookingType.Class,
            autoStartAttendance,
            session.StartsAt,
            session.EndsAt,
            userId
        );
    }

    public static UpdateRoomBookingRequest ToUpdateRequest(this RoomBooking roomBooking)
    {
        return new UpdateRoomBookingRequest(
            roomBooking.AutoStartAttendance,
            roomBooking.StartsAt,
            roomBooking.EndsAt,
            roomBooking.Status
        );
    }

    public static void UpdateEntity(this UpdateRoomBookingRequest request, RoomBooking roomBooking)
    {
        roomBooking.AutoStartAttendance = request.AutoStartAttendance;
        roomBooking.StartsAt = request.StartsAt;
        roomBooking.EndsAt = request.EndsAt;
        roomBooking.Status = request.Status;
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
            roomBooking.Session?.Id
        );
    }
}