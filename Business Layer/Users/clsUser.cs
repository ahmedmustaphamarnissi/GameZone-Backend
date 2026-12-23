using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data_Access_Layer;
using GameZoneBack.Models;
using Microsoft.Extensions.Configuration;
using Models.Data.enums;
using Models.DTO;
using Models.DTO.Auth;


namespace Business_Layer
{
    public class clsUser : IUserService
    {
        private readonly IUserData _userData;

        public clsUser(IUserData userData)
        {
            _userData = userData;
        }
        public clsUser(IConfiguration config, IFileStorageService? fileStorage = null)
            : this(new UserData(config, fileStorage)) { }

        public async Task<User?> GetUserByUserNameAsync(string username)
        {
            var user = await _userData.GetUserByUserNameAsync(username);
            if (user == null)
                throw new ArgumentException("user is not found");
            return user;
        }
        public async Task<User?> AddNewUserAsync(RegisterRequest request, int CountryId)
        {

            PersonDTO person = new PersonDTO
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                CountryId = CountryId,
                DateOfBirth = request.DateOfBirth,
                Email = request.Email,
            };

            UserDTO user = new UserDTO
            {
                Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
                UserName = request.UserName,
                StatusID = (int)PersonStatus.Active,
            };
            var result = await _userData.AddNewUserAsync(person, user);
            if (result == null)
                throw new ArgumentException("user is not added");
            return result;
        }

        public async Task<int?> GetUserIdByEmailAsync(string UserName)
        {
            return await _userData.GetUserIdByEmailAsync(UserName);
        }

        public async Task<User?> GetUserByUserIdAsync(int userId)
        {
            return await _userData.GetUserByUserIdAsync(userId);
        }
        public async Task<bool> CheckIfUserExist(int Id)
        {
            return await _userData.CheckIfUserExistAsync(Id);
        }
        public async Task<bool> CheckIfUserProfileExistAsync(int Id)
        {
            return await _userData.CheckIfUserProfileExistAsync(Id);
        }
        public async Task<bool> CheckIfTheUserBlocked(int Id, int currentUserId)
        {
            return await _userData.CheckIfTheUserBlocked(Id, currentUserId);
        }
        public async Task<ProfileDTO?> GetUserProfileAsync(
    int Id,
    bool IsMyProfile = false,
    int? myId = null)
        {
            var data = await _userData.GetUserProfileAsync(Id, IsMyProfile, myId);
            if (data == null)
                throw new ArgumentException("not found user profile");
            return data;
        }

        public async Task<UserDashboardDTO?> GetUserDashboardAsync(int userId)
        {
            var data = await _userData.GetUserDashboardAsync(userId);
            if (data == null)
                throw new ArgumentException("not found user dashboard");
            return data;
        }
        public async Task<UserProfileSettingsDTO?> GetUserProfileSettingsAsync(int userId)
        {
            var data = await _userData.GetUserProfileSettingsAsync(userId);
            if (data == null)
                throw new ArgumentException("not found user dashboard");
            return data;
        }

        public async Task<bool?> InactiveUserAccount(int userId)
        {
            return await _userData.InactiveUserAccount(userId);
        }

        public async Task<bool?> ChangeUserPassword(int userId, string Password)
        {
            return await _userData.ChangeUserPassword(userId, Password);
        }

        public async Task<bool?> ChangeUserCredentialsAsync(
    int userId,
    UpdateUserDTO request)
        {
            return await _userData.ChangeUserCredentialsAsync(userId, request);
        }
    }
}
