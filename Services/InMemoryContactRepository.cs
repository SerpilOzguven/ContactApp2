using ContactApp2.Models;
using System.Data;

namespace ContactApp2.Services;

public class InMemoryContactRepository : IContactRepository
{
    private readonly List<Contact> _contacts;
    private int _nextId = 1;


    public InMemoryContactRepository()
    {
        _contacts = new List<Contact>();

        //seed data

        var seed = new List<Contact>
        {
            new Contact() { FirstName = "Ahmet", LastName = "Yılmaz", Email = "ahmet.yilmaz@example.com", Phone = "555-1234", Company = "BTK Akademi", Title = "Yazılım  Geliştirme Uzmanı", Notes = ".NET" },
            new Contact() { FirstName = "Ayşe", LastName = "Demir", Email = "ayşe.demir@example.com", Phone = "555-5678", Company = "Tech Solutions", Title = "Proje Yöneticisi", Notes = "Agile metodolojileri" },
            new Contact() { FirstName = "Mehmet", LastName = "Kara", Email = "mehmet.kara@example.com", Phone = "555-8765", Company = "Innovatech", Title = "Veri Analisti", Notes = "Python ve R uzmanı" },
            new Contact() { FirstName = "Elif", LastName = "Çelik", Email = "elif.celik@example.com", Phone = "555-4321", Company = "Creative Minds", Title = "Grafik Tasarımcı", Notes = "Adobe Creative Suite" },
            new Contact() { FirstName = "Can", LastName = "Aydın", Email = "can.aydın@example.com", Phone = "555-6789", Company = "WebWorks", Title = "Frontend Geliştirici", Notes = "React ve Vue.js deneyimi" },
            new Contact() { FirstName = "Zeynep", LastName = "Şahin", Email = "zeynep.sahin@example.com", Phone = "555-9876", Company = "DataCorp", Title = "Veritabanı Yöneticisi", Notes = "SQL ve NoSQL" },
            new Contact() { FirstName = "Emre", LastName = "Öztürk", Email = "emre.ozturk@example.com", Phone = "555-3456", Company = "CloudNet", Title = "Bulut Mühendisi", Notes = "AWS ve Azure sertifikalı" },
            new Contact() { FirstName = "Seda", LastName = "Kaya", Email = "seda.kaya@example.com", Phone = "555-6543", Company = "FinTech Solutions", Title = "Finansal Analist", Notes = "Finansal modelleme" }

        };
        foreach (var c in seed)
        {
            c.Id = _nextId++;
            _contacts.Add(c);
        }
    }

    List<Contact> Contacts { get; }
    List<Contact> Contacts1 { get; }
    List<Contact> Contacts2 { get; }

    public Contact Add(Contact contact)
    {
        contact.Id = _nextId++;
        _contacts.Add(contact);
        return contact;
    }
    public bool Delete(int id)
    {
        var existing = GetById(id);
        if (existing == null)
            return false;
        
        _contacts.Remove(existing);
        return true;
    }

    public IEnumerable<Contact> GetAll() => _contacts.OrderBy(c => c.LastName).ThenBy(c => c.FirstName);


    public Contact? GetById(int id) => 
        _contacts.FirstOrDefault(c => c.Id.Equals(id));

    public bool Update(Contact contact)
    {         var existing = GetById(contact.Id);
        if (existing == null)
        {
            return false;
        }
        existing.FirstName = contact.FirstName;
        existing.LastName = contact.LastName;
        existing.Email = contact.Email;
        existing.Phone = contact.Phone;
        existing.Company = contact.Company;
        existing.Title = contact.Title;
        existing.Notes = contact.Notes;
        return true;
    }
}
