using CRM.Api.Requests.Customers;
using CRM.Api.Responses.Customers;
using CRM.Api.Services.Customers;
using FastEndpoints;

namespace CRM.Api.Endpoints.Customers.GetById;

public class GetCustomerEndpoint(CustomerService customerService) : Endpoint<GetCustomerRequest, CustomerResponse>
{
    public override void Configure()
    {
        Get("/customers/{id}");
    }

    public override async Task HandleAsync(GetCustomerRequest req, CancellationToken ct)
    {
        var response = await customerService.GetByIdAsync(req.Id, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
