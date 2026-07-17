using CRM.Api.Common;

namespace CRM.Api.Requests.Notes;

public class ListNotesRequest : PagedRequest
{
    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? DealId { get; set; }
}
