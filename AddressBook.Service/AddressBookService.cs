using AddressBook.Core;
using AddressBook.Models;

namespace AddressBook.Service;

public class AddressBookService : IAddressBook
{
    private readonly Dictionary<char, List<ContactPerson>> _contactsByInitial = new();
    private readonly HashSet<string> _emails = new();
    private int _idCounter = 1;

    public bool AddContact(ContactPerson contact)
    {
        if (_emails.Contains(contact.Email))
            return false;

        contact.Id = _idCounter++;
        _emails.Add(contact.Email);

        char key = char.ToUpper(contact.Name[0]);
        if (!_contactsByInitial.ContainsKey(key))
            _contactsByInitial[key] = new List<ContactPerson>();

        _contactsByInitial[key].Add(contact);
        return true;
    }

    public IReadOnlyList<ContactPerson> GetContactsByInitial(char initial)
    {
        char key = char.ToUpper(initial);
        return _contactsByInitial.TryGetValue(key, out var list) ? list : Array.Empty<ContactPerson>();
    }
}
