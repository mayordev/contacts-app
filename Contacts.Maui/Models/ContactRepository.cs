using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contacts.Maui.Models
{
    public static class ContactRepository
    {
        public static List<Contact> contacts = new List<Contact>()
    {
        new Contact { ContactId = 1, Name = "John Doe", Email = "JohnDoe@gmail.com" },
        new Contact { ContactId = 2, Name = "Jane Doe", Email = "JaneDoe@gmail.com" },
        new Contact { ContactId = 3, Name = "Tom Hanks",Email = "TomHanks@gmail.com" },
        new Contact { ContactId = 4, Name = "Frank Liu",Email = "frankliu@gmail.com" }
    };


        public static List<Contact> GetContacts() => contacts;

        public static Contact GetContactById(int contactId)
        {
            var contact = contacts.FirstOrDefault(x => x.ContactId == contactId);
            if (contact != null)
            {
                return new Contact
                {
                    ContactId = contactId,
                    Address = contact.Address,
                    Email = contact.Email,
                    Name = contact.Name,
                    Phone = contact.Phone,
                };
            }return null;
        }

        public static void UpdateContact(int contactId, Contact contact)
        {
            if (contactId != contact.ContactId) return;

            var contactToUpdate = contacts.FirstOrDefault(x => x.ContactId == contactId);
            if (contactToUpdate != null)
            {
                contactToUpdate.Address = contact.Address;
                contactToUpdate.Email = contact.Email;
                contactToUpdate.Name = contact.Name;
                contactToUpdate.Phone = contact.Phone;

            }
            

        }

        public static void AddContact(Contact contact)
        {
            var maxId = contacts.Max(x=>x.ContactId);
            contact.ContactId = maxId + 1;
            contacts.Add(contact);
        }

        public static void DeleteContact(int contactId)
        {
            var contact = contacts.FirstOrDefault(x => x.ContactId == contactId);
            if (contact != null)
            {
                contacts.Remove(contact);
            }
        }

        public static List<Contact> SearchContacts(string filterText)
        {
          var contactss =  contacts.Where(x=> !string.IsNullOrWhiteSpace(x.Name) && x.Name.StartsWith(filterText, StringComparison.OrdinalIgnoreCase))?.ToList();
            if (contactss == null || contacts.Count <= 0) 
            {
                contactss = contacts.Where(x => !string.IsNullOrWhiteSpace(x.Email) && x.Email.StartsWith(filterText, StringComparison.OrdinalIgnoreCase))?.ToList();
            }
            else
                return contactss;
            if (contactss == null || contacts.Count <= 0)
            {
                contactss = contacts.Where(x => !string.IsNullOrWhiteSpace(x.Phone) && x.Phone.StartsWith(filterText, StringComparison.OrdinalIgnoreCase))?.ToList();
            }
            else
                return contactss;
            if (contactss == null || contacts.Count <= 0)
            {
                contactss = contacts.Where(x => !string.IsNullOrWhiteSpace(x.Address) && x.Address.StartsWith(filterText, StringComparison.OrdinalIgnoreCase))?.ToList();
            }
            else
                return contactss;
            return contactss;
        }
    }
}
