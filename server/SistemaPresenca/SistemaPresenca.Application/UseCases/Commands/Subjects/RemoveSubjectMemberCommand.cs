using LiteBus.Commands.Abstractions;
using SistemaPresenca.Application.Requests.Subjects;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.Subjects;

public record RemoveSubjectMemberCommand(Guid SubjectId, Guid MemberId, MemberRoleRequest MemberRole) : ICommand<Result>;