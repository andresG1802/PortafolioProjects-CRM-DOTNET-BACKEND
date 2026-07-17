using CRM.Api.Responses.Tags;
using CRM.Api.Services.Tags;
using FastEndpoints;

namespace CRM.Api.Endpoints.Tags.List;

public class ListTagsEndpoint(TagService tagService) : EndpointWithoutRequest<IReadOnlyList<TagResponse>>
{
    public override void Configure()
    {
        Get("/tags");
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var response = await tagService.ListAsync(ct);
        await Send.OkAsync(response, ct);
    }
}
