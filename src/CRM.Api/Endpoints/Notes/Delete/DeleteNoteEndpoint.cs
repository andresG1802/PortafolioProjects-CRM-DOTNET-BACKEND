using CRM.Api.Requests.Notes;
using CRM.Api.Services.Notes;
using FastEndpoints;

namespace CRM.Api.Endpoints.Notes.Delete;

public class DeleteNoteEndpoint(NoteService noteService) : Endpoint<DeleteNoteRequest>
{
    public override void Configure()
    {
        Delete("/notes/{id}");
    }

    public override async Task HandleAsync(DeleteNoteRequest req, CancellationToken ct)
    {
        var deleted = await noteService.DeleteAsync(req.Id, ct);
        if (!deleted)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
