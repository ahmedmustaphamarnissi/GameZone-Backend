using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameZoneBack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using Models.DTO;

namespace Data_Access_Layer;

// Data Access Layer responsibility:
// This class only knows HOW to talk to SQL Server using EF Core / DbContext.
// It does not make business decisions (for example, whether null should throw).
// Implementing ICategoriesData allows the Business Layer to depend on an
// abstraction rather than directly on this concrete database class.
public class CategoriesData : BaseData, ICategoriesData
{
    public CategoriesData(IConfiguration config) : base(config)
    {
        
    }


    public async Task<List<CategoriesDTO> ?> GetCategoriesAsync()
    {
        using var context = CreateDbContext();
        var data = await context.GamesTypes.AsNoTracking().Select(g => new CategoriesDTO
        {
            CategoryId = g.Id,
            CategoryName = g.TypeName,
            GamesCount = g.GameGenres.Count(),
        }).ToListAsync();
        return data; 
    }
    public async Task<bool> CheckIfCategorieExist(int Id)
    {
        using var context = CreateDbContext();
        return await context.GamesTypes.AnyAsync(g => g.Id == Id);
    }
}
