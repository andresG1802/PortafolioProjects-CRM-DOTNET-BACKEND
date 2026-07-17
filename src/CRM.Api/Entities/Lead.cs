using CRM.Api.Entities.Enums;

namespace CRM.Api.Entities;

public class Lead
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Source { get; set; }
    public LeadStatus Status { get; set; } = LeadStatus.New;
    public Guid? AssignedToUserId { get; set; }
    public DateTime CreatedAt { get; set; }

    public User? AssignedToUser { get; set; }
}
