using CRM.Api.Requests.Customers;
using CRM.Api.Responses.Customers;
using CRM.Api.Services.Customers;
using FastEndpoints;

namespace CRM.Api.Endpoints.Customers.Update;

public class UpdateCustomerEndpoint(CustomerService customerService) : Endpoint<UpdateCustomerRequest, CustomerResponse>
{
    public override void Configure()
    {
        Put("/customers/{id}");
    }

    public override async Task HandleAsync(UpdateCustomerRequest req, CancellationToken ct)
    {
        var response = await customerService.UpdateAsync(req, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
