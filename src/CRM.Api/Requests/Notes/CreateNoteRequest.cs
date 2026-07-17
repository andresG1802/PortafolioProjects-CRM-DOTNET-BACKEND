using FastEndpoints;
using FluentValidation;

namespace CRM.Api.Requests.Notes;

public class CreateNoteRequest
{
    public required string Content { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? LeadId { get; set; }
    public Guid? DealId { get; set; }
    public Guid? CreatedByUserId { get; set; }
}

public class CreateNoteValidator : Validator<CreateNoteRequest>
{
    public CreateNoteValidator()
    {
        RuleFor(x => x.Content).NotEmpty().MaximumLength(4000);
        RuleFor(x => x)
            .Must(x => x.CustomerId is not null || x.LeadId is not null || x.DealId is not null)
            .WithMessage("A note must be linked to a customer, lead or deal.");
    }
}
