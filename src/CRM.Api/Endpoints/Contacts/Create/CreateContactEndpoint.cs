using CRM.Api.Endpoints.Contacts.GetById;
using CRM.Api.Requests.Contacts;
using CRM.Api.Responses.Contacts;
using CRM.Api.Services.Contacts;
using FastEndpoints;

namespace CRM.Api.Endpoints.Contacts.Create;

public class CreateContactEndpoint(ContactService contactService) : Endpoint<CreateContactRequest, ContactResponse>
{
    public override void Configure()
    {
        Post("/contacts");
    }

    public override async Task HandleAsync(CreateContactRequest req, CancellationToken ct)
    {
        var response = await contactService.CreateAsync(req, ct);
        if (response is null)
        {
            AddError(r => r.CustomerId, "Customer not found.");
            ThrowIfAnyErrors();
        }

        await Send.CreatedAtAsync<GetContactEndpoint>(new { id = response!.Id }, response, cancellation: ct);
    }
}
