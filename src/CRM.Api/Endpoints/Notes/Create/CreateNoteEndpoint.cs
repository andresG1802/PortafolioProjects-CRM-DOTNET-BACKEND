using CRM.Api.Requests.Notes;
using CRM.Api.Responses.Notes;
using CRM.Api.Services.Notes;
using FastEndpoints;

namespace CRM.Api.Endpoints.Notes.Create;

public class CreateNoteEndpoint(NoteService noteService) : Endpoint<CreateNoteRequest, NoteResponse>
{
    public override void Configure()
    {
        Post("/notes");
    }

    public override async Task HandleAsync(CreateNoteRequest req, CancellationToken ct)
    {
        var response = await noteService.CreateAsync(req, ct);
        await Send.OkAsync(response, ct);
    }
}
