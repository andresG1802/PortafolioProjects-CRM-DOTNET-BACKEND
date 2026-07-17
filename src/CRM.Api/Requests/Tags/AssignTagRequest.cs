namespace CRM.Api.Requests.Tags;

public class AssignTagRequest
{
    public Guid CustomerId { get; set; }
    public Guid TagId { get; set; }
}
