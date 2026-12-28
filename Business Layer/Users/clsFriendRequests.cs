using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using Data_Access_Layer;
using GameZoneBack.Models;
using Microsoft.Extensions.Configuration;
using Models.Data.enums;
using Models.DTO;

namespace Business_Layer;

public class clsFriendRequests : IFriendRequestsService
{
    private readonly IFriendRequestsData _friendRequestsData;
    private readonly IUserData _userData;
    private readonly INotificationsData _notificationsData;

    public clsFriendRequests(
        IFriendRequestsData friendRequestsData,
        IUserData userData,
        INotificationsData notificationsData)
    {
        _friendRequestsData = friendRequestsData;
        _userData = userData;
        _notificationsData = notificationsData;
    }

    public async Task<GetFriendRequestDTO?> GetFriendRequestsAsync(
    int userId,
    int pageSize,
    int pageNumber)
    {
        var data = await _friendRequestsData.GetFriendRequests(userId, pageSize, pageNumber);
        if (data == null)
            throw new ArgumentException("Error getting friend requests");
        return data;
    }
    public async Task<bool> PerformActionOnFriendRequest(int userId, PerformActionOnFriendRequestDTO dto)
    {
        var result = await _friendRequestsData.PerformActionOnFriendRequest(userId, dto);
        if (!result)
            throw new ArgumentException("Error performing action on friend request");

        if (dto.action == Models.Data.enums.FriendRequestActions.Accept && result == true)
        {
            var senderData = await _friendRequestsData.GetSenderData(dto.friendRequestId);
            await _notificationsData
                .NotificateUserAsync(senderData.UserId, enNotificationType.FriendRequestAccepted
                , senderData?.UserName ?? "user");

        }

        return result;
    }
    public async Task<GetFriendsDTO?> GetFriendAsync(
    int userId,
    GetFriendsRequest request)

    {
        var result = await _friendRequestsData.GetFriendAsync(userId, request);
        if (result == null)
            throw new ArgumentException("Error getting friends");
        return result;
    }

    public async Task<bool> CheckIfExistFriend(int friendRequestId)
    {
        return await _friendRequestsData.CheckIfExistFriend(friendRequestId);
    }
    public async Task<bool> DeleteFriendAsync(int friendRequestId)
    {
        var result = await _friendRequestsData.DeleteFriendAsync(friendRequestId);
        if (result == null)
            throw new ArgumentException("Error getting friends");
        return result;
    }

    public async Task<GetBlockedFriendsDto?> GetBlockedFriendsAsync(
    int userId,
    GetFriendsRequest request)

    {
        var result = await _friendRequestsData.GetBlockedFriendAsync(userId, request);
        if (result == null)
            throw new ArgumentException("Error getting blocked friends");
        return result;
    }

    public async Task<GetUsersDTO?> GetUsersAsync(
    int userId,
    GetUsersRequest request)
    {
        var result = await _friendRequestsData.GetUsersAsync(userId, request);
        if (result == null)
            throw new ArgumentException("Error getting blocked friends");
        return result;
    }

    public async Task<bool> CheckIfExistFriendship(int currentUserId, int userId)
    {
        return await _friendRequestsData.CheckIfExistFriendship(currentUserId, userId);
    }

    public async Task<bool> CreateNewFrienshipAsync(int currentUserId, int userId)
    {
        var res = await _friendRequestsData.CreateNewFrienship(currentUserId, userId);
        if (res == true)
        {
            string? userName = await _userData.GetUserNameById(currentUserId);
            await _notificationsData
                .NotificateUserAsync(userId, enNotificationType.FriendRequest
                , userName ?? "user");
        }
        return res;
    }
    public async Task<bool> UpdateStateFromRejectedToPending(int currentUserId, int userId)
    {
        return await _friendRequestsData.UpdateStateFromRejectedToPending(currentUserId, userId);
    }
    public async Task<GetUsersDTO?> GetUserFriendsAsync(
    int userId,
    GetUsersRequest request, int? myId = null)
    {
        var result = await _friendRequestsData.GetUserFriendsAsync(userId, request, myId);
        if (result == null)
            throw new ArgumentException("Error getting user friends");
        return result;
    }

    public async Task<bool> CheckIfIdFromFriendsList(int currentUserId, int userId)
    {
        return await _friendRequestsData.CheckIfIdFromFriendsList(currentUserId, userId);
    }
}
