using CRM.Api.Entities.Enums;
using FastEndpoints;
using FluentValidation;

namespace CRM.Api.Requests.Deals;

public class UpdateDealRequest
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public decimal Value { get; set; }
    public DealStage Stage { get; set; }
    public DateTime? ExpectedCloseDate { get; set; }
    public Guid? AssignedToUserId { get; set; }
}

public class UpdateDealValidator : Validator<UpdateDealRequest>
{
    public UpdateDealValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Value).GreaterThanOrEqualTo(0);
    }
}
