using CRM.Api.Requests.Contacts;
using CRM.Api.Services.Contacts;
using FastEndpoints;

namespace CRM.Api.Endpoints.Contacts.Delete;

public class DeleteContactEndpoint(ContactService contactService) : Endpoint<DeleteContactRequest>
{
    public override void Configure()
    {
        Delete("/contacts/{id}");
    }

    public override async Task HandleAsync(DeleteContactRequest req, CancellationToken ct)
    {
        var deleted = await contactService.DeleteAsync(req.Id, ct);
        if (!deleted)
        {
            await Send.NotFoundAsync(ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
