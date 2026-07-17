using CRM.Api.Common;
using CRM.Api.Requests.Customers;
using CRM.Api.Responses.Customers;
using CRM.Api.Services.Customers;
using FastEndpoints;

namespace CRM.Api.Endpoints.Customers.List;

public class ListCustomersEndpoint(CustomerService customerService) : Endpoint<ListCustomersRequest, PagedResponse<CustomerResponse>>
{
    public override void Configure()
    {
        Get("/customers");
    }

    public override async Task HandleAsync(ListCustomersRequest req, CancellationToken ct)
    {
        var response = await customerService.ListAsync(req, ct);
        await Send.OkAsync(response, ct);
    }
}
