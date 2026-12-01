using SistemaPresenca.Application.Requests.Subjects;
using SistemaPresenca.Application.Responses.Subjects;
using SistemaPresenca.Domain.Entities;

namespace SistemaPresenca.Application.Mappers;

public static class SubjectMapper
{
    public static Subject ToEntity(this CreateSubjectRequest request, Guid createdByAdminId)
    {
        return new Subject(
            request.Name,
            request.Code,
            request.TotalClasses,
            request.MajorId,
            createdByAdminId
        );
    }

    public static GetSubjectResponse ToResponse(this Subject subject)
    {
        return new GetSubjectResponse(
            subject.Id,
            subject.Name,
            subject.Code,
            subject.TotalClasses,
            subject.MajorId,
            subject.Professors.Select(x => x.ToSubjectProfessorResponse())
        );  
    }

    public static GetSubjectProfessorResponse ToSubjectProfessorResponse(this User professor)
    {
        return new GetSubjectProfessorResponse(
            professor.Id,
            professor.Name,
            professor.Email,
            professor.RegistrationId,
            professor.Cpf);
    }

    public static GetSubjectStudentResponse ToSubjectStudentResponse(this User student)
    {
        return new GetSubjectStudentResponse(
            student.Id,
            student.Name,
            student.Email,
            student.RegistrationId);
    }

    public static UpdateSubjectRequest ToUpdateRequest(this Subject subject)
    {
        return new UpdateSubjectRequest(
            subject.Name,
            subject.Code,
            subject.TotalClasses
        );
    }

    public static void UpdatedEntity(this UpdateSubjectRequest request, Subject subject)
    {
        subject.Name = request.Name;
        subject.Code = request.Code;
        subject.TotalClasses = request.TotalClasses;
    }
}
