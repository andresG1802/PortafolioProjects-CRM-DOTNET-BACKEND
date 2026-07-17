using CRM.Api.Requests.Contacts;
using CRM.Api.Responses.Contacts;
using CRM.Api.Services.Contacts;
using FastEndpoints;

namespace CRM.Api.Endpoints.Contacts.Update;

public class UpdateContactEndpoint(ContactService contactService) : Endpoint<UpdateContactRequest, ContactResponse>
{
    public override void Configure()
    {
        Put("/contacts/{id}");
    }

    public override async Task HandleAsync(UpdateContactRequest req, CancellationToken ct)
    {
        var response = await contactService.UpdateAsync(req, ct);
        if (response is null)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.OkAsync(response, ct);
    }
}
