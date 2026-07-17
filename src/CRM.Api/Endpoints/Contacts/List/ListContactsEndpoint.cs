using CRM.Api.Common;
using CRM.Api.Requests.Contacts;
using CRM.Api.Responses.Contacts;
using CRM.Api.Services.Contacts;
using FastEndpoints;

namespace CRM.Api.Endpoints.Contacts.List;

public class ListContactsEndpoint(ContactService contactService) : Endpoint<ListContactsRequest, PagedResponse<ContactResponse>>
{
    public override void Configure()
    {
        Get("/contacts");
    }

    public override async Task HandleAsync(ListContactsRequest req, CancellationToken ct)
    {
        var response = await contactService.ListAsync(req, ct);
        await Send.OkAsync(response, ct);
    }
}
