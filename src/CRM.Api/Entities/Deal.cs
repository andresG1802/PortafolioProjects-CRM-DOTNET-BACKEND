using CRM.Api.Entities.Enums;

namespace CRM.Api.Entities;

public class Deal
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Value { get; set; }
    public DealStage Stage { get; set; } = DealStage.Prospecting;
    public DateTime? ExpectedCloseDate { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Customer? Customer { get; set; }
    public User? AssignedToUser { get; set; }
}
