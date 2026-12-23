using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using GameZoneBack.Models;
using Microsoft.Extensions.Configuration;
using Models.Data.enums;
using Models.DTO;

namespace Business_Layer;

public class clsPerson : IPersonService
{
    private readonly IPersonData _personData;

    public clsPerson(IPersonData personData)
    {
        _personData = personData;
    }
    public clsPerson(IConfiguration config) : this(new PersonData(config)) { }
    async public Task<Person?> GetPersonByEmailAsync(string Email)
    {
        var person = await _personData.GetPersonByEmailAsync(Email);

        return person;
    }

    async public Task<Person?> AddNewPersonAsync(PersonDTO personData)
    {

        var per = new Person
        {
            FirstName = personData.FirstName,
            LastName = personData.LastName,
            Email = personData.Email,
            CountryId = personData.CountryId,
            DateOfBirth = personData.DateOfBirth,
            GradeId = (int)PersonGrade.Customer
        };
        Person? person = await _personData.AddNewPerson(per);
        if (person == null)
            throw new ArgumentException("person is not added");
        return person;
    }

    public async Task<int?> GetPersonIdByEmailAsync(string Email)
    {
        return await _personData.GetPersonIdByEmailAsync(Email);
    }

}
