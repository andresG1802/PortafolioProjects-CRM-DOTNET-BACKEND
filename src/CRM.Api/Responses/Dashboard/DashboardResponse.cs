namespace CRM.Api.Responses.Dashboard;

public class DashboardResponse
{
    public int TotalCustomers { get; set; }
    public int TotalContacts { get; set; }
    public int TotalLeads { get; set; }
    public required Dictionary<string, int> LeadsByStatus { get; set; }
    public int TotalDeals { get; set; }
    public decimal OpenDealsValue { get; set; }
    public decimal WonDealsValue { get; set; }
    public required Dictionary<string, int> DealsByStage { get; set; }
    public int PendingActivities { get; set; }
    public int OverdueActivities { get; set; }
}
