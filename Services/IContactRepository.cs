using ContactApp2.Models;
namespace ContactApp2.Services;


public interface IContactRepository
{
    IEnumerable<Contact> GetAll();
    Contact? GetById(int id);
    Contact Add(Contact contact);
    bool Update(Contact contact);
    bool Delete(int id);

}
