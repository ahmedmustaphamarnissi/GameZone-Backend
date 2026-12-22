using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Microsoft.Extensions.Configuration;
using Models.DTO;

namespace Business_Layer;

// Business Layer responsibility:
// This class decides WHAT the application should do (business rules/decisions),
// while ICategoriesData handles HOW the data is retrieved from SQL Server.
// Notice we no longer use `new CategoriesData(_config)` inside the methods.
public class clsCategories : ICategoriesService
{
    private readonly ICategoriesData _categoriesData;

    // Constructor Injection:
    // We inject ICategoriesData instead of creating CategoriesData with `new`.
    // This makes clsCategories independent from EF Core/SQL Server and allows
    // unit tests to pass in a fake/mock implementation of ICategoriesData.
    public clsCategories(ICategoriesData categoriesData)
    {
        _categoriesData = categoriesData;
    }

    // Temporary compatibility constructor so unrelated controllers
    // (GamesController and filtrationController) continue to compile
    // without refactoring the rest of the project.
    public clsCategories(IConfiguration config)
        : this(new CategoriesData(config))
    {
    }

    public async Task<List<CategoriesDTO>?> GetCategoriesAsync()
    {
        var data = await _categoriesData.GetCategoriesAsync();

        // Business rule: null data from the data layer is treated as an error.
        if (data == null)
            throw new ArgumentException("Categories are not found");

        return data;
    }

    public async Task<bool> CheckIfCategorieExist(int Id)
    {
        return await _categoriesData.CheckIfCategorieExist(Id);
    }
}
