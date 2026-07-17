using CRM.Api.Common;
using CRM.Api.Entities;
using CRM.Api.Repositories.Notes;
using CRM.Api.Requests.Notes;
using CRM.Api.Responses.Notes;

namespace CRM.Api.Services.Notes;

public class NoteService(INoteRepository repository)
{
    public async Task<PagedResponse<NoteResponse>> ListAsync(ListNotesRequest req, CancellationToken ct)
    {
        var (items, total) = await repository.ListAsync(
            req.PageNumber, req.PageSize, req.CustomerId, req.LeadId, req.DealId, ct);

        return new PagedResponse<NoteResponse>
        {
            Items = items.Select(n => n.ToResponse()),
            TotalCount = total,
            PageNumber = req.PageNumber,
            PageSize = req.PageSize
        };
    }

    public async Task<NoteResponse> CreateAsync(CreateNoteRequest req, CancellationToken ct)
    {
        var note = new Note
        {
            Id = Guid.NewGuid(),
            Content = req.Content,
            CustomerId = req.CustomerId,
            LeadId = req.LeadId,
            DealId = req.DealId,
            CreatedByUserId = req.CreatedByUserId,
            CreatedAt = DateTime.UtcNow
        };

        await repository.AddAsync(note, ct);
        await repository.SaveChangesAsync(ct);

        return note.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var note = await repository.GetByIdAsync(id, ct);
        if (note is null)
        {
            return false;
        }

        repository.Remove(note);
        await repository.SaveChangesAsync(ct);

        return true;
    }
}
