using CRM.Api.Common;
using CRM.Api.Entities;
using CRM.Api.Repositories.Contacts;
using CRM.Api.Repositories.Customers;
using CRM.Api.Requests.Contacts;
using CRM.Api.Responses.Contacts;

namespace CRM.Api.Services.Contacts;

public class ContactService(IContactRepository repository, ICustomerRepository customerRepository)
{
    public async Task<PagedResponse<ContactResponse>> ListAsync(ListContactsRequest req, CancellationToken ct)
    {
        var (items, total) = await repository.ListAsync(req.PageNumber, req.PageSize, req.CustomerId, ct);

        return new PagedResponse<ContactResponse>
        {
            Items = items.Select(c => c.ToResponse()),
            TotalCount = total,
            PageNumber = req.PageNumber,
            PageSize = req.PageSize
        };
    }

    public async Task<ContactResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(id, ct);
        return contact?.ToResponse();
    }

    public async Task<ContactResponse?> CreateAsync(CreateContactRequest req, CancellationToken ct)
    {
        var customerExists = await customerRepository.ExistsAsync(req.CustomerId, ct);
        if (!customerExists)
        {
            return null;
        }

        var contact = new Contact
        {
            Id = Guid.NewGuid(),
            CustomerId = req.CustomerId,
            FirstName = req.FirstName,
            LastName = req.LastName,
            Email = req.Email,
            Phone = req.Phone,
            Position = req.Position
        };

        await repository.AddAsync(contact, ct);
        await repository.SaveChangesAsync(ct);

        return contact.ToResponse();
    }

    public async Task<ContactResponse?> UpdateAsync(UpdateContactRequest req, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(req.Id, ct);
        if (contact is null)
        {
            return null;
        }

        contact.FirstName = req.FirstName;
        contact.LastName = req.LastName;
        contact.Email = req.Email;
        contact.Phone = req.Phone;
        contact.Position = req.Position;

        await repository.SaveChangesAsync(ct);

        return contact.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(id, ct);
        if (contact is null)
        {
            return false;
        }

        repository.Remove(contact);
        await repository.SaveChangesAsync(ct);

        return true;
    }
}
