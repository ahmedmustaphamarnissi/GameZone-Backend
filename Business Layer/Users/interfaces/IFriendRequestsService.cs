using Models.DTO;

namespace Business_Layer;

public interface IFriendRequestsService
{
    Task<GetFriendRequestDTO?> GetFriendRequestsAsync(int userId, int pageSize, int pageNumber);
    Task<bool> PerformActionOnFriendRequest(int userId, PerformActionOnFriendRequestDTO dto);
    Task<GetFriendsDTO?> GetFriendAsync(int userId, GetFriendsRequest request);
    Task<bool> CheckIfExistFriend(int friendRequestId);
    Task<bool> DeleteFriendAsync(int friendRequestId);
    Task<GetBlockedFriendsDto?> GetBlockedFriendsAsync(int userId, GetFriendsRequest request);
    Task<GetUsersDTO?> GetUsersAsync(int userId, GetUsersRequest request);
    Task<bool> CheckIfExistFriendship(int currentUserId, int userId);
    Task<bool> CreateNewFrienshipAsync(int currentUserId, int userId);
    Task<bool> UpdateStateFromRejectedToPending(int currentUserId, int userId);
    Task<GetUsersDTO?> GetUserFriendsAsync(int userId, GetUsersRequest request, int? myId = null);
    Task<bool> CheckIfIdFromFriendsList(int currentUserId, int userId);
}
