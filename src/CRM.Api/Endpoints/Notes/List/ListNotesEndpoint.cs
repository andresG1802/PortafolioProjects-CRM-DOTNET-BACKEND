using CRM.Api.Common;
using CRM.Api.Requests.Notes;
using CRM.Api.Responses.Notes;
using CRM.Api.Services.Notes;
using FastEndpoints;

namespace CRM.Api.Endpoints.Notes.List;

public class ListNotesEndpoint(NoteService noteService) : Endpoint<ListNotesRequest, PagedResponse<NoteResponse>>
{
    public override void Configure()
    {
        Get("/notes");
    }

    public override async Task HandleAsync(ListNotesRequest req, CancellationToken ct)
    {
        var response = await noteService.ListAsync(req, ct);
        await Send.OkAsync(response, ct);
    }
}
