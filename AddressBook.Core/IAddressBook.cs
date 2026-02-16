using AddressBook.Models;

namespace AddressBook.Core;

public interface IAddressBook
{
    bool AddContact(ContactPerson contact);
    IReadOnlyList<ContactPerson> GetContactsByInitial(char initial);
}
