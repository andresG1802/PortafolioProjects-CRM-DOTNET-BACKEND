using FastEndpoints;
using FluentValidation;

namespace CRM.Api.Requests.Leads;

public class CreateLeadRequest
{
    public required string Name { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Source { get; set; }
    public Guid? AssignedToUserId { get; set; }
}

public class CreateLeadValidator : Validator<CreateLeadRequest>
{
    public CreateLeadValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrEmpty(x.Email));
    }
}
