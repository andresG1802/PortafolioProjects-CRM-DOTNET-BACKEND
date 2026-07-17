using CRM.Api.Requests.Tags;
using CRM.Api.Services.Tags;
using FastEndpoints;

namespace CRM.Api.Endpoints.Tags.Delete;

public class DeleteTagEndpoint(TagService tagService) : Endpoint<DeleteTagRequest>
{
    public override void Configure()
    {
        Delete("/tags/{id}");
    }

    public override async Task HandleAsync(DeleteTagRequest req, CancellationToken ct)
    {
        var deleted = await tagService.DeleteAsync(req.Id, ct);
        if (!deleted)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
