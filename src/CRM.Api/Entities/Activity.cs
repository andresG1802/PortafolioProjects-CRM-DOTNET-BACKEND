using CRM.Api.Entities.Enums;

namespace CRM.Api.Entities;

public class Activity
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public ActivityType Type { get; set; }
    public ActivityStatus Status { get; set; } = ActivityStatus.Pending;
    public DateTime? DueDate { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? DealId { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public Customer? Customer { get; set; }
    public Lead? Lead { get; set; }
    public Deal? Deal { get; set; }
    public User? AssignedToUser { get; set; }
}
