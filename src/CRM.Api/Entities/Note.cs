namespace CRM.Api.Entities;

public class Note
{
    public Guid Id { get; set; }
    public required string Content { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? DealId { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Customer? Customer { get; set; }
    public Lead? Lead { get; set; }
    public Deal? Deal { get; set; }
    public User? CreatedByUser { get; set; }
}
