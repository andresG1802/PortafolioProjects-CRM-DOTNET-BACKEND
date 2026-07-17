using CRM.Api.Common;
using CRM.Api.Requests.Leads;
using CRM.Api.Responses.Leads;
using CRM.Api.Services.Leads;
using FastEndpoints;

namespace CRM.Api.Endpoints.Leads.List;

public class ListLeadsEndpoint(LeadService leadService) : Endpoint<ListLeadsRequest, PagedResponse<LeadResponse>>
{
    public override void Configure()
    {
        Get("/leads");
    }

    public override async Task HandleAsync(ListLeadsRequest req, CancellationToken ct)
    {
        var response = await leadService.ListAsync(req, ct);
        await Send.OkAsync(response, ct);
    }
}
