using CRM.Api.Endpoints.Customers.GetById;
using CRM.Api.Requests.Customers;
using CRM.Api.Responses.Customers;
using CRM.Api.Services.Customers;
using FastEndpoints;

namespace CRM.Api.Endpoints.Customers.Create;

public class CreateCustomerEndpoint(CustomerService customerService) : Endpoint<CreateCustomerRequest, CustomerResponse>
{
    public override void Configure()
    {
        Post("/customers");
    }

    public override async Task HandleAsync(CreateCustomerRequest req, CancellationToken ct)
    {
        var response = await customerService.CreateAsync(req, ct);
        await Send.CreatedAtAsync<GetCustomerEndpoint>(new { id = response.Id }, response, cancellation: ct);
    }
}
