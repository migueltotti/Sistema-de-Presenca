using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Domain.Errors;

public static class RoomBookingErrors
{
    public static Error NotFound => new(
        "RoomBooking.NotFound",
        "RoomBooking with provided identifier not found.");

    public static Error AlreadyExists => new(
        "RoomBooking.AlreadyExists",
        "An room booking already exists for this room and time slot.");

    public static Error InvalidBookingRole => new(
        "RoomBooking.InvalidBookingRole",
        "The user is not authorized to create bookings of this type.");

    public static Error InvalidUpdateRequest(string description) => new(
        "RoomBooking.InvalidUpdateRequest",
        description);
}
