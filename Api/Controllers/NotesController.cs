using Api.DTOs;
using Application.Features.Notes.Commands;
using Application.Features.Notes.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
public class NotesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllNotes(CancellationToken cancellationToken)
    {
        var notes = await mediator.Send(new GetAllNotesRequest(), cancellationToken);
        return Ok(notes);
    }

    [HttpPost]
    public async Task<IActionResult> AddNote([FromBody] AddNoteRequest request, 
        CancellationToken cancellationToken)
    {
        await mediator.Send(request, cancellationToken);
        return Created();
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateNote(Guid id, [FromBody] UpdateNoteDto dto,
        CancellationToken cancellationToken)
    {
        var request = new UpdateNoteRequest(id, dto.Content);
        await mediator.Send(request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteNote(Guid id, CancellationToken cancellationToken)

    {
        var request = new DeleteNoteRequest(id);
        await mediator.Send(request, cancellationToken);
        return NoContent();
    }
}