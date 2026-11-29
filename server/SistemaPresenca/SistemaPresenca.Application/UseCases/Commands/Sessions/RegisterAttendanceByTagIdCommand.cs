using LiteBus.Commands.Abstractions;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.Sessions;

public sealed record RegisterAttendanceByTagIdCommand(Guid SessionId, string StudentTagId) : ICommand<Result<string>>;
