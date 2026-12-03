using FluentValidation;
using SistemaPresenca.Application.Requests.RoomBookings;
using SistemaPresenca.Domain.Enums;

namespace SistemaPresenca.Application.Validators.RoomBookings;

public class CreateRoomBookingRequestValidator : AbstractValidator<CreateRoomBookingRequest>
{
    public CreateRoomBookingRequestValidator()
    {
        RuleFor(x => x.SubjectId)
            .NotNull()
            .When(x => x.Type == RoomBookingType.Class).WithMessage("Subject ID is required for class bookings.");
    }
}
