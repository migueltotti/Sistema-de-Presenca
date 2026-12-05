using AspNetCore.Authentication.ApiKey;
using LiteBus.Commands.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPresenca.Application.Requests.Session;
using SistemaPresenca.Application.Responses.Session;
using SistemaPresenca.Application.UseCases.Commands.Sessions;
using SistemaPresenca.Domain.Models;

namespace SistemaPresenca.Api.Controllers;

[ApiController]
[Route("api/v1/sessions")]
public class SessionsController(ICommandMediator commandMediator) : ControllerBase
{
    // TODO: Implementar o endpoint de listar sessões, com paginação e filtros, mostrando os registros de presença, disciplina e professores.

    // TODO: Implementar endpoint para atualizar uma sessão, permitindo alterar o numero total de aulas e a sala na qual será ministrada, desde que a sessão ainda não tenha sido iniciada.

    // TODO: retirar o campo endsAt da requisição de criar aula e gerar ele a partir do totalLessions e startsAt.
    [HttpPost]
    [Authorize("AdminOrProfessor")]
    [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Error), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> CreateSessionAsync([FromBody] CreateSessionRequest request, CancellationToken cancellationToken)
    {
        var result = await commandMediator.SendAsync(new CreateSessionCommand(request), cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Data);
    }

    // TOOD: atualizar esse endpoint para servir como "inicio do registro de presença na sala (microcontrolador)".
    [HttpPost("{id:guid}/continue")]
    [Authorize("AdminOrProfessor")]
    [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Error), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> ContinueSessionAsync([FromRoute] Guid id, [FromBody] ContinueSessionRequest request, CancellationToken cancellationToken)
    {
        var result = await commandMediator.SendAsync(new ContinueSessionCommand(id, request.ProfessorTagId, request.RoomId), cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok();
    }

    // Esse endpoint só será chamado pela interface web
    // para finalizar a aula ao fechar a porta o endpoint é o /api/v1/rooms/microcontroller/{microcontrollerId}/close/tag-id/{tagId}
    [HttpPost("{id:guid}/end")]
    [Authorize("AdminOrProfessor")]
    [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Error), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> EndSessionAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await commandMediator.SendAsync(new EndSessionCommand(id), cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok();
    }

    [HttpPost("{id:guid}/attendance/{userId:guid}")]
    [Authorize("AdminOrProfessor")]
    [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Error), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RegisterAttendanceAsync(
        [FromRoute] Guid id,
        [FromRoute] Guid userId,
        [FromBody] RegisterAttendanceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await commandMediator.SendAsync(new RegisterAttendanceCommand(id, userId, request), cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok();
    }

    [HttpPost("{id:guid}/attendance/tag-id/{userTagId:required}")]
    [Authorize(AuthenticationSchemes = ApiKeyDefaults.AuthenticationScheme)]
    [ProducesResponseType(typeof(void), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Error), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RegisterAttendanceByTagIdAsync([FromRoute] Guid id, [FromRoute] string userTagId, CancellationToken cancellationToken)
    {
        var result = await commandMediator.SendAsync(new RegisterAttendanceByTagIdCommand(id, userTagId), cancellationToken);

        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Data);
    }
}