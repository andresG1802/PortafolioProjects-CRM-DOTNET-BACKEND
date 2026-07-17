using CRM.Api.Requests.Leads;
using CRM.Api.Services.Leads;
using FastEndpoints;

namespace CRM.Api.Endpoints.Leads.Delete;

public class DeleteLeadEndpoint(LeadService leadService) : Endpoint<DeleteLeadRequest>
{
    public override void Configure()
    {
        Delete("/leads/{id}");
    }

    public override async Task HandleAsync(DeleteLeadRequest req, CancellationToken ct)
    {
        var deleted = await leadService.DeleteAsync(req.Id, ct);
        if (!deleted)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
