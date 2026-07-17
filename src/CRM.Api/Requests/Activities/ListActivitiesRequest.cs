using CRM.Api.Common;
using CRM.Api.Entities.Enums;

namespace CRM.Api.Requests.Activities;

public class ListActivitiesRequest : PagedRequest
{
    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? DealId { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public ActivityStatus? Status { get; set; }
}
