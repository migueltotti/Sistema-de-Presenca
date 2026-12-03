using FluentValidation;
using SistemaPresenca.Application.Requests.RoomBookings;

namespace SistemaPresenca.Application.Validators.RoomBookings;

public class UpdateRoomBookingRequestValidator : AbstractValidator<UpdateRoomBookingRequest>
{
    public UpdateRoomBookingRequestValidator()
    {
        RuleFor(x => x.StartsAt)
            .LessThan(x => x.EndsAt).WithMessage("StartsAt must be less than EndsAt.");

        RuleFor(x => x.EndsAt)
            .GreaterThan(x => x.StartsAt).WithMessage("EndsAt must be greater than StartsAt.");
    }
}