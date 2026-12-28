using Models.DTO;

namespace Data_Access_Layer;

public interface IInstalationGamesData
{
    Task<bool> CheckIfInstallationGameExist(int InstallationId, int userId);
    Task<int?> CreateNewInstalationColumn(PostInstalationGameDTO postInstalationGameDTO, int userId);
    Task<bool> UpdateInstallationGame(UpdateInstalationGameDTO request);
    Task<bool> DeleteInstallationGame(int InstallationId);
}
