using CRM.Api.Entities.Enums;

namespace CRM.Api.Responses.Deals;

public class DealResponse
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Value { get; set; }
    public DealStage Stage { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public DateTime CreatedAt { get; set; }
}
