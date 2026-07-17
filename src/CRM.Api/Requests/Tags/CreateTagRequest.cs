using FastEndpoints;
using FluentValidation;

namespace CRM.Api.Requests.Tags;

public class CreateTagRequest
{
    public required string Name { get; set; }
    public string? Color { get; set; }
}

public class CreateTagValidator : Validator<CreateTagRequest>
{
    public CreateTagValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Color).MaximumLength(20);
    }
}
