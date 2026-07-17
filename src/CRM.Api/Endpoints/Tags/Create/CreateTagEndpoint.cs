using CRM.Api.Requests.Tags;
using CRM.Api.Responses.Tags;
using CRM.Api.Services.Tags;
using FastEndpoints;

namespace CRM.Api.Endpoints.Tags.Create;

public class CreateTagEndpoint(TagService tagService) : Endpoint<CreateTagRequest, TagResponse>
{
    public override void Configure()
    {
        Post("/tags");
    }

    public override async Task HandleAsync(CreateTagRequest req, CancellationToken ct)
    {
        var response = await tagService.CreateAsync(req, ct);
        if (response is null)
        {
            AddError(r => r.Name, "A tag with this name already exists.");
            ThrowIfAnyErrors();
        }

        await Send.OkAsync(response!, ct);
    }
}
