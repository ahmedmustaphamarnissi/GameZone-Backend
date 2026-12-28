using Models.DTO;

namespace Data_Access_Layer;

public interface IFriendRequestsData
{
    Task<GetFriendRequestDTO?> GetFriendRequests(int userId, int pageSize, int pageNumber);
    Task<bool> PerformActionOnFriendRequest(int userId, PerformActionOnFriendRequestDTO dto);
    Task<GetFriendsDTO?> GetFriendAsync(int userId, GetFriendsRequest request);
    Task<bool> CheckIfExistFriend(int friendRequestId);
    Task<bool> CheckIfExistFriendship(int currentUserId, int userId);
    Task<bool> DeleteFriendAsync(int friendRequestId);
    Task<GetBlockedFriendsDto?> GetBlockedFriendAsync(int userId, GetFriendsRequest request);
    Task<GetUsersDTO?> GetUsersAsync(int userId, GetUsersRequest request);
    Task<GetUsersDTO?> GetUserFriendsAsync(int userId, GetUsersRequest request, int? myId = null);
    Task<bool> CreateNewFrienship(int currentUserId, int userId);
    Task<bool> UpdateStateFromRejectedToPending(int currentUserId, int userId);
    Task<List<SearchOnFriendsDTO>> GetUsersYouMightKhnowAsync(int userId);
    Task<List<FriendsActivitiesItem>> GetFriendsRecentActivitiesAsync(int userId, int numberToShow = 8);
    Task<SimpleUserData?> GetSenderData(int friendRequestId);
    Task<bool> CheckIfIdFromFriendsList(int currentUserId, int userId);
}
