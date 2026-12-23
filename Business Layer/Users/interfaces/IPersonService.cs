
using GameZoneBack.Models;
using Models.DTO;

namespace Business_Layer;

public interface IPersonService
{
    public Task<Person?> GetPersonByEmailAsync(string Email);
    public Task<Person?> AddNewPersonAsync(PersonDTO personData);
    public Task<int?> GetPersonIdByEmailAsync(string Email);
}
