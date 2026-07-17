using CRM.Api.Requests.Customers;
using CRM.Api.Services.Customers;
using FastEndpoints;

namespace CRM.Api.Endpoints.Customers.Delete;

public class DeleteCustomerEndpoint(CustomerService customerService) : Endpoint<DeleteCustomerRequest>
{
    public override void Configure()
    {
        Delete("/customers/{id}");
    }

    public override async Task HandleAsync(DeleteCustomerRequest req, CancellationToken ct)
    {
        var deleted = await customerService.DeleteAsync(req.Id, ct);
        if (!deleted)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
