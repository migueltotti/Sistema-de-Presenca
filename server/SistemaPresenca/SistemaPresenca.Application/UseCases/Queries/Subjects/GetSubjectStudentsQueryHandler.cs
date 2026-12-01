using LiteBus.Queries.Abstractions;
using Microsoft.Extensions.Logging;
using SistemaPresenca.Application.Mappers;
using SistemaPresenca.Application.Responses.Subjects;
using SistemaPresenca.Application.Responses.Users;
using SistemaPresenca.Application.UseCases.Commands.Subjects;
using SistemaPresenca.Domain.Errors;
using SistemaPresenca.Domain.Interfaces.Repositories;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Queries.Subjects;

public class GetSubjectStudentsQueryHandler(
    ISubjectRepository subjectRepository,
    ILogger<GetSubjectStudentsQueryHandler> logger) : IQueryHandler<GetSubjectStudentsQuery, Result<IEnumerable<GetSubjectStudentResponse>>>
{
    public async Task<Result<IEnumerable<GetSubjectStudentResponse>>> HandleAsync(GetSubjectStudentsQuery query, CancellationToken cancellationToken = default)
    {
        var subject = await subjectRepository.GetOneAsync(
            x => x.Id == query.SubjectId,
            includes: ["Students"],
            cancellationToken: cancellationToken);

        if (subject is null)
        {
            logger.LogError("Subject with id {SubjectId} not found.", query.SubjectId);
            return Result<IEnumerable<GetSubjectStudentResponse>>.Failure(SubjectErrors.NotFound);
        }

        return Result<IEnumerable<GetSubjectStudentResponse>>.Success(subject.Students.Select(student => student.ToSubjectStudentResponse()));
    }
}
