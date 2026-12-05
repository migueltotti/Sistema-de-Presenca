using SistemaPresenca.Domain.Constants;
using SistemaPresenca.Domain.Enums;

namespace SistemaPresenca.Domain.Entities;

public class Session : BaseEntity
{
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public Guid? StartedById { get; set; }
    public User? StartedBy { get; set; }
    public DateTime? InitiedAt { get; set; }
    public DateTime? FinalizedAt { get; set; }
    public SessionStatus Status { get; set; }
    public int TotalLessons { get; set; }
    public Guid SubjectId { get; set; }
    public Subject Subject { get; set; }
    public Guid? RoomId { get; set; }
    public Room? Room { get; set; }
    public List<Attendance> Attendances { get; set; } = [];
    public Guid? RoomBookingId { get; set; }
    public RoomBooking? RoomBooking { get; set; }

    private Session() : base()
    {
    }

    public Session(DateTime startsAt, DateTime endsAt, int totalLessons, Guid subjectId, Guid roomId, Guid? createdById, Guid? roomBookingId = null) : base(createdById)
    {
        StartsAt = startsAt;
        EndsAt = endsAt;
        TotalLessons = totalLessons;
        SubjectId = subjectId;
        RoomId = roomId;
        Status = SessionStatus.Scheduled;
        RoomBookingId = roomBookingId;

        Subject = default!;
    }
    
    public void Initiate(Guid initiatedById)
    {
        InitiedAt = DateTime.UtcNow;
        Status = SessionStatus.InProgress;
        StartedById = initiatedById;
    }

    public void Finalize()
    {
        FinalizedAt = DateTime.UtcNow;
        Status = SessionStatus.Completed;
    }

    public void RegisterAttendance(Guid userId, int numberOfLessons, string registeredBy)
    {
        var attendance = Attendances.First(x => x.StudentId == userId);

        attendance.CheckIn = this.InitiedAt;
        attendance.CheckOut = this.InitiedAt!.Value.AddMinutes(numberOfLessons * SistemaPresencaConstants.LessionDurationInMinutes);
        attendance.CheckInRegisteredBy = registeredBy;
        attendance.CheckOutRegisteredBy = registeredBy;
    }
}
