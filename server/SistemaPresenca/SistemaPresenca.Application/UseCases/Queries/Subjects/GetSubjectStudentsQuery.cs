using LiteBus.Queries.Abstractions;
using SistemaPresenca.Application.Responses.Subjects;
using SistemaPresenca.Application.Responses.Users;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Queries.Subjects;

public sealed record GetSubjectStudentsQuery(Guid SubjectId) : IQuery<Result<IEnumerable<GetSubjectStudentResponse>>>;