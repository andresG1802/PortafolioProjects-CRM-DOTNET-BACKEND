namespace CRM.Api.Entities;

public class Tag
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Color { get; set; }

    public ICollection<CustomerTag> CustomerTags { get; set; } = new List<CustomerTag>();
}
