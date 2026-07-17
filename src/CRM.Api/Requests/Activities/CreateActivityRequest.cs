using CRM.Api.Entities.Enums;
using FastEndpoints;
using FluentValidation;

namespace CRM.Api.Requests.Activities;

public class CreateActivityRequest
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public ActivityType Type { get; set; }
    public DateTime? DueDate { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? DealId { get; set; }
    public Guid? AssignedToUserId { get; set; }
}

public class CreateActivityValidator : Validator<CreateActivityRequest>
{
    public CreateActivityValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}
