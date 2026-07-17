namespace CRM.Api.Entities;

public class Contact
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Position { get; set; }

    public Customer? Customer { get; set; }
}
