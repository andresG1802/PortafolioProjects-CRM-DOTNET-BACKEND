namespace CRM.Api.Requests.Tags;

public class RemoveTagRequest
{
    public Guid CustomerId { get; set; }
    public Guid TagId { get; set; }
}
