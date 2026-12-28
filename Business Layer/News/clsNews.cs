using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using Azure;
using Data_Access_Layer;
using GameZoneBack.Models;
using Microsoft.Extensions.Configuration;
using Models.DTO;
using Models.DTO.Auth;

namespace Business_Layer;

public class clsNews : INewsService
{
    private readonly INewsData _newsData;
    private readonly IFriendRequestsData _friendRequestsData;

    public clsNews(INewsData newsData, IFriendRequestsData friendRequestsData)
    {
        _newsData = newsData;
        _friendRequestsData = friendRequestsData;
    }

    public async Task<List<PublicNewsDTO>?> GetPublicNews(int page , int items)
    {
        List<PublicNewsDTO>? news = await _newsData.GetPublicNewsAsync(page, items);
        if (news == null)
            throw new ArgumentException("news are not found");
        return news;
    } 

    public async Task<UserCommunityDTO?> GetUserCommunityAsync(int userId)
    {
        var res = new UserCommunityDTO();
        res.news = await _newsData.GetPublicNewsAsync(1, 8);
        if (res.news == null)
            throw new ArgumentException("error founding news");
        res.users = await _friendRequestsData.GetUsersYouMightKhnowAsync(userId);
        res.friendsActivities = await _friendRequestsData.GetFriendsRecentActivitiesAsync(userId);

        if(res == null)
            throw new ArgumentException("error founding news"); 
        return res;
    }
}
