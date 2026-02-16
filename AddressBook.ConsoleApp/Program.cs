using AddressBook.Core;
using AddressBook.Models;
using AddressBook.Service;

IAddressBook addressBook = new AddressBookService();

while (true)
{
    Console.WriteLine("\n1. Add Contact");
    Console.WriteLine("2. Display Contacts by First Letter");
    Console.WriteLine("3. Exit");
    Console.Write("Choose option: ");

    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out int choice))
    {
        Console.WriteLine("Invalid option.");
        continue;
    }

    if (choice == 1)
    {
        Console.Write("Enter Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter Email: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Enter Phone: ");
        string phone = Console.ReadLine() ?? "";

        Console.Write("Enter Address: ");
        string address = Console.ReadLine() ?? "";

        var contact = new ContactPerson
        {
            Name = name,
            Email = email,
            PhoneNumber = phone,
            Address = address
        };

        if (addressBook.AddContact(contact))
            Console.WriteLine("✅ Contact added successfully!");
        else
            Console.WriteLine("❌ Email already exists. Contact not added.");
    }
    else if (choice == 2)
    {
        Console.Write("Enter starting character: ");
        string? charInput = Console.ReadLine();
        if (string.IsNullOrEmpty(charInput))
        {
            Console.WriteLine("Invalid character.");
            continue;
        }

        char ch = charInput[0];
        var contacts = addressBook.GetContactsByInitial(ch);

        if (contacts.Count == 0)
            Console.WriteLine("⚠️ No contacts found for this letter.");
        else
            foreach (var contact in contacts)
                Console.WriteLine(contact);
    }
    else if (choice == 3)
    {
        break;
    }
}
