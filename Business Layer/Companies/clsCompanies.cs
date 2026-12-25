using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Microsoft.Extensions.Configuration;
using Models.Data.enums.Sorts;
using Models.DTO;

namespace Business_Layer;

public class clsCompanies : ICompaniesService
{
    private readonly ICompaniesData _companiesData;
    public clsCompanies(ICompaniesData companiesData)
    {
        _companiesData = companiesData;
    }
    public clsCompanies(IConfiguration config) : this(new CompaniesData(config))
    {

    }
    public async Task<List<CompaniesDTO>?> getCompaniesAsync(int pageNumber, int pageSize, PublishersOrderBy order)
    {
        List<CompaniesDTO>? companies = await _companiesData.getCompaniesAsync(pageNumber, pageSize, order);
        if (companies == null)
            throw new ArgumentException("companies are not found");
        return companies;
    }

    public async Task<List<CompaniesDTO>?> getCompaniesBySearchAsync(int PageSize, string search)
    {
        List<CompaniesDTO>? companies = await _companiesData.getCompaniesBySearchAsync(PageSize, search);
        if (companies == null)
            throw new ArgumentException("companies are not found");
        return companies;
    }

    public async Task<bool> CheckIfCompanyExist(int Id)
    {
        return await _companiesData.CheckIfCompanyExist(Id);
    }

    public async Task<CompanyDetailsDTO?> getCompanyDetailsAsync(int Id)
    {
        CompanyDetailsDTO? company = await _companiesData.GetCompanyDetailsAsync(Id);
        if (company == null)
            throw new ArgumentException("company details are not found");
        return company;
    }
}
