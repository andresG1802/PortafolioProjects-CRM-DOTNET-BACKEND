using CRM.Api.Common;
using CRM.Api.Entities;
using CRM.Api.Repositories.Leads;
using CRM.Api.Requests.Leads;
using CRM.Api.Responses.Leads;

namespace CRM.Api.Services.Leads;

public class LeadService(ILeadRepository repository)
{
    public async Task<PagedResponse<LeadResponse>> ListAsync(ListLeadsRequest req, CancellationToken ct)
    {
        var (items, total) = await repository.ListAsync(req.PageNumber, req.PageSize, req.Status, ct);

        return new PagedResponse<LeadResponse>
        {
            Items = items.Select(l => l.ToResponse()),
            TotalCount = total,
            PageNumber = req.PageNumber,
            PageSize = req.PageSize
        };
    }

    public async Task<LeadResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var lead = await repository.GetByIdAsync(id, ct);
        return lead?.ToResponse();
    }

    public async Task<LeadResponse> CreateAsync(CreateLeadRequest req, CancellationToken ct)
    {
        var lead = new Lead
        {
            Id = Guid.NewGuid(),
            Name = req.Name,
            Email = req.Email,
            Phone = req.Phone,
            Source = req.Source,
            AssignedToUserId = req.AssignedToUserId,
            CreatedAt = DateTime.UtcNow
        };

        await repository.AddAsync(lead, ct);
        await repository.SaveChangesAsync(ct);

        return lead.ToResponse();
    }

    public async Task<LeadResponse?> UpdateAsync(UpdateLeadRequest req, CancellationToken ct)
    {
        var lead = await repository.GetByIdAsync(req.Id, ct);
        if (lead is null)
        {
            return null;
        }

        lead.Name = req.Name;
        lead.Email = req.Email;
        lead.Phone = req.Phone;
        lead.Source = req.Source;
        lead.Status = req.Status;
        lead.AssignedToUserId = req.AssignedToUserId;

        await repository.SaveChangesAsync(ct);

        return lead.ToResponse();
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var lead = await repository.GetByIdAsync(id, ct);
        if (lead is null)
        {
            return false;
        }

        repository.Remove(lead);
        await repository.SaveChangesAsync(ct);

        return true;
    }
}
