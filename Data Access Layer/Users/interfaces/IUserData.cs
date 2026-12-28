
using GameZoneBack.Models;
using Models.DTO;
using Models.DTO.Auth;

namespace Data_Access_Layer;

public interface IUserData
{
    public Task<User?> GetUserByUserNameAsync(string username);
    public Task<User?> AddNewUserAsync(PersonDTO personData, UserDTO UserData);
    public Task<int?> GetUserIdByEmailAsync(string UserName);
    public Task<User?> GetUserByUserIdAsync(int userId);
    public Task<bool> CheckIfUserExistAsync(int Id);
    public Task<bool> CheckIfUserProfileExistAsync(int Id);
    public Task<bool> CheckIfTheUserBlocked(int Id, int currentUserId);
    public Task<ProfileDTO?> GetUserProfileAsync(int Id, bool IsMyProfile = false, int? myId = null);
    public Task<UserDashboardDTO?> GetUserDashboardAsync(int userId);
    public Task<UserProfileSettingsDTO?> GetUserProfileSettingsAsync(int userId);
    public Task<bool?> InactiveUserAccount(int userId);
    public Task<bool?> ChangeUserPassword(int userId, string Password);
    public Task<bool?> ChangeUserCredentialsAsync(int userId, UpdateUserDTO request);
    public Task<string?> GetUserNameById(int userId);
}
