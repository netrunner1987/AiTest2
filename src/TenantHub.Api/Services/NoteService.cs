using Microsoft.EntityFrameworkCore;
using TenantHub.Api.Auth;
using TenantHub.Api.Data;
using TenantHub.Api.Domain;
using TenantHub.Api.Errors;
using TenantHub.Contracts;

namespace TenantHub.Api.Services;

public sealed class NoteService(AppDbContext db)
{
    public async Task<IReadOnlyList<NoteDto>> ListAsync(CancellationToken cancellationToken)
    {
        var notes = await db.Notes.AsNoTracking().ToListAsync(cancellationToken);
        return notes
            .OrderByDescending(note => note.UpdatedAt)
            .Select(ToDto)
            .ToList();
    }

    public async Task<NoteDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var note = await db.Notes.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Note was not found.");
        return ToDto(note);
    }

    public async Task<NoteDto> CreateAsync(CurrentUser current, SaveNoteRequest request, CancellationToken cancellationToken)
    {
        var note = new Note
        {
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            AuthorName = current.DisplayName,
            CreatedByUserId = current.Id
        };
        db.Notes.Add(note);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(note);
    }

    public async Task<NoteDto> UpdateAsync(CurrentUser current, Guid id, SaveNoteRequest request, CancellationToken cancellationToken)
    {
        var note = await db.Notes.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Note was not found.");
        EnsureCanChange(current, note);
        note.Title = request.Title.Trim();
        note.Body = request.Body.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(note);
    }

    public async Task DeleteAsync(CurrentUser current, Guid id, CancellationToken cancellationToken)
    {
        var note = await db.Notes.FirstOrDefaultAsync(item => item.Id == id, cancellationToken)
            ?? throw new AppException(StatusCodes.Status404NotFound, "Note was not found.");
        EnsureCanChange(current, note);
        db.Notes.Remove(note);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static void EnsureCanChange(CurrentUser current, Note note)
    {
        if (current.Role != AppRoles.TenantAdmin && note.CreatedByUserId != current.Id)
            throw new AppException(StatusCodes.Status403Forbidden, "Only the author or a tenant admin can change this note.");
    }

    private static NoteDto ToDto(Note note) =>
        new(note.Id, note.Title, note.Body, note.AuthorName, note.CreatedByUserId, note.CreatedAt, note.UpdatedAt);
}
