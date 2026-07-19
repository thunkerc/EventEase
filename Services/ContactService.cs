namespace EventEase.Services;

using EventEase.Models;

public class ContactService
{
    private static List<Contact> contacts = new()
    {
        new Contact
        {
            Id = 1,
            Name = "Alice Johnson",
            Email = "alice.johnson@email.com",
            Phone = "(555) 123-4567",
            Company = "Tech Solutions Inc",
            CreatedAt = DateTime.Now.AddDays(-30)
        },
        new Contact
        {
            Id = 2,
            Name = "Bob Smith",
            Email = "bob.smith@email.com",
            Phone = "(555) 234-5678",
            Company = "Global Marketing LLC",
            CreatedAt = DateTime.Now.AddDays(-20)
        },
        new Contact
        {
            Id = 3,
            Name = "Carol Williams",
            Email = "carol.williams@email.com",
            Phone = "(555) 345-6789",
            Company = "Finance Corp",
            CreatedAt = DateTime.Now.AddDays(-15)
        },
        new Contact
        {
            Id = 4,
            Name = "David Brown",
            Email = "david.brown@email.com",
            Phone = "(555) 456-7890",
            Company = "Creative Agency Co",
            CreatedAt = DateTime.Now.AddDays(-10)
        },
        new Contact
        {
            Id = 5,
            Name = "Emma Davis",
            Email = "emma.davis@email.com",
            Phone = "(555) 567-8901",
            Company = "EventEase Partners",
            CreatedAt = DateTime.Now.AddDays(-5)
        }
    };

    public Task<List<Contact>> GetAllContactsAsync()
    {
        return Task.FromResult(contacts.OrderByDescending(c => c.CreatedAt).ToList());
    }

    public Task<Contact?> GetContactByIdAsync(int id)
    {
        return Task.FromResult(contacts.FirstOrDefault(c => c.Id == id));
    }

    public Task<bool> AddContactAsync(Contact contact)
    {
        contact.Id = contacts.Max(c => c.Id) + 1;
        contact.CreatedAt = DateTime.Now;
        contacts.Add(contact);
        return Task.FromResult(true);
    }

    public Task<bool> UpdateContactAsync(Contact contact)
    {
        var existing = contacts.FirstOrDefault(c => c.Id == contact.Id);
        if (existing == null) return Task.FromResult(false);
        
        existing.Name = contact.Name;
        existing.Email = contact.Email;
        existing.Phone = contact.Phone;
        existing.Company = contact.Company;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteContactAsync(int id)
    {
        var contact = contacts.FirstOrDefault(c => c.Id == id);
        if (contact == null) return Task.FromResult(false);
        
        contacts.Remove(contact);
        return Task.FromResult(true);
    }
}
