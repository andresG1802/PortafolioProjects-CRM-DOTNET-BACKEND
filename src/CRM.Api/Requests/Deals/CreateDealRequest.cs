using FastEndpoints;
using FluentValidation;

namespace CRM.Api.Requests.Deals;

public class CreateDealRequest
{
    public required string Title { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Value { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public Guid? AssignedToUserId { get; set; }
}

public class CreateDealValidator : Validator<CreateDealRequest>
{
    public CreateDealValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Value).GreaterThanOrEqualTo(0);
    }
}
