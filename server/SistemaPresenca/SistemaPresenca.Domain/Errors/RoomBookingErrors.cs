using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Domain.Errors;

public static class RoomBookingErrors
{
    public static Error AlreadyExists => new(
        "RoomBooking.AlreadyExists",
        "An room booking already exists for this room and time slot.");
}
