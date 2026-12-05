using FluentValidation;
using SistemaPresenca.Application.Requests.Session;

namespace SistemaPresenca.Application.Validators.Sessions;

public class RegisterAttendanceRequestValidator : AbstractValidator<RegisterAttendanceRequest>
{
    public RegisterAttendanceRequestValidator()
    {
        RuleFor(x => x.NumberOfLessons)
            .GreaterThan(0)
            .WithMessage("Number of lessons must be a positive integer.");
    }
}
