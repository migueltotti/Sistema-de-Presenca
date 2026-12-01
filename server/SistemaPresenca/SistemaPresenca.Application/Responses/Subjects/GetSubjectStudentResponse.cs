namespace SistemaPresenca.Application.Responses.Subjects;

public record GetSubjectStudentResponse(
    Guid Id,
    string Name,
    string Email,
    string RegistrationId
);