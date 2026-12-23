using GameZoneBack.Models;

namespace Data_Access_Layer;

public interface IPersonData
{
    public Task<Person?> GetPersonByEmailAsync(string Email);
    public Task<int?> GetPersonIdByEmailAsync(string Email);
    public Task<Person?> AddNewPerson(Person person);

}

