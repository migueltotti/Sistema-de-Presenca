using LiteBus.Commands.Abstractions;
using SistemaPresenca.Application.Requests.Session;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Application.UseCases.Commands.Sessions;

public sealed record RegisterAttendanceCommand(Guid SessionId, Guid StudentId, RegisterAttendanceRequest Request) : ICommand<Result>;