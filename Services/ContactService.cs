using ContactManager.Models;

namespace ContactManager.Services
{
    public class ContactService
{
    private readonly List<Contact> contacts = [];
    private int _nextId = 0;

    public ContactService()
    {
    }

    public Contact? Add(string firstName, 
    string lastName, string email, string phone)
    {
        if(!string.IsNullOrEmpty(firstName) &&
        !string.IsNullOrEmpty(lastName) && !string.IsNullOrEmpty(email)
        && !string.IsNullOrEmpty(phone))
        {
            var newContact = new Contact
            {
               Id = _nextId++,
               FirstName = firstName,
               Email = email,
               Phone = phone,
               LastName = lastName,
               CreatedAt = DateTime.Now 
            };
            contacts.Add(newContact);
            return newContact;
        }
        return null;
    }

    public List<Contact> GetAll()
    {
        return contacts;
    }

    public Contact? GetById(int id)
    {
        return contacts.FirstOrDefault(c => c.Id == id);
    }

    public List<Contact> Search(string query)
    {
        return [.. contacts.Where(c => c.FullName.Contains(query, StringComparison.OrdinalIgnoreCase))];
    }

    public bool Update(int id, string firstName, string lastName, string phone, string email)
    {
        var contactToUpdate = contacts.FirstOrDefault(c => c.Id == id);
        if(contactToUpdate == null)
            return false;
        
        contactToUpdate.FirstName = !string.IsNullOrEmpty(firstName) 
        && contactToUpdate.FirstName != firstName ? firstName : contactToUpdate.FirstName;
        contactToUpdate.LastName = !string.IsNullOrEmpty(lastName) 
        && contactToUpdate.LastName != lastName ? lastName : contactToUpdate.LastName;
        contactToUpdate.Phone = !string.IsNullOrEmpty(phone) 
        && contactToUpdate.Phone != phone ? phone : contactToUpdate.Phone;
        contactToUpdate.Email = !string.IsNullOrEmpty(email) 
        && contactToUpdate.Email != email ? email : contactToUpdate.Email;

        return true;
    }

    public bool Delete(int id)
    {
        var contactToDelete = contacts.FirstOrDefault(c => c.Id == id);
        if(contactToDelete == null)
            return false;
        return contacts.Remove(contactToDelete);
    }

    public void LoadContacts(List<Contact> contactsToLoad)
    {
        contacts.Clear();
        contacts.AddRange(contactsToLoad);
        _nextId = contacts.Count != 0 ? contacts.Max(c => c.Id)+1 : 1;
    }


}
}
