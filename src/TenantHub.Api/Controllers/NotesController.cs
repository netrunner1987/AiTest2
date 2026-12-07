using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TenantHub.Api.Auth;
using TenantHub.Api.Services;
using TenantHub.Contracts;

namespace TenantHub.Api.Controllers;

[ApiController]
[Authorize(Roles = AppRoles.TenantUsers)]
[Route("api/notes")]
public sealed class NotesController(NoteService notes) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NoteDto>>> List(CancellationToken cancellationToken) =>
        Ok(await notes.ListAsync(cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<NoteDto>> Get(Guid id, CancellationToken cancellationToken) =>
        Ok(await notes.GetAsync(id, cancellationToken));

    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create(SaveNoteRequest request, CancellationToken cancellationToken)
    {
        var created = await notes.CreateAsync(CurrentUserReader.Read(User), request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<NoteDto>> Update(Guid id, SaveNoteRequest request, CancellationToken cancellationToken) =>
        Ok(await notes.UpdateAsync(CurrentUserReader.Read(User), id, request, cancellationToken));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await notes.DeleteAsync(CurrentUserReader.Read(User), id, cancellationToken);
        return NoContent();
    }
}
