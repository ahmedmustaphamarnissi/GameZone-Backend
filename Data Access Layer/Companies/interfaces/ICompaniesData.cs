

using Models.Data.enums.Sorts;
using Models.DTO;

namespace Data_Access_Layer;

public interface ICompaniesData
{
    public Task<List<CompaniesDTO>?> getCompaniesAsync(int PageNumber, int PageSize, PublishersOrderBy order);
    public Task<List<CompaniesDTO>?> getCompaniesBySearchAsync(int PageSize, string search);
    public Task<bool> CheckIfCompanyExist(int Id);
    public Task<CompanyDetailsDTO?> GetCompanyDetailsAsync(int id);
    public Task<List<CompaniesDTO>?> getAllCompaniesAsync();
}
