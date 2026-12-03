using Api.DTOs;
using Application.DTOs;
using Application.Features.Notes.Commands;
using Application.Features.Notes.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
public class NotesController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Returns a list of all notes
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>Notes list (Status code 200 OK)</returns>
    /// <response code="200">Notes list received successfully</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<NoteDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllNotes(CancellationToken cancellationToken)
    {
        var notes = await mediator.Send(new GetAllNotesRequest(), cancellationToken);
        return Ok(notes);
    }

    /// <summary>
    /// Creates a new note and adds it to the list
    /// </summary>
    /// <param name="request">Note content (must not be empty)</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Status code 201 Created when operation is a success</returns>
    /// <response code="201">Note created and added successfully</response>
    /// <response code="400">Invalid input data</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddNote([FromBody] AddNoteRequest request, 
        CancellationToken cancellationToken)
    {
        await mediator.Send(request, cancellationToken);
        return Created();
    }

    /// <summary>
    /// Updates the note content by its id
    /// </summary>
    /// <param name="id">Id of the note</param>
    /// <param name="dto">New content (must not be empty)</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Status code 204 NoContent when operation is a success</returns>
    /// <response code="204">Note content updated successfully</response>
    /// <response code="400">Invalid input data</response>
    /// <response code="404">Note not found (invalid id)</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateNote(Guid id, [FromBody] UpdateNoteDto dto,
        CancellationToken cancellationToken)
    {
        var request = new UpdateNoteRequest(id, dto.Content);
        await mediator.Send(request, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Deletes the note by its id
    /// </summary>
    /// <param name="id">Id of the note</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Status code 204 NoContent when operation is a success</returns>
    /// <response code="204">Note deleted successfully</response>
    /// <response code="404">Note not found (Invalid id)</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteNote(Guid id, CancellationToken cancellationToken)

    {
        var request = new DeleteNoteRequest(id);
        await mediator.Send(request, cancellationToken);
        return NoContent();
    }
}