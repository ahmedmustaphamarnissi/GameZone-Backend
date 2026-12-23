using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Microsoft.Extensions.Configuration;

namespace Business_Layer
{
    public class clsCountry : ICountryService
    {
        private readonly ICountriesData _countriesData;

        public clsCountry(ICountriesData countriesData)
        {
            _countriesData = countriesData;
        }

        public async Task<int?> GetCountryIdByCountryCodeAsync(string countryCode)
        {
            var Id = await _countriesData.GetCountryIdByCountryCodeAsync(countryCode);
            if (Id == null)
                throw new ArgumentException("Country code not found.");
            return Id;
        }
    }
}
