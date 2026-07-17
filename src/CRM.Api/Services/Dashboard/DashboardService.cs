using CRM.Api.Database;
using CRM.Api.Entities.Enums;
using CRM.Api.Responses.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace CRM.Api.Services.Dashboard;

public class DashboardService(AppDbContext db)
{
    public async Task<DashboardResponse> GetSummaryAsync(CancellationToken ct)
    {
        var totalCustomers = await db.Customers.CountAsync(ct);
        var totalContacts = await db.Contacts.CountAsync(ct);
        var totalLeads = await db.Leads.CountAsync(ct);
        var totalDeals = await db.Deals.CountAsync(ct);

        var leadsByStatus = await db.Leads
            .GroupBy(l => l.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var dealsByStage = await db.Deals
            .GroupBy(d => d.Stage)
            .Select(g => new { Stage = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var openDealsValue = await db.Deals
            .Where(d => d.Stage != DealStage.Won && d.Stage != DealStage.Lost)
            .SumAsync(d => (decimal?)d.Value, ct) ?? 0m;

        var wonDealsValue = await db.Deals
            .Where(d => d.Stage == DealStage.Won)
            .SumAsync(d => (decimal?)d.Value, ct) ?? 0m;

        var pendingActivities = await db.Activities
            .CountAsync(a => a.Status == ActivityStatus.Pending, ct);

        var now = DateTime.UtcNow;
        var overdueActivities = await db.Activities
            .CountAsync(a => a.Status == ActivityStatus.Pending && a.DueDate != null && a.DueDate < now, ct);

        return new DashboardResponse
        {
            TotalCustomers = totalCustomers,
            TotalContacts = totalContacts,
            TotalLeads = totalLeads,
            LeadsByStatus = leadsByStatus.ToDictionary(x => x.Status.ToString(), x => x.Count),
            TotalDeals = totalDeals,
            OpenDealsValue = openDealsValue,
            WonDealsValue = wonDealsValue,
            DealsByStage = dealsByStage.ToDictionary(x => x.Stage.ToString(), x => x.Count),
            PendingActivities = pendingActivities,
            OverdueActivities = overdueActivities
        };
    }
}
