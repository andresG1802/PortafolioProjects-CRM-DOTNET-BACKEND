using CRM.Api.Requests.Contacts;
using CRM.Api.Responses.Contacts;
using CRM.Api.Services.Contacts;
using FastEndpoints;

namespace CRM.Api.Endpoints.Contacts.GetById;

public class GetContactEndpoint(ContactService contactService) : Endpoint<GetContactRequest, ContactResponse>
{
    public override void Configure()
    {
        Get("/contacts/{id}");
    }

    public override async Task HandleAsync(GetContactRequest req, CancellationToken ct)
    {
        var response = await contactService.GetByIdAsync(req.Id, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
