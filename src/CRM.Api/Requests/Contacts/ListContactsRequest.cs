using CRM.Api.Common;

namespace CRM.Api.Requests.Contacts;

public class ListContactsRequest : PagedRequest
{
    public Guid? CustomerId { get; set; }
}
