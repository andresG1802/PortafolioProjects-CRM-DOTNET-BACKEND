namespace CRM.Api.Responses.Tags;

public class TagResponse
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Color { get; set; }
}
