using CRM.Api.Common;

namespace CRM.Api.Requests.Deals;

public class ListDealsRequest : PagedRequest
{
    public Guid? CustomerId { get; set; }
}
