using Models.DTO;

namespace Business_Layer;

public interface IInstalationGamesService
{
    Task<int?> CreateNewInstalationColumn(PostInstalationGameDTO postInstalationGameDTO, int userId);
    Task<bool> CheckIfInstallationGameExist(int InstallationId, int userId);
    Task<bool> UpdateInstalationGame(UpdateInstalationGameDTO request);
    Task<bool> DeleteInstallationGame(int InstallationId);
}
