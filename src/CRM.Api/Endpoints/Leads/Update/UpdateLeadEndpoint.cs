using CRM.Api.Requests.Leads;
using CRM.Api.Responses.Leads;
using CRM.Api.Services.Leads;
using FastEndpoints;

namespace CRM.Api.Endpoints.Leads.Update;

public class UpdateLeadEndpoint(LeadService leadService) : Endpoint<UpdateLeadRequest, LeadResponse>
{
    public override void Configure()
    {
        Put("/leads/{id}");
    }

    public override async Task HandleAsync(UpdateLeadRequest req, CancellationToken ct)
    {
        var response = await leadService.UpdateAsync(req, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
