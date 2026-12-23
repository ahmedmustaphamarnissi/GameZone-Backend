
namespace Data_Access_Layer;

public interface ICountriesData
{
    public Task<int?> GetCountryIdByCountryCodeAsync(string countryCode);
}
