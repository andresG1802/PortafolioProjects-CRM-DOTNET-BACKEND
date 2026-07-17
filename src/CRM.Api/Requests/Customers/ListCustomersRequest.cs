using CRM.Api.Common;

namespace CRM.Api.Requests.Customers;

public class ListCustomersRequest : PagedRequest
{
    public string? Search { get; set; }
}
