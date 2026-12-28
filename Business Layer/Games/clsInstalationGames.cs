using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using Models.DTO;

namespace Business_Layer;

public class clsInstalationGames : IInstalationGamesService
{
    private readonly IInstalationGamesData _instalationGamesData;

    public clsInstalationGames(IInstalationGamesData instalationGamesData)
    {
        _instalationGamesData = instalationGamesData;
    }

    public async Task<int?> CreateNewInstalationColumn(
        PostInstalationGameDTO postInstalationGameDTO, int userId)

    {
        var data = await _instalationGamesData.CreateNewInstalationColumn(postInstalationGameDTO, userId);
        if (data == null)
            throw new ArgumentException("Error creating new instalation column");
        return data;

    }

    public async Task<bool> CheckIfInstallationGameExist(int InstallationId, int userId)
    {
        return await _instalationGamesData.CheckIfInstallationGameExist(InstallationId, userId);
    }

    public async Task<bool> UpdateInstalationGame(UpdateInstalationGameDTO request)
    {
        return await _instalationGamesData.UpdateInstallationGame(request);
    }

    public async Task<bool> DeleteInstallationGame(int InstallationId)
    {
        return await _instalationGamesData.DeleteInstallationGame(InstallationId);
    }

    
}