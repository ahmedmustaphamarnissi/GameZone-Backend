
namespace Business_Layer;

public interface ICountryService
{
    public Task<int?> GetCountryIdByCountryCodeAsync(string countryCode);
}
