using SistemaPresenca.Domain.Enums;

namespace SistemaPresenca.Application.Requests.RoomBookings;

public sealed class GetRoomBookingsRequest
{
    public IEnumerable<Guid>? Ids { get; set; }
    public IEnumerable<Guid>? ProfessorIds { get; set; }
    public IEnumerable<RoomBookingType>? Types { get; set; }
    public IEnumerable<RoomBookingStatus>? Status { get; set; }
    public bool? AutoStartAtendance { get; set; }
    public DateTime? InitialDate { get; set; }
    public DateTime? FinalDate { get; set; }
}