using CRM.Api.Entities;
using CRM.Api.Repositories.Customers;
using CRM.Api.Repositories.Tags;
using CRM.Api.Requests.Tags;
using CRM.Api.Responses.Tags;

namespace CRM.Api.Services.Tags;

public class TagService(ITagRepository repository, ICustomerRepository customerRepository)
{
    public async Task<IReadOnlyList<TagResponse>> ListAsync(CancellationToken ct)
    {
        var tags = await repository.ListAsync(ct);
        return tags.Select(t => t.ToResponse()).ToList();
    }

    public async Task<TagResponse?> CreateAsync(CreateTagRequest req, CancellationToken ct)
    {
        var nameTaken = await repository.ExistsByNameAsync(req.Name, ct);
        if (nameTaken)
        {
            return null;
        }

        var tag = new Tag
        {
            Id = Guid.NewGuid(),
            Name = req.Name,
            Color = req.Color
        };

        await repository.AddAsync(tag, ct);
        await repository.SaveChangesAsync(ct);

        return tag.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var tag = await repository.GetByIdAsync(id, ct);
        if (tag is null)
        {
            return false;
        }

        repository.Remove(tag);
        await repository.SaveChangesAsync(ct);

        return true;
    }

    public async Task<IReadOnlyList<TagResponse>> ListByCustomerAsync(Guid customerId, CancellationToken ct)
    {
        var tags = await repository.ListByCustomerAsync(customerId, ct);
        return tags.Select(t => t.ToResponse()).ToList();
    }

    public async Task<TagAssignResult> AssignToCustomerAsync(Guid customerId, Guid tagId, CancellationToken ct)
    {
        if (!await customerRepository.ExistsAsync(customerId, ct))
        {
            return TagAssignResult.CustomerNotFound;
        }

        if (await repository.GetByIdAsync(tagId, ct) is null)
        {
            return TagAssignResult.TagNotFound;
        }

        if (await repository.IsAssignedAsync(customerId, tagId, ct))
        {
            return TagAssignResult.AlreadyAssigned;
        }

        await repository.AssignToCustomerAsync(customerId, tagId, ct);
        await repository.SaveChangesAsync(ct);

        return TagAssignResult.Success;
    }

    public async Task<bool> RemoveFromCustomerAsync(Guid customerId, Guid tagId, CancellationToken ct)
    {
        var removed = await repository.RemoveFromCustomerAsync(customerId, tagId, ct);
        if (!removed)
        {
            return false;
        }

        await repository.SaveChangesAsync(ct);
        return true;
    }
}
