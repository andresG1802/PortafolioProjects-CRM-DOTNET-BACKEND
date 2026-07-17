using CRM.Api.Common;
using CRM.Api.Entities.Enums;

namespace CRM.Api.Requests.Leads;

public class ListLeadsRequest : PagedRequest
{
    public LeadStatus? Status { get; set; }
}
