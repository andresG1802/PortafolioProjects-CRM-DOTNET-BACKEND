namespace CRM.Api.Responses.Notes;

public class NoteResponse
{
    public Guid Id { get; set; }
    public required string Content { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? DealId { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
}
