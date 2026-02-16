namespace AddressBook.Models;

public class ContactPerson
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Address { get; set; }

    public override string ToString() =>
        $"Id: {Id}, Name: {Name}, Email: {Email}, Phone: {PhoneNumber}, Address: {Address}";
}
